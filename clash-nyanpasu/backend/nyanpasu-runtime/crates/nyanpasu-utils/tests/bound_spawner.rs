#![cfg(all(target_os = "linux", feature = "process"))]

use std::{
    io::{BufRead, BufReader},
    process::{Command as StdCommand, Stdio},
    sync::Arc,
    time::{Duration, Instant},
};

use nyanpasu_utils::process::{BoundSpawner, Command};

fn process_alive_not_zombie(pid: u32) -> bool {
    let Ok(stat) = std::fs::read_to_string(format!("/proc/{pid}/stat")) else {
        return false;
    };
    let Some(after_comm) = stat.rsplit_once(')').map(|(_, rest)| rest.trim_start()) else {
        return false;
    };
    !matches!(after_comm.as_bytes().first(), Some(b'Z' | b'X'))
}

#[tokio::test(flavor = "multi_thread", worker_threads = 2)]
async fn auxiliary_thread_exit_does_not_kill_bound_child() {
    let spawner = Arc::new(BoundSpawner::new().expect("start bound spawner"));
    let rt = tokio::runtime::Handle::current();

    // Spawn from a short-lived auxiliary OS thread that immediately exits after spawn returns.
    let spawn_spawner = Arc::clone(&spawner);
    let (handle, _events) = std::thread::spawn(move || {
        rt.block_on(async move {
            Command::new("/bin/sleep")
                .arg("30")
                .bound_spawner(spawn_spawner)
                .spawn()
                .await
                .expect("spawn bound child from auxiliary thread")
        })
    })
    .join()
    .expect("auxiliary thread must exit cleanly");

    let pid = handle.pid();
    tokio::time::sleep(Duration::from_millis(300)).await;
    assert!(
        process_alive_not_zombie(pid),
        "child {pid} must stay alive after the auxiliary calling thread exits"
    );
    assert!(
        tokio::time::timeout(Duration::from_millis(100), handle.wait())
            .await
            .is_err(),
        "bound child must not terminate early"
    );

    handle.kill().await.expect("kill child");
    let _ = handle.wait().await;
}

#[test]
fn host_sigkill_terminates_bound_child_without_orphan() {
    if std::env::var_os("NYANPASU_BOUND_SPAWNER_HOST_HELPER").is_some() {
        let rt = tokio::runtime::Builder::new_multi_thread()
            .worker_threads(2)
            .enable_all()
            .build()
            .expect("helper tokio runtime");
        rt.block_on(async {
            let spawner = Arc::new(BoundSpawner::new().expect("helper spawner"));
            let (handle, _events) = Command::new("/bin/sleep")
                .arg("60")
                .bound_spawner(spawner)
                .spawn()
                .await
                .expect("helper spawn child");
            println!("CHILD_PID={}", handle.pid());
            std::future::pending::<()>().await;
        });
        return;
    }

    let exe = std::env::current_exe().expect("current test exe");
    let mut host = StdCommand::new(exe)
        .args([
            "--exact",
            "host_sigkill_terminates_bound_child_without_orphan",
            "--nocapture",
        ])
        .env("NYANPASU_BOUND_SPAWNER_HOST_HELPER", "1")
        .stdout(Stdio::piped())
        .stderr(Stdio::inherit())
        .spawn()
        .expect("spawn helper host process");

    let stdout = host.stdout.take().expect("helper stdout");
    let mut reader = BufReader::new(stdout);
    let mut child_pid = None;
    let mut line = String::new();
    while reader.read_line(&mut line).expect("read helper stdout") > 0 {
        if let Some(pid_str) = line.trim().strip_prefix("CHILD_PID=") {
            child_pid = Some(pid_str.parse::<u32>().expect("numeric child pid"));
            break;
        }
        line.clear();
    }
    let child_pid = child_pid.expect("helper must report CHILD_PID");
    assert!(
        process_alive_not_zombie(child_pid),
        "child {child_pid} should be running before host SIGKILL"
    );

    let host_pid = host.id() as libc::pid_t;
    // SAFETY: sending SIGKILL to the helper child we just spawned.
    assert_eq!(unsafe { libc::kill(host_pid, libc::SIGKILL) }, 0);
    let _ = host.wait();

    let deadline = Instant::now() + Duration::from_secs(3);
    while Instant::now() < deadline {
        if !process_alive_not_zombie(child_pid) {
            return;
        }
        std::thread::sleep(Duration::from_millis(25));
    }
    // Best-effort cleanup if the assertion is about to fail.
    unsafe {
        libc::kill(child_pid as libc::pid_t, libc::SIGKILL);
    }
    panic!("bound child {child_pid} survived host SIGKILL as an orphan");
}
