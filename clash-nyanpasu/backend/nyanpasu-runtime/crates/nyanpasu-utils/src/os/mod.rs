#![allow(unused_imports)]
#![allow(dead_code)]

//! Operating-system and process helpers.

mod child;
pub mod elevated;
mod os_impl;
pub use child::*;
pub use elevated::*;
pub use os_impl::*;
use std::fmt::Debug;
use sysinfo::{Pid, ProcessRefreshKind, RefreshKind, System};
use tracing_attributes::instrument;

use std::{ffi::OsStr, fmt::Display, io::Error as IoError, path::Path};
use tokio::{fs::OpenOptions, io::AsyncWriteExt};

#[instrument]
pub async fn create_pid_file<T>(path: T, pid: u32) -> Result<(), std::io::Error>
where
    T: AsRef<Path> + std::fmt::Debug,
{
    let path = path.as_ref();
    let mut file = OpenOptions::new()
        .write(true)
        .create(true)
        .truncate(true)
        .open(path)
        .await?;
    file.write_all(pid.to_string().as_bytes()).await?;
    // A tokio file finishes writes in the background; without a flush a
    // reader can still observe the truncated, empty file.
    file.flush().await?;
    Ok(())
}

#[instrument]
pub async fn get_pid_from_file<T>(path: T) -> Option<u32>
where
    T: AsRef<Path> + std::fmt::Debug,
{
    let path = path.as_ref();
    let content = tokio::fs::read_to_string(path).await.unwrap_or_default();
    let pid = content.trim().parse().ok()?;
    Some(pid)
}

#[instrument]
pub fn pid_exists<Name: AsRef<str> + Debug>(pid: u32, validator: Option<&[Name]>) -> bool {
    let kind = RefreshKind::nothing()
        .with_processes(ProcessRefreshKind::nothing().with_exe(sysinfo::UpdateKind::OnlyIfNotSet));
    let mut system = System::new_with_specifics(kind);
    system.refresh_specifics(kind);
    system
        .process(Pid::from_u32(pid))
        .is_some_and(|p| match validator {
            Some(validator) => validator
                .iter()
                .map(|v| v.as_ref())
                // FIXME: this validator is designed for core name, it use the ascii name of the process. So it always correct.
                // If in future, our tool introduce the non-ascii name, we need to change this validator, use the encoding-rs crate to decode the name.
                .any(|v| {
                    p.exe()
                        .is_some_and(|exe| exe.to_string_lossy().to_lowercase().contains(v))
                }),
            None => true,
        })
}

#[instrument]
pub async fn kill_pid<Name: AsRef<str> + Debug>(
    pid: u32,
    validator: Option<&[Name]>,
) -> Result<(), std::io::Error> {
    tracing::debug!("kill pid: {}", pid);
    if pid_exists(pid, validator) {
        tracing::debug!("pid exists, kill it");
        #[cfg(not(target_os = "android"))]
        {
            let list = kill_tree::tokio::kill_tree(pid)
                .await
                .map_err(|e| IoError::other(format!("kill error: {e:?}")))?;
            for p in list {
                if matches!(p, kill_tree::Output::Killed { .. }) {
                    tracing::info!("process is killed: {:?}", p);
                }
            }
        }
        #[cfg(target_os = "android")]
        terminate_tree(pid)?;
    }
    Ok(())
}

/// Sends `SIGTERM` to `root` and its descendants, children first, as `kill_tree` does on the
/// platforms it supports. Built for Linux tests because Android tests cannot run on the host.
#[cfg(any(target_os = "android", all(test, target_os = "linux")))]
fn terminate_tree(root: u32) -> std::io::Result<()> {
    use nix::{
        errno::Errno,
        sys::signal::{Signal, kill},
    };

    // The kernel's idle and init processes, which `kill_tree` also refuses.
    if root <= 1 {
        return Err(IoError::other(format!("refusing to kill process {root}")));
    }
    // Threads are listed as processes unless excluded, and signalling one signals its process.
    let kind = RefreshKind::nothing().with_processes(ProcessRefreshKind::nothing().without_tasks());
    let system = System::new_with_specifics(kind);
    let mut tree = vec![Pid::from_u32(root)];
    let mut next = 0;
    while let Some(&parent) = tree.get(next) {
        next += 1;
        tree.extend(
            system
                .processes()
                .iter()
                .filter(|(_, process)| process.parent() == Some(parent))
                .map(|(&pid, _)| pid),
        );
    }
    for pid in tree.into_iter().rev() {
        match kill(nix::unistd::Pid::from_raw(pid.as_u32() as i32), Signal::SIGTERM) {
            Ok(()) => tracing::info!(%pid, "process is killed"),
            Err(Errno::ESRCH) => {}
            Err(error) => return Err(error.into()),
        }
    }
    Ok(())
}

#[instrument]
pub async fn kill_by_pid_file<T, Name: AsRef<str> + Debug>(
    path: T,
    validator: Option<&[Name]>,
) -> Result<(), std::io::Error>
where
    T: AsRef<Path> + std::fmt::Debug,
{
    let pid = match get_pid_from_file(&path).await {
        Some(pid) => pid,
        None => {
            tracing::debug!("pid file not found or parsing error, skip");
            return Ok(());
        }
    };
    kill_pid(pid, validator).await?;
    tokio::fs::remove_file(path).await
}

#[cfg(all(test, target_os = "linux"))]
mod tests {
    use std::{
        io::{BufRead as _, BufReader},
        os::unix::process::ExitStatusExt as _,
        process::{Command, Stdio},
    };

    #[test]
    fn terminate_tree_reaches_grandchildren() {
        // The shell prints its child's pid, so the tree exists once the line arrives.
        let mut child = Command::new("sh")
            .args(["-c", "sleep 60 & echo $!; wait"])
            .stdout(Stdio::piped())
            .spawn()
            .unwrap();
        let mut line = String::new();
        BufReader::new(child.stdout.take().unwrap())
            .read_line(&mut line)
            .unwrap();
        let grandchild = line.trim().to_owned();

        super::terminate_tree(child.id()).unwrap();

        assert_eq!(child.wait().unwrap().signal(), Some(libc::SIGTERM));
        // The signal is already sent; the exit itself, or its reaping, may take a moment.
        let deadline = std::time::Instant::now() + std::time::Duration::from_secs(10);
        while std::fs::read_to_string(format!("/proc/{grandchild}/stat"))
            .is_ok_and(|stat| !stat.contains(") Z ") && !stat.contains(") X "))
        {
            assert!(std::time::Instant::now() < deadline, "the grandchild survived");
            std::thread::yield_now();
        }
    }

    #[test]
    fn terminate_tree_refuses_init() {
        assert!(super::terminate_tree(1).is_err());
    }
}
