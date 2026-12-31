//! Opens and closes the host's TUN device at the fixed phases of a transaction.
//! Every mutating call holds the control lock.

use std::sync::Arc;

use camino::Utf8PathBuf;
use yaml_serde::Mapping;

use crate::{
    CoreKind, Epoch,
    capability::ResolvedFeatures,
    config::{self, ConfigSnapshot, PreparedConfig},
    error::Error,
    host_tun::{self, HostTunError, HostTunRequest, OpenTun},
    runtime_store::StagedRuntimeConfig,
    spec::InstanceSpec,
    state::ConfigRevision,
};

use super::{CoreManager, Ctrl, EpochPlan};

#[derive(Default)]
pub(super) struct TunState {
    pub open: Option<OpenTun>,
    next_generation: u64,
}

pub(super) struct StagedEpoch {
    pub caller_spec: InstanceSpec,
    pub run_spec: InstanceSpec,
    pub resolved: ResolvedFeatures,
    pub prepared: PreparedConfig,
    pub staged: StagedRuntimeConfig,
    pub host_tun: Option<OpenTun>,
}

impl StagedEpoch {
    pub(super) fn into_parts(
        self,
        epoch: Epoch,
        generation: u64,
        runtime_path: Utf8PathBuf,
        snapshot: &ConfigSnapshot,
        native_store: Option<&dyn crate::native_store::NativeStore>,
        pid_path: Utf8PathBuf,
    ) -> (EpochPlan, StagedRuntimeConfig) {
        let mut effective_spec = self.run_spec.clone();
        if let Some(store) = native_store {
            effective_spec.working_dir = store.home(self.run_spec.core.kind);
        }
        effective_spec.config_path = runtime_path.clone();
        effective_spec.pid_file = Some(pid_path);
        let plan = EpochPlan {
            caller_spec: self.caller_spec,
            source_spec: self.run_spec,
            effective_spec,
            controller: self.prepared.controller,
            revision: ConfigRevision {
                epoch,
                generation,
                source_hash: self.prepared.source_hash,
                effective_hash: self.prepared.effective_hash,
                runtime_path,
            },
            capabilities: self.resolved.capabilities,
            runtime_features: self.resolved.runtime,
            source_document: snapshot.document().clone(),
            effective_document: Arc::new(self.prepared.document),
            host_tun: self.host_tun,
        };
        (plan, self.staged)
    }
}

impl CoreManager {
    /// Whether `document` changes or turns off an inherited TUN device the running epoch holds.
    /// Such a change always requires a new process, so `apply_locked` skips straight to switching.
    pub(super) fn desired_tun_changes_device(
        &self,
        current: &EpochPlan,
        kind: CoreKind,
        document: &Mapping,
    ) -> bool {
        let Some(open) = &current.host_tun else {
            return false;
        };
        self.inner.tun.is_some()
            && HostTunRequest::from_document(kind, document).as_ref() != Some(&open.request)
    }

    /// Validates `caller_spec` and `snapshot` with a `-t` dry run first, then opens or reuses the
    /// host's TUN device only after validation passes. A rejected config never touches the device.
    pub(super) async fn prepare_staged_epoch(
        &self,
        tun_state: &mut TunState,
        caller_spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
    ) -> Result<StagedEpoch, Error> {
        debug_assert_eq!(snapshot.source_path(), caller_spec.config_path);
        let Some(tun) = &self.inner.tun else {
            let (resolved, prepared, staged) = self
                .prepare_and_check(caller_spec, epoch, snapshot, None)
                .await?;
            return Ok(StagedEpoch {
                caller_spec: caller_spec.clone(),
                run_spec: caller_spec.clone(),
                resolved,
                prepared,
                staged,
                host_tun: None,
            });
        };

        if !host_tun::tun_enabled(snapshot.document()) {
            let (resolved, prepared, staged) = self
                .prepare_and_check(caller_spec, epoch, snapshot, None)
                .await?;
            return Ok(StagedEpoch {
                caller_spec: caller_spec.clone(),
                run_spec: caller_spec.clone(),
                resolved,
                prepared,
                staged,
                host_tun: None,
            });
        }

        let Some(request) =
            HostTunRequest::from_document(caller_spec.core.kind, snapshot.document())
        else {
            tracing::warn!(
                kind = %caller_spec.core.kind,
                "this core cannot inherit a host TUN device; TUN stays off"
            );
            let (resolved, prepared, staged) = self
                .prepare_and_check(caller_spec, epoch, snapshot, Some(None))
                .await?;
            return Ok(StagedEpoch {
                caller_spec: caller_spec.clone(),
                run_spec: caller_spec.clone(),
                resolved,
                prepared,
                staged,
                host_tun: None,
            });
        };

        let mut tun_spec = caller_spec.clone();
        if let Some(binary) = tun.core_binary() {
            tun_spec.core.binary_path = binary.to_owned();
        }
        let preflight_fd = tun_state
            .open
            .as_ref()
            .filter(|open| open.request == request)
            .map_or(host_tun::PREFLIGHT_DESCRIPTOR, |open| open.descriptor);
        let (resolved, mut prepared, mut staged) = self
            .prepare_and_check_quiet(
                &tun_spec,
                epoch,
                snapshot,
                Some(Some((&request, preflight_fd))),
            )
            .await?;

        if let Some(opened) = self.acquire_tun(tun_state, request).await {
            self.warn_http_fallback(
                &tun_spec,
                resolved.version.as_deref(),
                prepared.rewrote_controller,
            );
            if opened.descriptor != preflight_fd {
                prepared.edit(|document| {
                    host_tun::rewrite(document, Some((&opened.request, opened.descriptor)))
                })?;
                staged = self.inner.store.stage(epoch, &prepared.bytes).await?;
            }
            return Ok(StagedEpoch {
                caller_spec: caller_spec.clone(),
                run_spec: tun_spec,
                resolved,
                prepared,
                staged,
                host_tun: Some(opened),
            });
        }

        // The device could not be opened: run the caller's normal core binary with TUN off.
        drop(staged);
        let (resolved, prepared, staged) =
            if tun_spec.core.binary_path != caller_spec.core.binary_path {
                self.prepare_and_check(caller_spec, epoch, snapshot, Some(None))
                    .await?
            } else {
                self.warn_http_fallback(
                    caller_spec,
                    resolved.version.as_deref(),
                    prepared.rewrote_controller,
                );
                prepared.edit(|document| host_tun::rewrite(document, None))?;
                let staged = self.inner.store.stage(epoch, &prepared.bytes).await?;
                (resolved, prepared, staged)
            };
        Ok(StagedEpoch {
            caller_spec: caller_spec.clone(),
            run_spec: caller_spec.clone(),
            resolved,
            prepared,
            staged,
            host_tun: None,
        })
    }

    async fn prepare_and_check(
        &self,
        spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
        tun_override: Option<Option<(&HostTunRequest, i32)>>,
    ) -> Result<(ResolvedFeatures, PreparedConfig, StagedRuntimeConfig), Error> {
        let (resolved, prepared, staged) = self
            .prepare_and_check_quiet(spec, epoch, snapshot, tun_override)
            .await?;
        self.warn_http_fallback(
            spec,
            resolved.version.as_deref(),
            prepared.rewrote_controller,
        );
        Ok((resolved, prepared, staged))
    }

    async fn prepare_and_check_quiet(
        &self,
        spec: &InstanceSpec,
        epoch: Epoch,
        snapshot: &ConfigSnapshot,
        tun_override: Option<Option<(&HostTunRequest, i32)>>,
    ) -> Result<(ResolvedFeatures, PreparedConfig, StagedRuntimeConfig), Error> {
        self.validate_launchable(spec).await?;
        let resolved = self.resolve_features(spec).await?;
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
        if let Some(open) = tun_override {
            prepared.edit(|document| host_tun::rewrite(document, open))?;
        }
        let staged = self.inner.store.stage(epoch, &prepared.bytes).await?;
        let mut check_spec = spec.clone();
        check_spec.config_path = staged.path().to_owned();
        self.inner.backend.check_config(&check_spec).await?;
        Ok((resolved, prepared, staged))
    }

    async fn acquire_tun(
        &self,
        tun_state: &mut TunState,
        request: HostTunRequest,
    ) -> Option<OpenTun> {
        let tun = self.inner.tun.as_ref()?;
        match tokio::time::timeout(host_tun::OPEN_TIMEOUT, tun.open(&request))
            .await
            .unwrap_or_else(|_| Err(HostTunError("timed out".into())))
        {
            Ok(descriptor) => {
                if let Some(existing) = &tun_state.open
                    && existing.request == request
                    && existing.descriptor == descriptor
                {
                    return Some(existing.clone());
                }
                tun_state.next_generation += 1;
                let opened = OpenTun {
                    request,
                    descriptor,
                    generation: tun_state.next_generation,
                };
                tun_state.open = Some(opened.clone());
                Some(opened)
            }
            Err(error) => {
                tracing::warn!("the host's TUN device is unavailable, TUN stays off: {error}");
                None
            }
        }
    }

    /// Ensures `plan`'s host TUN device is open and matches its on-disk runtime configuration
    /// before relaunching `plan` during switch rollback.
    pub(super) async fn restore_plan_tun(
        &self,
        tun_state: &mut TunState,
        plan: &mut EpochPlan,
    ) -> Result<Option<String>, Error> {
        let Some(old_open) = plan.host_tun.clone() else {
            return Ok(None);
        };
        if tun_state.open.as_ref() == Some(&old_open) {
            return Ok(None);
        }
        let reopened = self.acquire_tun(tun_state, old_open.request).await;
        let mut document = (*plan.effective_document).clone();
        match &reopened {
            Some(opened) => {
                host_tun::rewrite(&mut document, Some((&opened.request, opened.descriptor)));
            }
            None => {
                host_tun::rewrite(&mut document, None);
                plan.source_spec
                    .core
                    .binary_path
                    .clone_from(&plan.caller_spec.core.binary_path);
                plan.effective_spec
                    .core
                    .binary_path
                    .clone_from(&plan.caller_spec.core.binary_path);
            }
        }
        let (bytes, effective_hash) = config::serialize_and_hash(&document)?;
        let commit = self
            .inner
            .store
            .replace(plan.revision.epoch, &bytes)
            .await?;
        plan.effective_document = Arc::new(document);
        plan.revision.effective_hash = effective_hash;
        plan.host_tun = reopened;
        Ok(commit.durability_warning().map(str::to_owned))
    }

    /// Tail of a transaction: closes the device once no live core uses it.
    pub(super) async fn tun_converge(&self, ctrl: &mut Ctrl) {
        let Some(tun) = &self.inner.tun else {
            return;
        };
        let active_tun = ctrl
            .current
            .as_ref()
            .filter(|active| !active.instance.state().borrow().state.is_terminal())
            .and_then(|active| active.plan.host_tun.clone());
        match active_tun {
            Some(open) => ctrl.tun.open = Some(open),
            None => {
                ctrl.tun.open = None;
                tun.set_inheritable(false);
                tun.close().await;
            }
        }
    }

    /// Closes the device of a core that died on its own, once its supervisor gives up and no
    /// transaction follows to run the converge tail.
    pub(super) async fn tun_close_after_exit(&self) {
        if self.inner.tun.is_none() {
            return;
        }
        let mut ctrl = self.inner.ctrl.lock().await;
        self.tun_converge(&mut ctrl).await;
    }
}
