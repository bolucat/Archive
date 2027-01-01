#![allow(dead_code)]
use std::{ffi::OsString, io::Result, time::Duration};

use nyanpasu_utils::runtime::block_on;
use tokio::{task::JoinHandle, time};
use tokio_util::sync::CancellationToken;
use windows_service::{
    define_windows_service,
    service::{
        ServiceControl, ServiceControlAccept, ServiceExitCode, ServiceState, ServiceStatus,
        ServiceType,
    },
    service_control_handler::{self, ServiceControlHandlerResult},
    service_dispatcher,
};

use nyanpasu_service::consts::{ExitCode, SERVICE_LABEL};

const SERVICE_TYPE: ServiceType = ServiceType::OWN_PROCESS;

pub fn run() -> Result<()> {
    service_dispatcher::start(SERVICE_LABEL, ffi_service_main).map_err(std::io::Error::other)
}

define_windows_service!(ffi_service_main, service_main);

pub fn service_main(args: Vec<OsString>) {
    if let Err(e) = run_service(args) {
        tracing::error!("Windows service error: {e:?}");
        eprintln!("Windows service error: {e:?}");
    }
}

const STOP_PENDING_TICK: Duration = Duration::from_secs(2);

/// Upper bound for legitimate shutdown work (in-flight start 30s, core stop 10s,
/// pipe drain 5s, with margin). Past this, checkpoint reporting stops so the
/// SCM can detect a hung service instead of seeing fake progress forever.
const STOP_PENDING_DEADLINE: Duration = Duration::from_secs(90);

fn stop_pending(checkpoint: u32) -> ServiceStatus {
    ServiceStatus {
        service_type: SERVICE_TYPE,
        current_state: ServiceState::StopPending,
        exit_code: ServiceExitCode::Win32(0),
        checkpoint,
        wait_hint: Duration::from_secs(10),
        process_id: Some(std::process::id()),
        controls_accepted: ServiceControlAccept::empty(),
    }
}

pub fn run_service(_arguments: Vec<OsString>) -> windows_service::Result<()> {
    let shutdown_token = CancellationToken::new();
    let shutdown_token_clone = shutdown_token.clone();
    let event_handler = move |control_event| -> ServiceControlHandlerResult {
        match control_event {
            ServiceControl::Interrogate => ServiceControlHandlerResult::NoError,
            ServiceControl::Stop => {
                tracing::info!("Received stop event. shutting down...");
                shutdown_token_clone.cancel();
                ServiceControlHandlerResult::NoError
            }
            ServiceControl::Preshutdown => {
                tracing::info!("Received shutdown event. shutting down...");
                shutdown_token_clone.cancel();
                ServiceControlHandlerResult::NoError
            }
            _ => ServiceControlHandlerResult::NotImplemented,
        }
    };
    // Register system service event handler
    let status_handle = service_control_handler::register(SERVICE_LABEL, event_handler)?;

    let pid = std::process::id();
    let next_status = ServiceStatus {
        // Should match the one from system service registry
        service_type: SERVICE_TYPE,
        // The new state
        current_state: ServiceState::Running,
        // Accept stop events when running
        controls_accepted: ServiceControlAccept::STOP | ServiceControlAccept::PRESHUTDOWN,
        // Used to report an error when starting or stopping only, otherwise must be zero
        exit_code: ServiceExitCode::Win32(0),
        // Only used for pending states, otherwise must be zero
        checkpoint: 0,
        // Only used for pending states, otherwise must be zero
        wait_hint: Duration::default(),
        process_id: Some(pid),
    };

    let server = nyanpasu_service::windows_service_shutdown_token();
    block_on(async {
        let worker = tokio::task::spawn_blocking(|| block_on(nyanpasu_service::handler()));
        let running = status_handle.set_service_status(next_status);
        if let Err(error) = &running {
            tracing::error!("failed to report RUNNING: {error}");
            shutdown_token.cancel();
        }
        let stopped = coordinate(worker, shutdown_token, server, |status| {
            if let Err(error) = status_handle.set_service_status(status) {
                tracing::warn!("failed to report STOP_PENDING: {error}");
            }
        })
        .await;
        // SCM may terminate the process as soon as it receives STOPPED.
        nyanpasu_service::shutdown_logging();
        status_handle.set_service_status(stopped)?;
        running
    })
}

async fn coordinate(
    mut worker: JoinHandle<ExitCode>,
    stop: CancellationToken,
    server: CancellationToken,
    mut report: impl FnMut(ServiceStatus),
) -> ServiceStatus {
    let shutdown = async {
        stop.cancelled().await;
        report(stop_pending(1));
        tracing::info!("Cancelling server shutdown token");
        server.cancel();
        let started = time::Instant::now();
        let mut checkpoint = 1;
        loop {
            time::sleep(STOP_PENDING_TICK).await;
            if started.elapsed() >= STOP_PENDING_DEADLINE {
                tracing::error!(
                    "shutdown exceeded {STOP_PENDING_DEADLINE:?}; ceasing SCM progress reports"
                );
                break;
            }
            checkpoint += 1;
            report(stop_pending(checkpoint));
        }
    };
    let result = tokio::select! {
        biased;
        result = &mut worker => result,
        // After the deadline keep waiting, but let SCM detect the hang.
        _ = shutdown => worker.await,
    };
    let exit_code = match result {
        Ok(ExitCode::Normal) => {
            tracing::info!("Service stopped.");
            ServiceExitCode::NO_ERROR
        }
        Ok(code) => {
            let code = code as u32;
            tracing::error!(code, "service handler failed");
            ServiceExitCode::ServiceSpecific(code)
        }
        Err(error) => {
            tracing::error!(%error, "service handler thread failed");
            ServiceExitCode::ServiceSpecific(ExitCode::Other as u32)
        }
    };
    ServiceStatus {
        current_state: ServiceState::Stopped,
        controls_accepted: ServiceControlAccept::empty(),
        exit_code,
        checkpoint: 0,
        wait_hint: Duration::ZERO,
        process_id: None,
        service_type: SERVICE_TYPE,
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn early_exit(handler: impl FnOnce() -> ExitCode + Send + 'static) -> ServiceExitCode {
        let server = CancellationToken::new();
        let stopped = time::timeout(
            Duration::from_secs(5),
            coordinate(
                tokio::task::spawn_blocking(handler),
                CancellationToken::new(),
                server.clone(),
                |_| panic!("no stop was requested"),
            ),
        )
        .await
        .expect("worker completion must wake the coordinator");
        assert!(!server.is_cancelled());
        assert_eq!(stopped.current_state, ServiceState::Stopped);
        stopped.exit_code
    }

    #[tokio::test]
    async fn early_success_stops_the_service() {
        assert_eq!(
            early_exit(|| ExitCode::Normal).await,
            ServiceExitCode::NO_ERROR
        );
    }

    #[tokio::test]
    async fn early_failure_preserves_the_service_code() {
        assert_eq!(
            early_exit(|| ExitCode::PermissionDenied).await,
            ServiceExitCode::ServiceSpecific(64)
        );
    }

    #[tokio::test]
    async fn a_panicking_worker_reports_failure() {
        assert_eq!(
            early_exit(|| panic!("startup failed")).await,
            ServiceExitCode::ServiceSpecific(1)
        );
    }

    #[tokio::test(start_paused = true)]
    async fn scm_stop_cancels_the_server_and_reports_progress_until_it_finishes() {
        let stop = CancellationToken::new();
        let server = CancellationToken::new();
        let worker = tokio::spawn({
            let server = server.clone();
            async move {
                server.cancelled().await;
                time::sleep(Duration::from_secs(5)).await;
                ExitCode::Normal
            }
        });
        let mut checkpoints = Vec::new();
        stop.cancel();
        let stopped = coordinate(worker, stop, server, |status| {
            assert_eq!(status.current_state, ServiceState::StopPending);
            checkpoints.push(status.checkpoint);
        })
        .await;
        assert_eq!(checkpoints, [1, 2, 3]);
        assert_eq!(stopped.current_state, ServiceState::Stopped);
        assert_eq!(stopped.exit_code, ServiceExitCode::NO_ERROR);
    }

    #[tokio::test(start_paused = true)]
    async fn a_slow_shutdown_stops_heartbeats_but_still_waits_for_the_worker() {
        let stop = CancellationToken::new();
        stop.cancel();
        let worker = tokio::spawn(async {
            time::sleep(STOP_PENDING_DEADLINE + STOP_PENDING_TICK).await;
            ExitCode::Other
        });
        let mut last = 0;
        let stopped = coordinate(worker, stop, CancellationToken::new(), |status| {
            last = status.checkpoint;
        })
        .await;
        assert_eq!(last, 45);
        assert_eq!(stopped.exit_code, ServiceExitCode::ServiceSpecific(1));
    }
}
