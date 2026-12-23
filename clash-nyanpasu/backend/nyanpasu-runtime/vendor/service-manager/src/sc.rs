use crate::utils::wrap_output;

use super::{
    RestartPolicy, ServiceInstallCtx, ServiceLevel, ServiceManager, ServiceStartCtx,
    ServiceStopCtx, ServiceUninstallCtx,
};
use std::{
    borrow::Cow,
    ffi::{OsStr, OsString},
    fmt, io,
    process::{Command, Output, Stdio},
    thread,
    time::{Duration, Instant},
};

#[cfg(windows)]
mod shell_escape;

#[cfg(not(windows))]
mod shell_escape {
    use std::{borrow::Cow, ffi::OsStr};

    /// When not on windows, this will do nothing but return the input str
    pub fn escape(s: Cow<'_, OsStr>) -> Cow<'_, OsStr> {
        s
    }
}

static SC_EXE: &str = "sc.exe";

/// Configuration settings tied to sc.exe services
#[derive(Clone, Debug, Default, PartialEq, Eq)]
pub struct ScConfig {
    pub install: ScInstallConfig,
}

/// Configuration settings tied to sc.exe services during installation
#[derive(Clone, Debug, Default, PartialEq, Eq)]
pub struct ScInstallConfig {
    /// Type of windows service for install
    pub service_type: WindowsServiceType,

    /// Start type for windows service for install
    pub start_type: WindowsStartType,

    /// Severity of the error if the windows service fails when the computer is started
    pub error_severity: WindowsErrorSeverity,
}

#[derive(Copy, Clone, Debug, PartialEq, Eq, Hash)]
pub enum WindowsServiceType {
    /// Service runs in its own process. It does not share an executable file with other services
    Own,

    /// Service runs as a shared process. It shares an executable file with other services
    Share,

    /// Service is a driver
    Kernel,

    /// Service is a file-system driver
    FileSys,

    /// Server is a file system recognized driver (identifies file systems used on the computer)
    Rec,
}

impl Default for WindowsServiceType {
    fn default() -> Self {
        Self::Own
    }
}

impl fmt::Display for WindowsServiceType {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::Own => write!(f, "own"),
            Self::Share => write!(f, "share"),
            Self::Kernel => write!(f, "kernel"),
            Self::FileSys => write!(f, "filesys"),
            Self::Rec => write!(f, "rec"),
        }
    }
}

#[derive(Copy, Clone, Debug, PartialEq, Eq, Hash)]
pub enum WindowsStartType {
    /// Specifies a device driver that is loaded by the boot loader
    Boot,

    /// Specifies a device driver that is started during kernel initialization
    System,

    /// Specifies a service that automatically starts each time the computer is restarted. Note
    /// that the service runs even if no one logs on to the computer
    Auto,

    /// Specifies a service that must be started manually
    Demand,

    /// Specifies a service that cannot be started. To start a disabled service, change the start
    /// type to some other value.
    Disabled,
}

impl Default for WindowsStartType {
    fn default() -> Self {
        Self::Auto
    }
}

impl fmt::Display for WindowsStartType {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::Boot => write!(f, "boot"),
            Self::System => write!(f, "system"),
            Self::Auto => write!(f, "auto"),
            Self::Demand => write!(f, "demand"),
            Self::Disabled => write!(f, "disabled"),
        }
    }
}

#[derive(Copy, Clone, Debug, PartialEq, Eq, Hash)]
pub enum WindowsErrorSeverity {
    /// Specifies that the error is logged. A message box is displayed, informing the user that a service has failed to start. Startup will continue
    Normal,

    /// Specifies that the error is logged (if possible). The computer attempts to restart with the
    /// last-known good configuration. This could result in the computer being able to restart, but
    /// the service may still be unable to run
    Severe,

    /// Specifies that the error is logged (if possible). The computer attempts to restart with the
    /// last-known good configuration. If the last-known good configuration fails, startup also
    /// fails, and the boot process halts with a Stop error
    Critical,

    /// Specifies that the error is logged and startup continues. No notification is given to the
    /// user beyond recording the error in the event log
    Ignore,
}

impl Default for WindowsErrorSeverity {
    fn default() -> Self {
        Self::Normal
    }
}

impl fmt::Display for WindowsErrorSeverity {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::Normal => write!(f, "normal"),
            Self::Severe => write!(f, "severe"),
            Self::Critical => write!(f, "critical"),
            Self::Ignore => write!(f, "ignore"),
        }
    }
}

/// Implementation of [`ServiceManager`] for [Window Service](https://en.wikipedia.org/wiki/Windows_service)
/// leveraging [`sc.exe`](https://docs.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2012-r2-and-2012/cc754599(v=ws.11))
#[derive(Clone, Debug, Default, PartialEq, Eq)]
pub struct ScServiceManager {
    /// Configuration settings tied to rc.d services
    pub config: ScConfig,
}

impl ScServiceManager {
    /// Creates a new manager instance working with system services
    pub fn system() -> Self {
        Self::default()
    }

    /// Update manager to use the specified config
    pub fn with_config(self, config: ScConfig) -> Self {
        Self { config }
    }
}

impl ServiceManager for ScServiceManager {
    fn available(&self) -> io::Result<bool> {
        match which::which(SC_EXE) {
            Ok(_) => Ok(true),
            Err(which::Error::CannotFindBinaryPath) => Ok(false),
            Err(x) => Err(io::Error::new(io::ErrorKind::Other, x)),
        }
    }

    fn install(&self, ctx: ServiceInstallCtx) -> io::Result<()> {
        // sc.exe doesn't support restart policies through `sc create`.
        // Log a warning if user requested anything other than `Never`.
        match ctx.restart_policy {
            RestartPolicy::Never => {
                // This is fine, sc.exe services don't restart by default
            }
            RestartPolicy::Always { .. } | RestartPolicy::OnFailure { .. } | RestartPolicy::OnSuccess { .. } => {
                log::warn!(
                    "sc.exe does not support automatic restart policies through 'sc create'; service '{}' will not restart automatically. Use 'sc failure' to configure restart behavior manually.",
                    ctx.label.to_qualified_name()
                );
            }
        }

        let service_name = ctx.label.to_qualified_name();

        let service_type = OsString::from(self.config.install.service_type.to_string());
        let error_severity = OsString::from(self.config.install.error_severity.to_string());
        let start_type = if ctx.autostart {
            OsString::from("Auto")
        } else {
            // TODO: Perhaps it could be useful to make `start_type` an `Option`? That way you
            // could have `Auto`/`Demand` based on `autostart`, and if `start_type` is set, its
            // special value will override `autostart`.
            OsString::from(self.config.install.start_type.to_string())
        };

        // Build our binary including arguments, following similar approach as windows-service-rs
        let mut binpath = OsString::new();
        binpath.push(shell_escape::escape(Cow::Borrowed(ctx.program.as_ref())));
        for arg in ctx.args_iter() {
            binpath.push(" ");
            binpath.push(shell_escape::escape(Cow::Borrowed(arg)));
        }

        let display_name = OsStr::new(&service_name);

        wrap_output(sc_exe(
            "create",
            &service_name,
            [
                // type= {service_type}
                OsStr::new("type="),
                service_type.as_os_str(),
                // start= {start_type}
                OsStr::new("start="),
                start_type.as_os_str(),
                // error= {error_severity}
                OsStr::new("error="),
                error_severity.as_os_str(),
                // binpath= "{program} {args}"
                OsStr::new("binpath="),
                binpath.as_os_str(),
                // displayname= {display_name}
                OsStr::new("displayname="),
                display_name,
            ],
        )?)?;
        Ok(())
    }

    fn uninstall(&self, ctx: ServiceUninstallCtx) -> io::Result<()> {
        let service_name = ctx.label.to_qualified_name();
        wrap_output(sc_exe("delete", &service_name, [])?)?;
        Ok(())
    }

    fn start(&self, ctx: ServiceStartCtx) -> io::Result<()> {
        let service_name = ctx.label.to_qualified_name();
        wrap_output(sc_exe("start", &service_name, [])?)?;
        Ok(())
    }

    fn stop(&self, ctx: ServiceStopCtx) -> io::Result<()> {
        let service_name = ctx.label.to_qualified_name();
        wrap_output(sc_exe("stop", &service_name, [])?)?;
        Ok(())
    }

    fn level(&self) -> ServiceLevel {
        ServiceLevel::System
    }

    fn set_level(&mut self, level: ServiceLevel) -> io::Result<()> {
        match level {
            ServiceLevel::System => Ok(()),
            ServiceLevel::User => Err(io::Error::new(
                io::ErrorKind::Unsupported,
                "sc.exe does not support user-level services",
            )),
        }
    }

    fn status(&self, ctx: crate::ServiceStatusCtx) -> io::Result<crate::ServiceStatus> {
        let service_name = ctx.label.to_qualified_name();
        let query = || -> io::Result<Option<u32>> {
            let output = sc_exe("query", &service_name, [])?;
            if !output.status.success() && matches!(output.status.code(), Some(1060)) {
                // 1060 = The specified service does not exist as an installed service.
                return Ok(None);
            }
            // sc.exe writes its error text to stdout; wrap_output falls back to it.
            let output = wrap_output(output)?;
            let stdout = String::from_utf8_lossy(&output.stdout);
            sc_query_state(&stdout).map(Some).ok_or_else(|| {
                io::Error::new(
                    io::ErrorKind::InvalidData,
                    format!("Unrecognized `sc query` output: {stdout}"),
                )
            })
        };
        let state = settle_state(query, PENDING_POLL_INTERVAL, PENDING_TIMEOUT)?;
        Ok(state.map_or(crate::ServiceStatus::NotInstalled, state_to_status))
    }
}

fn sc_exe<'a>(
    cmd: &str,
    service_name: &str,
    args: impl IntoIterator<Item = &'a OsStr>,
) -> io::Result<Output> {
    let mut command = Command::new(SC_EXE);

    command
        .stdin(Stdio::null())
        .stdout(Stdio::piped())
        .stderr(Stdio::piped());

    command.arg(cmd).arg(service_name);

    for arg in args {
        command.arg(arg);
    }

    command.output()
}

/// `SERVICE_STATUS.dwCurrentState` values and the names `sc query` prints
/// next to them.
const SC_STATES: [(u32, &str); 7] = [
    (1, "STOPPED"),
    (2, "START_PENDING"),
    (3, "STOP_PENDING"),
    (4, "RUNNING"),
    (5, "CONTINUE_PENDING"),
    (6, "PAUSE_PENDING"),
    (7, "PAUSED"),
];

/// Extracts the service state code from `sc query` output.
///
/// The field labels of `sc query` are localized ("STATE" is "Состояние" on
/// Russian Windows, "ESTADO" on Spanish), and so may be the separator between
/// label and value. The value is not localized: it is always the numeric state
/// followed by its name, e.g. `4  RUNNING`. Look for that token pair on any
/// line, independent of label and separator.
fn sc_query_state(stdout: &str) -> Option<u32> {
    stdout.lines().find_map(|line| {
        let tokens: Vec<&str> = line.split_whitespace().collect();
        tokens.windows(2).find_map(|pair| {
            let code: u32 = pair[0].parse().ok()?;
            SC_STATES
                .iter()
                .any(|&(c, name)| c == code && name == pair[1])
                .then_some(code)
        })
    })
}

const PENDING_POLL_INTERVAL: Duration = Duration::from_millis(250);
const PENDING_TIMEOUT: Duration = Duration::from_secs(10);

/// `START_PENDING`, `STOP_PENDING`, `CONTINUE_PENDING` and `PAUSE_PENDING`.
fn is_pending(state: u32) -> bool {
    matches!(state, 2 | 3 | 5 | 6)
}

/// Queries the state until it leaves a pending state or `timeout` elapses.
///
/// A pending state has no faithful `ServiceStatus`: reporting
/// `START_PENDING` as stopped makes callers run `sc start` on a starting
/// service (error 1056), and reporting `STOP_PENDING` as stopped hides a
/// service that is still running. Waiting for the transition to finish gives
/// callers the state they are about to act on. `None` means not installed.
fn settle_state(
    mut query: impl FnMut() -> io::Result<Option<u32>>,
    interval: Duration,
    timeout: Duration,
) -> io::Result<Option<u32>> {
    let deadline = Instant::now() + timeout;
    loop {
        let state = query()?;
        match state {
            Some(state) if is_pending(state) && Instant::now() < deadline => {
                thread::sleep(interval)
            }
            _ => return Ok(state),
        }
    }
}

/// Only `STOPPED` is reported as stopped. A service that is paused, or still
/// pending after [`settle_state`] gave up, has a live process, so it is
/// reported as running.
fn state_to_status(state: u32) -> crate::ServiceStatus {
    match state {
        1 => crate::ServiceStatus::Stopped(None),
        _ => crate::ServiceStatus::Running,
    }
}

#[cfg(test)]
mod tests {
    use super::{sc_query_state, settle_state, state_to_status};
    use crate::ServiceStatus;
    use std::{io, time::Duration};

    fn settle(states: &[Option<u32>], timeout: Duration) -> (io::Result<Option<u32>>, usize) {
        let mut calls = 0;
        let result = settle_state(
            || {
                let state = states[calls.min(states.len() - 1)];
                calls += 1;
                Ok(state)
            },
            Duration::ZERO,
            timeout,
        );
        (result, calls)
    }

    const EN_RUNNING: &str = "\r\n\
SERVICE_NAME: svc\r\n\
        TYPE               : 10  WIN32_OWN_PROCESS\r\n\
        STATE              : 4  RUNNING\r\n\
                                (STOPPABLE, NOT_PAUSABLE, ACCEPTS_PRESHUTDOWN)\r\n\
        WIN32_EXIT_CODE    : 0  (0x0)\r\n";

    // Verbatim from Windows 11 with the Russian display language.
    const RU_RUNNING: &str = "\r\n\
Имя_службы: svc\r\n\
        Тип                : 10  WIN32_OWN_PROCESS\r\n\
        Состояние          : 4  RUNNING\r\n\
                                (STOPPABLE, NOT_PAUSABLE, ACCEPTS_PRESHUTDOWN)\r\n\
        Код_выхода_Win32   : 0  (0x0)\r\n";

    const RU_STOPPED: &str = "\r\n\
Имя_службы: svc\r\n\
        Тип                : 10  WIN32_OWN_PROCESS\r\n\
        Состояние          : 1  STOPPED\r\n\
        Код_выхода_Win32   : 1077  (0x435)\r\n";

    // Hypothetical layout with a full-width colon (U+FF1A) as separator.
    const FULLWIDTH_COLON_RUNNING: &str = "\r\n\
SERVICE_NAME：svc\r\n\
        種類               ： 10  WIN32_OWN_PROCESS\r\n\
        状態               ： 4  RUNNING\r\n";

    #[test]
    fn running_is_detected_in_english_output() {
        assert_eq!(sc_query_state(EN_RUNNING), Some(4));
    }

    #[test]
    fn running_is_detected_in_localized_output() {
        assert_eq!(sc_query_state(RU_RUNNING), Some(4));
    }

    #[test]
    fn state_does_not_depend_on_the_separator() {
        assert_eq!(sc_query_state(FULLWIDTH_COLON_RUNNING), Some(4));
    }

    #[test]
    fn stopped_is_detected() {
        assert_eq!(sc_query_state(RU_STOPPED), Some(1));
        assert_eq!(state_to_status(1), ServiceStatus::Stopped(None));
    }

    #[test]
    fn every_state_is_parsed() {
        for (code, name) in [
            (1, "STOPPED"),
            (2, "START_PENDING"),
            (3, "STOP_PENDING"),
            (4, "RUNNING"),
            (5, "CONTINUE_PENDING"),
            (6, "PAUSE_PENDING"),
            (7, "PAUSED"),
        ] {
            let line = format!("        STATE              : {code}  {name}\r\n");
            assert_eq!(sc_query_state(&line), Some(code), "{name}");
        }
    }

    #[test]
    fn pending_and_paused_states_are_not_stopped() {
        for state in 2..=7 {
            assert_eq!(
                state_to_status(state),
                ServiceStatus::Running,
                "state {state}"
            );
        }
    }

    #[test]
    fn pending_states_are_waited_out() {
        let long = Duration::from_secs(60);
        // START_PENDING -> RUNNING
        let (state, calls) = settle(&[Some(2), Some(2), Some(4)], long);
        assert_eq!((state.unwrap(), calls), (Some(4), 3));
        // STOP_PENDING -> STOPPED
        let (state, calls) = settle(&[Some(3), Some(1)], long);
        assert_eq!((state.unwrap(), calls), (Some(1), 2));
        // Settled states and "not installed" return immediately.
        assert_eq!(settle(&[Some(7)], long).1, 1);
        assert_eq!(settle(&[None], long).1, 1);
    }

    #[test]
    fn pending_state_is_returned_after_timeout() {
        let (state, _) = settle(&[Some(2)], Duration::ZERO);
        assert_eq!(state.unwrap(), Some(2));
    }

    #[test]
    fn query_errors_are_propagated() {
        let result = settle_state(
            || Err(io::Error::other("boom")),
            Duration::ZERO,
            Duration::from_secs(60),
        );
        assert!(result.is_err());
    }

    #[test]
    fn unrelated_output_has_no_state() {
        assert_eq!(sc_query_state(""), None);
        assert_eq!(
            sc_query_state("        TYPE               : 10  WIN32_OWN_PROCESS\r\n"),
            None
        );
        assert_eq!(
            sc_query_state("        STATE              : 4  STOPPED\r\n"),
            None
        );
    }
}
