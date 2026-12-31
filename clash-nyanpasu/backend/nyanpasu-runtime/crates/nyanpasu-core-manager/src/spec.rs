//! Immutable launch specifications and manager options.

use std::time::Duration;

use camino::Utf8PathBuf;
use nyanpasu_utils::process::{Backoff, BackoffRange, RestartPolicy};
use tokio_util::sync::CancellationToken;

use crate::{health::HealthPolicy, kind::CoreKind};

/// A host can retain an OS handle across each execution. A failed
/// revalidation terminates the attempt, including supervisor respawns.
pub trait ExecutionGuard: std::fmt::Debug + Send + Sync {
    fn acquire(&self, path: &camino::Utf8Path) -> std::io::Result<Box<dyn Send + Sync>>;
}

impl CoreSpec {
    pub(crate) fn acquire(&self) -> std::io::Result<Option<Box<dyn Send + Sync>>> {
        self.execution_guard
            .as_ref()
            .map(|guard| guard.acquire(&self.binary_path))
            .transpose()
    }
}

#[derive(Debug, Clone)]
pub struct CoreSpec {
    pub kind: CoreKind,
    /// The service binds this path to a private, hash-verified record.
    pub execution_guard: Option<std::sync::Arc<dyn ExecutionGuard>>,
    /// Absolute path of the executable.
    pub binary_path: Utf8PathBuf,
    /// Authoritative capability version. The manager probes `-v` when absent.
    pub version: Option<String>,
    pub features: Vec<String>,
}

/// Immutable per-epoch launch spec. Changing the config means a new epoch.
#[derive(Debug, Clone)]
pub struct InstanceSpec {
    pub core: CoreSpec,
    pub config_path: Utf8PathBuf,
    pub working_dir: Utf8PathBuf,
    pub pid_file: Option<Utf8PathBuf>,
    pub options: InstanceOptions,
}

impl InstanceSpec {
    pub(crate) fn core_paths(&self) -> crate::kind::CorePaths<'_> {
        crate::kind::CorePaths {
            working_dir: &self.working_dir,
            config_path: &self.config_path,
        }
    }
}

#[derive(Debug, Clone)]
pub struct InstanceOptions {
    /// Immutable controller policy for this request and every respawn of its epoch.
    /// TODO(actor-migration): compatibility bridge for callers without channel settings.
    /// Reason: standalone CLI and older wire clients use the host construction default.
    /// Remove when: those callers supply explicit settings. CoreControl resolves at admission.
    pub local_ipc: Option<LocalIpcSettings>,
    /// Total limit for the initial start (spawn → readiness threshold).
    pub startup_timeout: Duration,
    pub health: HealthPolicy,
    pub restart_policy: RestartPolicy,
    pub backoff: Backoff,
}

impl Default for InstanceOptions {
    fn default() -> Self {
        Self {
            local_ipc: None,
            startup_timeout: Duration::from_secs(30),
            health: HealthPolicy::default(),
            restart_policy: RestartPolicy::OnFailure { max_restarts: 5 },
            backoff: Backoff::exponential(BackoffRange {
                initial: Duration::from_secs(1),
                max: Duration::from_secs(30),
            })
            .with_jitter(),
        }
    }
}

/// The probe/control endpoint an instance actually uses.
#[derive(Debug, Clone)]
pub struct ResolvedController {
    pub host: clash_api::Host,
    pub secret: Option<String>,
}

/// A point-in-time API binding read under the manager control lock.
#[derive(Clone)]
pub struct ApiConnection {
    pub instance_id: uuid::Uuid,
    pub controller: ResolvedController,
}

impl std::fmt::Debug for ApiConnection {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("ApiConnection")
            .field("instance_id", &self.instance_id)
            .finish_non_exhaustive()
    }
}

/// How the manager selects the core's primary controller transport.
///
/// This is the manager's only controller knob. Local IPC means a manager-owned,
/// epoch-parameterized named pipe (Windows) or Unix socket (elsewhere) written
/// into the effective config; the HTTP paths keep the `external-controller`
/// address the source config declares, untouched.
#[non_exhaustive]
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum LocalIpcPolicy {
    /// Require local IPC and fail startup or switching when the core does not
    /// support the platform transport.
    Force,
    /// Use local IPC when supported; otherwise use the HTTP controller from
    /// the source config.
    Prefer,
    /// Always use the HTTP controller from the source config and never rewrite
    /// it to a local transport.
    Disable,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct LocalIpcSettings {
    pub policy: LocalIpcPolicy,
    pub keep_http_controller: bool,
}

/// Whether the managed core child is bound to the host process lifetime.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Default)]
pub enum CoreLifetime {
    /// Desktop default: containment relies on graceful stop, Drop, and epoch PID reaping.
    #[default]
    Independent,
    /// Bind the core child to the host process via a dedicated persistent spawner thread
    /// and kernel parent-death signalling (`PR_SET_PDEATHSIG` on Linux) so abrupt host
    /// termination (`SIGKILL`) does not leave an orphan core running.
    BoundToHost,
}

#[derive(Debug, Clone)]
pub struct ManagerOptions {
    /// Manager-owned runtime artifact directory: effective configs, pid files,
    /// and by default the epoch-scoped Unix sockets. Required.
    pub runtime_dir: Option<Utf8PathBuf>,
    /// Whether local IPC is required, preferred, or disabled.
    pub local_ipc_policy: LocalIpcPolicy,
    /// Endpoint template containing `{epoch}`; platform default when `None`.
    /// Only consulted when the policy selects local IPC, but validated at
    /// construction under every policy.
    pub controller_template: Option<String>,
    /// Host-owned socket-only directory, separate from private runtime artifacts.
    pub controller_dir: Option<Utf8PathBuf>,
    pub control_timeout: Duration,
    pub reconcile_timeout: Duration,
    pub stop_timeout: Duration,
    /// Executable dispatching the utils console-shutdown helper entry. Without
    /// one, Windows retains the hard-kill fallback; Unix ignores it.
    pub windows_shutdown_helper: Option<std::path::PathBuf>,
    /// Controls whether spawned core processes are bound to host process death.
    pub core_lifetime: CoreLifetime,
    /// Bound on one injected [`DnsController`](crate::dns::DnsController) call.
    /// The converge tail runs under the control lock, so an unbounded platform
    /// command would freeze every other transaction; a timeout is treated as
    /// "the side effect is uncertain", never as "it did not happen".
    pub dns_timeout: Duration,
    pub cancel_token: CancellationToken,
    /// Write core logs as JSONL under `{runtime_dir}/logs/`. Off means the
    /// directory is never created and nothing is written; an embedder with its
    /// own log stack subscribes to the frames directly instead.
    pub log_sink_enabled: bool,
    /// Rotate the active core-log file once it reaches this size. Soft: a file
    /// overshoots by at most the one record that crossed the line.
    pub log_max_bytes: u64,
    /// How many core-log files to keep, the active one included. With
    /// `log_max_bytes` this is the directory's hard disk budget.
    pub log_max_files: usize,
}

impl Default for ManagerOptions {
    fn default() -> Self {
        Self {
            runtime_dir: None,
            // The behavioural successor of the removed passthrough default:
            // the source config's HTTP controller is authoritative and is
            // never rewritten. Callers that want the epoch-scoped local
            // transport ask for it.
            local_ipc_policy: LocalIpcPolicy::Disable,
            controller_template: None,
            controller_dir: None,
            control_timeout: Duration::from_secs(10),
            reconcile_timeout: Duration::from_secs(30),
            stop_timeout: Duration::from_secs(10),
            windows_shutdown_helper: None,
            core_lifetime: CoreLifetime::Independent,
            dns_timeout: Duration::from_secs(10),
            cancel_token: CancellationToken::new(),
            log_sink_enabled: true,
            // 4 MiB x 5 = a 20 MiB ceiling — tighter than the service's own
            // tracing-appender policy, which keeps 7 daily files of unbounded
            // size. At roughly 300-600 B per record a file covers 7k-14k lines.
            log_max_bytes: 4 * 1024 * 1024,
            log_max_files: 5,
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn instance_options_defaults_match_spec() {
        let o = InstanceOptions::default();
        assert_eq!(o.startup_timeout, Duration::from_secs(30));
        assert_eq!(o.health.interval(), Duration::from_millis(250));
        assert_eq!(o.health.timeout(), Duration::from_secs(1));
        assert_eq!(o.health.failure_threshold().get(), 3);
        assert_eq!(o.health.success_threshold().get(), 1);
        assert_eq!(o.health.start_period(), Duration::ZERO);
        assert_eq!(
            o.restart_policy,
            RestartPolicy::OnFailure { max_restarts: 5 }
        );
    }

    /// The compatibility pin for S10: `ManagerOptions::default()` must keep the
    /// removed passthrough behavior — the source config's HTTP controller,
    /// never rewritten. The log-sink defaults are pinned beside it because they
    /// set a disk budget every embedder inherits without asking.
    #[test]
    fn manager_options_default_to_the_non_rewriting_policy() {
        let o = ManagerOptions::default();
        assert_eq!(o.local_ipc_policy, LocalIpcPolicy::Disable);
        assert!(o.controller_template.is_none());
        assert!(o.runtime_dir.is_none());
        assert!(o.log_sink_enabled);
        assert_eq!(o.log_max_bytes, 4 * 1024 * 1024);
        assert_eq!(o.log_max_files, 5);
    }
}
