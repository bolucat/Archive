use std::sync::Arc;

use crate::{
    Epoch, RuntimeFeature,
    capability::ResolvedFeatures,
    config::{
        ConfigSnapshot,
        mihomo::{self, OverlapBlock},
    },
    error::Error,
    kind::CoreKind,
    probe::ProbePhase,
    runtime::RuntimeInstance,
    spec::InstanceSpec,
    state::{ConfigRevision, CoreState},
};

use super::{
    CoreManager, Ctrl, DegradeReason, EpochPlan, PreparedGraceful, RetireFailure, SwitchOutcome,
    quarantine::{record_quarantine, reject_quarantine},
};

fn graceful_degrade_reason(
    local_controller: bool,
    kind: CoreKind,
    overlap_block: Option<OverlapBlock>,
) -> Option<DegradeReason> {
    if !local_controller {
        return Some(DegradeReason::HttpController);
    }
    if !matches!(kind, CoreKind::Mihomo) {
        return Some(DegradeReason::UnsupportedKind);
    }
    if let Some(block) = overlap_block {
        return Some(match block {
            OverlapBlock::DnsListen => DegradeReason::DnsListen,
            OverlapBlock::InboundSurface => DegradeReason::InboundConflict,
        });
    }
    None
}

impl CoreManager {
    pub async fn restart(&self) -> Result<SwitchOutcome, Error> {
        let mut ctrl = self.inner.ctrl.lock().await;
        reject_quarantine(&ctrl)?;
        let spec = ctrl.last_spec.clone().ok_or(Error::NotStarted)?;
        let result = self.switch_locked(&mut ctrl, spec).await;
        self.tun_converge(&mut ctrl).await;
        result
    }

    pub async fn switch(&self, spec: InstanceSpec) -> Result<SwitchOutcome, Error> {
        let mut ctrl = self.inner.ctrl.lock().await;
        reject_quarantine(&ctrl)?;
        let result = self.switch_locked(&mut ctrl, spec).await;
        self.tun_converge(&mut ctrl).await;
        result
    }

    async fn switch_locked(
        &self,
        ctrl: &mut Ctrl,
        spec: InstanceSpec,
    ) -> Result<SwitchOutcome, Error> {
        let running = ctrl
            .current
            .as_ref()
            .is_some_and(|active| !active.instance.state().borrow().state.is_terminal());
        if !running {
            self.discard_stale(ctrl).await?;
            self.start_locked(ctrl, spec).await?;
            return Ok(SwitchOutcome::Hard {
                reason: DegradeReason::NotRunning,
            });
        }

        let snapshot = ConfigSnapshot::load(&spec.config_path).await?;
        if self.inner.tun.is_some()
            && (ctrl.tun.open.is_some() || crate::host_tun::tun_enabled(snapshot.document()))
        {
            self.hard_switch_tun(ctrl, spec, snapshot).await?;
            return Ok(SwitchOutcome::Hard {
                reason: DegradeReason::InboundConflict,
            });
        }
        self.validate_launchable(&spec).await?;
        let resolved = self.resolve_features(&spec).await?;
        let local_controller = resolved.runtime.contains(RuntimeFeature::LocalIpc);
        let has_http = |doc: &yaml_serde::Mapping| {
            ["external-controller", "external-controller-tls"]
                .iter()
                .any(|field| {
                    doc.get(*field)
                        .and_then(yaml_serde::Value::as_str)
                        .is_some_and(|value| !value.is_empty())
                })
        };
        let http_listener = ctrl
            .current
            .as_ref()
            .is_some_and(|active| has_http(&active.plan.effective_document))
            || (self.local_ipc_settings(&spec).keep_http_controller
                && has_http(snapshot.document()));
        if self.inner.native_store.is_some() {
            self.hard_switch(ctrl, spec, snapshot, resolved).await?;
            return Ok(SwitchOutcome::Hard {
                reason: DegradeReason::NativeStoreShared,
            });
        }
        match graceful_degrade_reason(
            local_controller && !http_listener,
            spec.core.kind,
            mihomo::overlap_block(snapshot.document()),
        ) {
            Some(reason) => {
                self.hard_switch(ctrl, spec, snapshot, resolved).await?;
                Ok(SwitchOutcome::Hard { reason })
            }
            None => self.graceful_switch(ctrl, spec, snapshot, resolved).await,
        }
    }

    async fn hard_switch_tun(
        &self,
        ctrl: &mut Ctrl,
        spec: InstanceSpec,
        snapshot: ConfigSnapshot,
    ) -> Result<(), Error> {
        let epoch = ctrl.epochs.next();
        let plan = match self
            .prepare_launch(&mut ctrl.tun, &spec, epoch, &snapshot)
            .await
        {
            Ok(plan) => plan,
            Err(error) => {
                let _ = self.cleanup_epoch(epoch).await;
                self.republish_retained(ctrl);
                return Err(error);
            }
        };
        self.finish_hard_switch(ctrl, epoch, plan).await
    }

    async fn hard_switch(
        &self,
        ctrl: &mut Ctrl,
        spec: InstanceSpec,
        snapshot: ConfigSnapshot,
        resolved: ResolvedFeatures,
    ) -> Result<(), Error> {
        let epoch = ctrl.epochs.next();
        let plan = match self
            .prepare_launch_with_features(&spec, epoch, &snapshot, resolved)
            .await
        {
            Ok(plan) => plan,
            Err(error) => {
                let _ = self.cleanup_epoch(epoch).await;
                self.republish_retained(ctrl);
                return Err(error);
            }
        };
        self.finish_hard_switch(ctrl, epoch, plan).await
    }

    async fn finish_hard_switch(
        &self,
        ctrl: &mut Ctrl,
        epoch: Epoch,
        plan: EpochPlan,
    ) -> Result<(), Error> {
        let old_epoch = ctrl.current.as_ref().map(|active| active.instance.epoch());
        self.inner.publish(
            CoreState::Switching {
                from: old_epoch,
                to: epoch,
            },
            Some(&plan),
        );

        let old_epoch = match self.retire_current(ctrl).await {
            Ok(retired) => retired.expect("running checked by caller").revision.epoch,
            Err(RetireFailure {
                epoch: retired_epoch,
                error,
            }) => {
                let _ = self.cleanup_epoch(epoch).await;
                if matches!(error, Error::StopUnconfirmed(_)) {
                    return Err(self.latch_quarantine(ctrl, retired_epoch, error));
                }
                self.publish_terminal_error(&error);
                return Err(error);
            }
        };
        if let Err(error) = self.cleanup_epoch(old_epoch).await {
            self.publish_terminal_error(&error);
            return Err(error);
        }
        self.start_prepared(ctrl, plan).await
    }

    async fn graceful_switch(
        &self,
        ctrl: &mut Ctrl,
        spec: InstanceSpec,
        snapshot: ConfigSnapshot,
        resolved: ResolvedFeatures,
    ) -> Result<SwitchOutcome, Error> {
        let old_epoch = ctrl.current.as_ref().map(|active| active.instance.epoch());
        let epoch = ctrl.epochs.next();
        let prepared = match self
            .prepare_graceful(&spec, epoch, &snapshot, resolved)
            .await
        {
            Ok(prepared) => prepared,
            Err(error) => {
                let _ = self.cleanup_epoch(epoch).await;
                self.republish_retained(ctrl);
                return Err(error);
            }
        };
        let PreparedGraceful {
            plan: launch,
            full_staged,
            restoration,
        } = prepared;
        self.inner.publish(
            CoreState::Switching {
                from: old_epoch,
                to: epoch,
            },
            Some(&launch),
        );

        let instance = match self.spawn_instance(&launch).await {
            Ok(instance) => instance,
            Err(error) => {
                drop(full_staged);
                let _ = self.cleanup_epoch(epoch).await;
                self.republish_retained(ctrl);
                return Err(error);
            }
        };
        if let Err(error) = instance.wait_ready().await {
            drop(full_staged);
            match instance
                .stop_and_confirm_dead(self.inner.options.stop_timeout)
                .await
            {
                Ok(()) => {
                    let _ = self.cleanup_epoch(epoch).await;
                    self.republish_retained(ctrl);
                    return Err(error);
                }
                Err(stop_error) => {
                    let error = Error::StopUnconfirmed(format!(
                        "{error}; failed to stop rejected graceful bootstrap: {stop_error}"
                    ));
                    return Err(self.latch_quarantine(ctrl, epoch, error));
                }
            }
        }

        let old_epoch = match self.retire_current(ctrl).await {
            Ok(retired) => retired.expect("running checked by caller").revision.epoch,
            Err(RetireFailure {
                epoch: retired_epoch,
                error,
            }) => {
                drop(full_staged);
                let old_uncertain = matches!(error, Error::StopUnconfirmed(_));
                let old_reason = error.to_string();
                let new_stop = instance
                    .stop_and_confirm_dead(self.inner.options.stop_timeout)
                    .await;
                match new_stop {
                    Ok(()) => {
                        let _ = self.cleanup_epoch(epoch).await;
                        if old_uncertain {
                            return Err(self.latch_quarantine(ctrl, retired_epoch, error));
                        }
                        self.publish_terminal_error(&error);
                        return Err(error);
                    }
                    Err(new_error) => {
                        if old_uncertain {
                            record_quarantine(ctrl, retired_epoch, old_reason);
                        }
                        let error = Error::StopUnconfirmed(format!(
                            "old epoch stop failed: {error}; new bootstrap stop also failed: {new_error}"
                        ));
                        return Err(self.latch_quarantine(ctrl, epoch, error));
                    }
                }
            }
        };

        let commit = match self.inner.store.commit_replace(full_staged, epoch).await {
            Ok(commit) => commit,
            Err(error) => {
                let new_stop = instance
                    .stop_and_confirm_dead(self.inner.options.stop_timeout)
                    .await;
                if new_stop.is_ok() {
                    let _ = self.cleanup_epoch(epoch).await;
                }
                let error = match new_stop {
                    Ok(()) => error,
                    Err(new_error) => Error::StopUnconfirmed(format!(
                        "full runtime commit failed: {error}; bootstrap stop also failed: {new_error}"
                    )),
                };
                if matches!(error, Error::StopUnconfirmed(_)) {
                    return Err(self.latch_quarantine(ctrl, epoch, error));
                }
                self.publish_terminal_error(&error);
                return Err(error);
            }
        };
        let durability_warning = commit.durability_warning().map(str::to_owned);
        if let Some(warning) = durability_warning.as_deref() {
            tracing::warn!("graceful runtime replacement durability is uncertain: {warning}");
        }

        let reconciled = tokio::time::timeout(self.inner.options.reconcile_timeout, async {
            match restoration.as_ref() {
                Some((patch, projection)) => {
                    self.patch_and_verify(instance.as_ref(), patch, projection)
                        .await
                }
                None => instance.probe_now(ProbePhase::Reconcile).await.is_healthy(),
            }
        })
        .await
        .unwrap_or(false);
        if reconciled {
            let pid = instance.pid().unwrap_or_default();
            self.inner.publish_instance(
                instance.as_ref(),
                CoreState::Running { epoch, pid },
                &launch,
            );
            self.install(ctrl, instance, launch);
            let result = self
                .cleanup_epoch(old_epoch)
                .await
                .map(|()| SwitchOutcome::Graceful);
            return with_switch_durability_result(result, durability_warning);
        }

        if let Err(error) = instance
            .stop_and_confirm_dead(self.inner.options.stop_timeout)
            .await
        {
            let error = if matches!(error, Error::StopUnconfirmed(_)) {
                self.latch_quarantine(ctrl, epoch, error)
            } else {
                self.publish_terminal_error(&error);
                error
            };
            return with_switch_durability_result(Err(error), durability_warning);
        }
        let replacement = match self.spawn_replacement(&launch).await {
            Ok(replacement) => replacement,
            Err(error @ Error::StopUnconfirmed(_)) => {
                let error = self.latch_quarantine(ctrl, epoch, error);
                return with_switch_durability_result(Err(error), durability_warning);
            }
            Err(error) => {
                let _ = self.cleanup_epoch(epoch).await;
                self.publish_terminal_error(&error);
                return with_switch_durability_result(Err(error), durability_warning);
            }
        };
        let pid = replacement.pid().unwrap_or_default();
        self.inner.publish_instance(
            replacement.as_ref(),
            CoreState::Running { epoch, pid },
            &launch,
        );
        self.install(ctrl, replacement, launch);
        let result = self
            .cleanup_epoch(old_epoch)
            .await
            .map(|()| SwitchOutcome::Hard {
                reason: DegradeReason::PatchFailed,
            });
        with_switch_durability_result(result, durability_warning)
    }

    /// Launchability comes before capability: an unlaunchable kind or missing
    /// binary must fail as such, never as a missing local transport.
    pub(super) async fn validate_launchable(&self, spec: &InstanceSpec) -> Result<(), Error> {
        if tokio::fs::metadata(&spec.core.binary_path).await.is_err() {
            return Err(Error::BinaryNotFound(spec.core.binary_path.clone()));
        }
        crate::kind::run_args(spec.core.kind, spec.core_paths())?;
        Ok(())
    }

    pub(super) async fn prepare_launch(
        &self,
        tun_state: &mut super::tun_sync::TunState,
        spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
    ) -> Result<EpochPlan, Error> {
        let staged_epoch = self
            .prepare_staged_epoch(tun_state, spec, epoch, snapshot)
            .await?;
        let (mut plan, staged) = staged_epoch.into_parts(
            epoch,
            1,
            self.inner.store.runtime_path(epoch),
            snapshot,
            self.inner.native_store.as_deref(),
            self.inner.store.pid_path(epoch),
        );
        let runtime_path = self.inner.store.commit_new(staged, epoch).await?;
        plan.effective_spec.config_path = runtime_path.clone();
        plan.revision.runtime_path = runtime_path;
        Ok(plan)
    }

    async fn prepare_launch_with_features(
        &self,
        spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
        resolved: ResolvedFeatures,
    ) -> Result<EpochPlan, Error> {
        debug_assert_eq!(snapshot.source_path(), spec.config_path);
        let mut prepared = snapshot.prepare_full(
            self.inner.options.controller_template.as_deref(),
            self.controller_dir(),
            epoch,
            resolved.runtime,
            Some(self.local_ipc_settings(spec)),
        )?;
        if let Some(store) = &self.inner.native_store {
            prepared.native_paths(spec.core.kind, store.data_dir())?;
        }
        self.warn_http_fallback(
            spec,
            resolved.version.as_deref(),
            prepared.rewrote_controller,
        );
        let staged = self.inner.store.stage(epoch, &prepared.bytes).await?;

        let mut check_spec = spec.clone();
        check_spec.config_path = staged.path().to_owned();
        self.inner.backend.check_config(&check_spec).await?;

        let runtime_path = self.inner.store.commit_new(staged, epoch).await?;
        let mut effective_spec = spec.clone();
        if let Some(store) = &self.inner.native_store {
            effective_spec.working_dir = store.home(spec.core.kind);
        }
        effective_spec.config_path = runtime_path.clone();
        effective_spec.pid_file = Some(self.inner.store.pid_path(epoch));
        Ok(EpochPlan {
            caller_spec: spec.clone(),
            source_spec: spec.clone(),
            effective_spec,
            controller: prepared.controller,
            revision: ConfigRevision {
                epoch,
                generation: 1,
                source_hash: prepared.source_hash,
                effective_hash: prepared.effective_hash,
                runtime_path,
            },
            capabilities: resolved.capabilities,
            runtime_features: resolved.runtime,
            source_document: snapshot.document().clone(),
            effective_document: Arc::new(prepared.document),
            host_tun: None,
        })
    }

    async fn prepare_graceful(
        &self,
        spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
        resolved: ResolvedFeatures,
    ) -> Result<PreparedGraceful, Error> {
        debug_assert_eq!(snapshot.source_path(), spec.config_path);
        let full = snapshot.prepare_full(
            self.inner.options.controller_template.as_deref(),
            self.controller_dir(),
            epoch,
            resolved.runtime,
            Some(self.local_ipc_settings(spec)),
        )?;
        let bootstrap = snapshot.prepare_bootstrap(
            self.inner.options.controller_template.as_deref(),
            self.controller_dir(),
            epoch,
            resolved.runtime,
            Some(self.local_ipc_settings(spec)),
        )?;
        self.warn_http_fallback(spec, resolved.version.as_deref(), full.rewrote_controller);
        if full.controller.host != bootstrap.controller.host
            || full.controller.secret != bootstrap.controller.secret
        {
            return Err(Error::InvalidConfig(
                "full and bootstrap configs resolved different controllers".into(),
            ));
        }
        let restoration = mihomo::restoration_patch(&bootstrap.document, &full.document)?;

        let full_staged = self.inner.store.stage(epoch, &full.bytes).await?;
        let mut check_spec = spec.clone();
        check_spec.config_path = full_staged.path().to_owned();
        self.inner.backend.check_config(&check_spec).await?;

        let bootstrap_staged = self.inner.store.stage(epoch, &bootstrap.bytes).await?;
        check_spec.config_path = bootstrap_staged.path().to_owned();
        self.inner.backend.check_config(&check_spec).await?;
        let runtime_path = self.inner.store.commit_new(bootstrap_staged, epoch).await?;

        let mut effective_spec = spec.clone();
        if let Some(store) = &self.inner.native_store {
            effective_spec.working_dir = store.home(spec.core.kind);
        }
        effective_spec.config_path = runtime_path.clone();
        effective_spec.pid_file = Some(self.inner.store.pid_path(epoch));
        Ok(PreparedGraceful {
            plan: EpochPlan {
                caller_spec: spec.clone(),
                source_spec: spec.clone(),
                effective_spec,
                controller: full.controller,
                revision: ConfigRevision {
                    epoch,
                    generation: 1,
                    source_hash: full.source_hash,
                    effective_hash: full.effective_hash,
                    runtime_path,
                },
                capabilities: resolved.capabilities,
                runtime_features: resolved.runtime,
                source_document: snapshot.document().clone(),
                effective_document: Arc::new(full.document),
                host_tun: None,
            },
            full_staged,
            restoration,
        })
    }

    pub(super) async fn spawn_replacement(
        &self,
        plan: &EpochPlan,
    ) -> Result<Box<dyn RuntimeInstance>, Error> {
        let instance = self.spawn_instance(plan).await?;
        if let Err(error) = instance.wait_ready().await {
            return match instance
                .stop_and_confirm_dead(self.inner.options.stop_timeout)
                .await
            {
                Ok(()) => Err(error),
                Err(stop_error) => Err(Error::StopUnconfirmed(format!(
                    "{error}; failed to stop rejected replacement: {stop_error}"
                ))),
            };
        }
        Ok(instance)
    }
}

fn with_switch_durability_warning(
    outcome: SwitchOutcome,
    warning: Option<String>,
) -> SwitchOutcome {
    match warning {
        Some(warning) => SwitchOutcome::DurabilityUncertain {
            outcome: Box::new(outcome),
            warning,
        },
        None => outcome,
    }
}

pub(super) fn with_switch_durability_result(
    result: Result<SwitchOutcome, Error>,
    warning: Option<String>,
) -> Result<SwitchOutcome, Error> {
    match (result, warning) {
        (Ok(outcome), warning) => Ok(with_switch_durability_warning(outcome, warning)),
        (Err(error), Some(warning)) => Err(Error::DurabilityUncertain {
            source: Box::new(error),
            warning,
        }),
        (Err(error), None) => Err(error),
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn switch_matrix_matches_the_spec() {
        assert_eq!(
            graceful_degrade_reason(false, CoreKind::Mihomo, None),
            Some(DegradeReason::HttpController)
        );
        assert_eq!(
            graceful_degrade_reason(true, CoreKind::ClashRust, None),
            Some(DegradeReason::UnsupportedKind)
        );
        assert_eq!(
            graceful_degrade_reason(true, CoreKind::Mihomo, Some(OverlapBlock::DnsListen)),
            Some(DegradeReason::DnsListen)
        );
        assert_eq!(
            graceful_degrade_reason(true, CoreKind::Mihomo, Some(OverlapBlock::InboundSurface)),
            Some(DegradeReason::InboundConflict)
        );
        assert_eq!(graceful_degrade_reason(true, CoreKind::Mihomo, None), None);
    }
}
