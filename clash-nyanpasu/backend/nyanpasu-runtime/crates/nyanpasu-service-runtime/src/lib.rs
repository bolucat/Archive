#![feature(error_generic_member_access)]

mod cmds;
pub mod consts;
pub mod core_store;
mod logging;
mod server;
pub mod utils;

use consts::ExitCode;
#[cfg(windows)]
pub use logging::shutdown_logging;
use tokio_util::sync::CancellationToken;
use tracing::error;

#[cfg(windows)]
pub fn is_windows_service() -> bool {
    std::env::args_os().skip(1).any(|arg| arg == "--service")
}

pub async fn handler() -> ExitCode {
    crate::utils::deadlock_detection();
    let result = cmds::process().await;
    match result {
        Ok(_) => ExitCode::Normal,
        Err(cmds::CommandError::PermissionDenied) => {
            eprintln!("Permission denied, please run as administrator or root");
            ExitCode::PermissionDenied
        }
        Err(cmds::CommandError::ServiceNotInstalled) => {
            eprintln!("Service not installed");
            ExitCode::ServiceNotInstalled
        }
        Err(cmds::CommandError::ServiceAlreadyInstalled) => {
            eprintln!("Service already installed");
            ExitCode::ServiceAlreadyInstalled
        }
        Err(cmds::CommandError::ServiceAlreadyStopped) => {
            eprintln!("Service already stopped");
            ExitCode::ServiceAlreadyStopped
        }
        Err(cmds::CommandError::ServiceAlreadyRunning) => {
            eprintln!("Service already running");
            ExitCode::ServiceAlreadyRunning
        }
        Err(e) => {
            if tracing::dispatcher::has_been_set() {
                error!("Error: {:#?}", e);
            } else {
                // Directory setup and logger initialization can themselves fail.
                eprintln!("Error: {e:#?}");
            }
            ExitCode::Other
        }
    }
}

/// The running server's cancellation token, published by the `server` command.
pub fn server_shutdown_token() -> Option<CancellationToken> {
    cmds::SERVER_SHUTDOWN_TOKEN.get().cloned()
}

/// Publish before accepting SCM controls so a stop during startup is retained.
#[cfg(windows)]
pub fn windows_service_shutdown_token() -> CancellationToken {
    cmds::SERVER_SHUTDOWN_TOKEN
        .get_or_init(CancellationToken::new)
        .clone()
}

#[cfg(test)]
mod tests {
    #[test]
    fn crate_module_paths_keep_the_legacy_log_target_root() {
        assert_eq!(module_path!().split("::").next(), Some("nyanpasu_service"));
    }
}
