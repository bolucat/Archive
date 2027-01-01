use std::{borrow::Cow, time::Duration};

use super::CommandError;
use crate::consts::{APP_NAME, APP_VERSION, SERVICE_LABEL};
use nyanpasu_ipc::{
    api::status::StatusResBody,
    client::{self, shortcuts::Client},
    types::StatusInfo,
};
use service_manager::{ServiceLabel, ServiceManager, ServiceStatus};
use tokio::time::timeout;

#[derive(Debug, clap::Args)]
pub struct StatusCommand {
    /// Output the result in JSON format
    #[clap(long, default_value = "false")]
    json: bool,

    /// Skip the service check
    #[clap(long, default_value = "false")]
    skip_service_check: bool,

    /// Report the service state through the process exit code as well:
    /// running exits 0, stopped exits 102, not installed exits 100
    #[clap(long, default_value = "false")]
    exit_code: bool,
}

// TODO: impl the health check if service is running
// such as data dir, config dir, core status.
pub async fn status(ctx: StatusCommand) -> Result<(), CommandError> {
    let manager = crate::utils::get_service_manager()?;
    status_with(manager.as_ref(), ctx).await
}

pub async fn status_with(
    manager: &dyn ServiceManager,
    ctx: StatusCommand,
) -> Result<(), CommandError> {
    status_with_probe(manager, ctx, Client::service_default().status()).await
}

async fn status_with_probe(
    manager: &dyn ServiceManager,
    ctx: StatusCommand,
    probe: impl Future<Output = client::Result<StatusResBody<'static>>>,
) -> Result<(), CommandError> {
    let label: ServiceLabel = SERVICE_LABEL.parse()?;
    let status = if ctx.skip_service_check {
        ServiceStatus::Running
    } else {
        crate::utils::service::status(manager, &label)?
    };
    tracing::debug!("Note that the service original state is: {:?}", status);
    let mut info = StatusInfo {
        name: Cow::Borrowed(APP_NAME),
        version: Cow::Borrowed(APP_VERSION),
        status: map_service_status(status),
        server: None,
    };
    if info.status == nyanpasu_ipc::types::ServiceStatus::Running {
        let manager_status = if ctx.skip_service_check {
            "skipped"
        } else {
            "running"
        };
        let server = match timeout(Duration::from_secs(3), probe).await {
            Ok(Ok(server)) => Some(server),
            Ok(Err(e)) => {
                tracing::warn!(manager_status, error = %e, "IPC /status failed; reporting the service as stopped");
                info.status = nyanpasu_ipc::types::ServiceStatus::Stopped;
                None
            }
            Err(e) => {
                tracing::warn!(manager_status, error = %e, "IPC /status timed out after 3s; reporting the service as stopped");
                info.status = nyanpasu_ipc::types::ServiceStatus::Stopped;
                None
            }
        };

        info = StatusInfo { server, ..info }
    }
    if ctx.json {
        println!("{}", simd_json::serde::to_string_pretty(&info)?);
    } else {
        println!("{info:#?}");
    }
    if ctx.exit_code {
        // The codes are `consts::ExitCode`'s, mapped from these variants by
        // `crate::handler` — the flag reuses the service's exit table rather
        // than inventing a second one.
        return match info.status {
            nyanpasu_ipc::types::ServiceStatus::Running => Ok(()),
            nyanpasu_ipc::types::ServiceStatus::Stopped => Err(CommandError::ServiceAlreadyStopped),
            nyanpasu_ipc::types::ServiceStatus::NotInstalled => {
                Err(CommandError::ServiceNotInstalled)
            }
        };
    }
    Ok(())
}

fn map_service_status(status: ServiceStatus) -> nyanpasu_ipc::types::ServiceStatus {
    match status {
        ServiceStatus::NotInstalled => nyanpasu_ipc::types::ServiceStatus::NotInstalled,
        ServiceStatus::Stopped(_) => nyanpasu_ipc::types::ServiceStatus::Stopped,
        ServiceStatus::Running => nyanpasu_ipc::types::ServiceStatus::Running,
    }
}

#[cfg(all(test, not(target_os = "macos")))]
mod tests {
    use super::*;
    use crate::cmds::test_support::{MockServiceManager, status_call};

    #[tokio::test(start_paused = true)]
    async fn failed_and_timed_out_probes_warn_and_keep_the_exit_code_contract() {
        use std::io::{Read, Seek};

        let mut logs = tempfile::tempfile().unwrap();
        let subscriber = tracing_subscriber::fmt()
            .with_ansi(false)
            .with_max_level(tracing::Level::WARN)
            .with_writer(logs.try_clone().unwrap())
            .finish();
        let _guard = tracing::subscriber::set_default(subscriber);
        let manager =
            MockServiceManager::with_statuses([ServiceStatus::Running, ServiceStatus::Running]);
        let command = |exit_code| StatusCommand {
            json: true,
            skip_service_check: false,
            exit_code,
        };

        let failure = async {
            Err(client::ClientError::EmptyData {
                operation: "/status",
            })
        };
        let result = status_with_probe(&manager, command(true), failure).await;
        assert!(matches!(result, Err(CommandError::ServiceAlreadyStopped)));
        status_with_probe(&manager, command(false), std::future::pending())
            .await
            .unwrap();

        logs.rewind().unwrap();
        let mut text = String::new();
        logs.read_to_string(&mut text).unwrap();
        for message in ["IPC /status failed", "IPC /status timed out"] {
            assert!(
                text.lines()
                    .any(|line| line.contains("WARN") && line.contains(message)),
                "{text}"
            );
        }
    }

    #[test]
    fn service_status_maps_onto_the_ipc_status() {
        assert_eq!(
            map_service_status(ServiceStatus::NotInstalled),
            nyanpasu_ipc::types::ServiceStatus::NotInstalled
        );
        assert_eq!(
            map_service_status(ServiceStatus::Stopped(None)),
            nyanpasu_ipc::types::ServiceStatus::Stopped
        );
        assert_eq!(
            map_service_status(ServiceStatus::Stopped(Some("details".into()))),
            nyanpasu_ipc::types::ServiceStatus::Stopped
        );
        assert_eq!(
            map_service_status(ServiceStatus::Running),
            nyanpasu_ipc::types::ServiceStatus::Running
        );
    }

    #[tokio::test]
    async fn status_reports_a_missing_service_without_probing_the_server() {
        let manager = MockServiceManager::with_statuses([ServiceStatus::NotInstalled]);

        status_with(
            &manager,
            StatusCommand {
                json: true,
                skip_service_check: false,
                exit_code: false,
            },
        )
        .await
        .unwrap();
        assert_eq!(manager.calls(), [status_call()]);
    }

    #[tokio::test]
    async fn the_exit_code_flag_reports_a_missing_service() {
        let manager = MockServiceManager::with_statuses([ServiceStatus::NotInstalled]);

        let result = status_with(
            &manager,
            StatusCommand {
                json: true,
                skip_service_check: false,
                exit_code: true,
            },
        )
        .await;

        assert!(matches!(result, Err(CommandError::ServiceNotInstalled)));
        assert_eq!(manager.calls(), [status_call()]);
    }

    #[tokio::test]
    async fn the_exit_code_flag_reports_a_stopped_service() {
        let manager = MockServiceManager::with_statuses([ServiceStatus::Stopped(None)]);

        let result = status_with(
            &manager,
            StatusCommand {
                json: true,
                skip_service_check: false,
                exit_code: true,
            },
        )
        .await;

        assert!(matches!(result, Err(CommandError::ServiceAlreadyStopped)));
    }

    #[tokio::test]
    async fn without_the_flag_a_missing_service_still_exits_successfully() {
        let manager = MockServiceManager::with_statuses([ServiceStatus::NotInstalled]);

        let result = status_with(
            &manager,
            StatusCommand {
                json: true,
                skip_service_check: false,
                exit_code: false,
            },
        )
        .await;

        assert!(result.is_ok());
    }
}
