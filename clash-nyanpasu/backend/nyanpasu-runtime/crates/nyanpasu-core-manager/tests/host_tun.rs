//! The host's TUN device across transactions: opened only after validation passes, inherited only
//! while spawning a core that uses it, restored on rollback, and closed once no live core uses it.

mod common;

use std::{
    sync::{
        Arc, Mutex, OnceLock,
        atomic::{AtomicBool, AtomicUsize, Ordering},
    },
    time::Duration,
};

use camino::{Utf8Path, Utf8PathBuf};
use nyanpasu_core_manager::{
    CoreManager, CoreState, Error, HostTun, HostTunError, HostTunRequest, InstanceSpec,
    ManagerOptions, manager::ApplyOutcome, runtime::BoxFuture,
};
use nyanpasu_utils::process::RestartPolicy;
use tokio::sync::Notify;

struct FakeTun {
    binary: Utf8PathBuf,
    open: Mutex<Option<(HostTunRequest, i32)>>,
    last: Mutex<i32>,
    open_calls: AtomicUsize,
    inheritable_enables: AtomicUsize,
    reuse_descriptor: AtomicBool,
    refuse: AtomicBool,
    inheritable: AtomicBool,
    closed: Notify,
}

impl HostTun for FakeTun {
    fn core_binary(&self) -> Option<&Utf8Path> {
        Some(&self.binary)
    }

    fn open<'a>(&'a self, request: &'a HostTunRequest) -> BoxFuture<'a, Result<i32, HostTunError>> {
        Box::pin(async move {
            self.open_calls.fetch_add(1, Ordering::SeqCst);
            if self.refuse.load(Ordering::SeqCst) {
                return Err(HostTunError("refused".into()));
            }
            let mut open = self.open.lock().unwrap();
            if let Some((current, descriptor)) = open.as_ref()
                && current == request
            {
                return Ok(*descriptor);
            }
            let descriptor = if self.reuse_descriptor.load(Ordering::SeqCst)
                && let Some((_, descriptor)) = open.as_ref()
            {
                *descriptor
            } else {
                let mut last = self.last.lock().unwrap();
                *last += 1;
                *last
            };
            *open = Some((request.clone(), descriptor));
            Ok(descriptor)
        })
    }

    fn set_inheritable(&self, inheritable: bool) {
        if inheritable {
            self.inheritable_enables.fetch_add(1, Ordering::SeqCst);
        }
        self.inheritable.store(inheritable, Ordering::SeqCst);
    }

    fn close(&self) -> BoxFuture<'_, ()> {
        Box::pin(async move {
            *self.open.lock().unwrap() = None;
            self.closed.notify_waiters();
        })
    }
}

struct Host {
    _guard: tempfile::TempDir,
    dir: Utf8PathBuf,
    port: u16,
    tun: Arc<FakeTun>,
    manager: CoreManager,
}

/// Copies `fake-core` under a second path once per test binary before any child is forked,
/// avoiding the Linux `ETXTBSY` race between `std::fs::copy` and concurrent `fork()` calls.
fn inheriting_core_bin() -> Utf8PathBuf {
    static BIN: OnceLock<(tempfile::TempDir, Utf8PathBuf)> = OnceLock::new();
    BIN.get_or_init(|| {
        let (guard, dir) = common::utf8_tempdir();
        let binary = dir.join(format!("inheriting-core{}", std::env::consts::EXE_SUFFIX));
        std::fs::copy(common::fake_core_bin(), &binary).unwrap();
        (guard, binary)
    })
    .1
    .clone()
}

impl Host {
    async fn new() -> Self {
        let (guard, dir) = common::utf8_tempdir();
        let tun = Arc::new(FakeTun {
            binary: inheriting_core_bin(),
            open: Mutex::new(None),
            last: Mutex::new(100),
            open_calls: AtomicUsize::new(0),
            inheritable_enables: AtomicUsize::new(0),
            reuse_descriptor: AtomicBool::new(false),
            refuse: AtomicBool::new(false),
            inheritable: AtomicBool::new(false),
            closed: Notify::new(),
        });
        let manager = CoreManager::builder(ManagerOptions {
            runtime_dir: Some(dir.join("runtime")),
            ..ManagerOptions::default()
        })
        .host_tun(tun.clone())
        .build()
        .await
        .unwrap();
        Self {
            _guard: guard,
            dir,
            port: common::free_port(),
            tun,
            manager,
        }
    }

    fn spec(&self, body: &str) -> InstanceSpec {
        let config = common::write_config(
            &self.dir,
            &format!("external-controller: 127.0.0.1:{}\n{body}\n", self.port),
        );
        common::mihomo_spec(&self.dir, config)
    }

    async fn reconcile(&self, body: &str) -> ApplyOutcome {
        self.manager.reconcile(self.spec(body), None).await.unwrap()
    }

    async fn effective_tun(&self) -> yaml_serde::Value {
        self.manager.effective_config().await.unwrap().config["tun"].clone()
    }

    fn is_open(&self) -> bool {
        self.tun.open.lock().unwrap().is_some()
    }

    fn open_device(&self) -> Option<(HostTunRequest, i32)> {
        self.tun.open.lock().unwrap().clone()
    }
}

#[tokio::test]
async fn the_device_lives_as_long_as_a_core_uses_it() {
    let host = Host::new().await;

    host.reconcile("tun: {enable: false}").await;
    assert!(!host.is_open());
    assert_eq!(host.tun.inheritable_enables.load(Ordering::SeqCst), 0);

    // Same process, other executable and an inherited descriptor: only a new process has both.
    let outcome = host.reconcile("tun: {enable: true}").await;
    assert!(
        matches!(outcome, ApplyOutcome::Switched { .. }),
        "{outcome:?}"
    );
    assert_eq!(host.effective_tun().await["file-descriptor"], 101);
    assert_eq!(host.tun.inheritable_enables.load(Ordering::SeqCst), 1);
    // Close-on-exec is restored in the host immediately after the core spawns.
    assert!(!host.tun.inheritable.load(Ordering::SeqCst));

    let outcome = host.reconcile("tun: {enable: true}").await;
    assert!(matches!(outcome, ApplyOutcome::Noop { .. }), "{outcome:?}");
    assert!(host.is_open());
    assert_eq!(host.tun.inheritable_enables.load(Ordering::SeqCst), 1);

    let outcome = host.reconcile("tun: {enable: false}").await;
    assert!(
        matches!(outcome, ApplyOutcome::Switched { .. }),
        "{outcome:?}"
    );
    assert!(!host.is_open());
    assert_eq!(host.tun.inheritable_enables.load(Ordering::SeqCst), 1);
    assert!(!host.tun.inheritable.load(Ordering::SeqCst));

    host.reconcile("tun: {enable: true}").await;
    assert!(host.is_open());
    host.manager.stop().await.unwrap();
    assert!(!host.is_open());
}

#[tokio::test]
async fn a_changed_device_or_listener_starts_a_new_process() {
    let host = Host::new().await;
    host.reconcile("tun: {enable: true}").await;

    // The running core would close its descriptor with the old listener.
    let outcome = host
        .reconcile("tun: {enable: true, dns-hijack: ['any:53']}")
        .await;
    assert!(
        matches!(outcome, ApplyOutcome::Switched { .. }),
        "{outcome:?}"
    );
    assert_eq!(host.effective_tun().await["file-descriptor"], 101);

    let outcome = host.reconcile("tun: {enable: true, mtu: 1400}").await;
    assert!(
        matches!(outcome, ApplyOutcome::Switched { .. }),
        "{outcome:?}"
    );
    assert_eq!(host.effective_tun().await["file-descriptor"], 102);

    // Even if the host closed the old device first and the OS reused the same descriptor number,
    // a new device request still starts a new process rather than hot-reloading `dns`.
    host.tun.reuse_descriptor.store(true, Ordering::SeqCst);
    let outcome = host
        .reconcile("dns: {fake-ip-range: 28.0.0.1/8}\ntun: {enable: true, mtu: 1400}")
        .await;
    assert!(
        matches!(outcome, ApplyOutcome::Switched { .. }),
        "{outcome:?}"
    );
    assert_eq!(host.effective_tun().await["file-descriptor"], 102);

    host.manager.shutdown().await.unwrap();
    assert!(!host.is_open());
}

#[tokio::test]
async fn a_refused_device_leaves_the_core_running_without_tun() {
    let host = Host::new().await;
    host.tun.refuse.store(true, Ordering::SeqCst);

    let outcome = host.reconcile("tun: {enable: true}").await;
    assert!(
        matches!(outcome, ApplyOutcome::Started { .. }),
        "{outcome:?}"
    );
    assert_eq!(host.effective_tun().await["enable"], false);

    // The same configuration takes effect once the device can be opened.
    host.tun.refuse.store(false, Ordering::SeqCst);
    host.reconcile("tun: {enable: true}").await;
    assert_eq!(host.effective_tun().await["enable"], true);

    host.manager.shutdown().await.unwrap();
}

#[tokio::test]
async fn rejected_transactions_never_open_or_replace_the_device() {
    let host = Host::new().await;

    // Cold-start CAS conflict must not open the host's VPN device.
    let stale_revision = nyanpasu_core_manager::RevisionId {
        epoch: common::epoch(99),
        generation: 1,
        effective_hash: "stale".into(),
    };
    let error = host
        .manager
        .reconcile(
            host.spec("tun: {enable: true}"),
            Some(stale_revision.clone()),
        )
        .await
        .unwrap_err();
    assert!(matches!(error, Error::RevisionConflict { .. }), "{error:?}");
    assert_eq!(host.tun.open_calls.load(Ordering::SeqCst), 0);
    assert!(!host.is_open());

    // Cold-start `-t` dry-run failure must not open the host's VPN device either.
    let error = host
        .manager
        .reconcile(
            host.spec("tun: {enable: true}\nx-fake-core: {check-fail: 'invalid rule'}"),
            None,
        )
        .await
        .unwrap_err();
    assert!(matches!(error, Error::ConfigCheckFailed(_)), "{error:?}");
    assert_eq!(host.tun.open_calls.load(Ordering::SeqCst), 0);
    assert!(!host.is_open());

    // Start a live core using `fd 101` (`mtu: 9000`).
    host.reconcile("tun: {enable: true}").await;
    let initial = host.open_device().expect("initial device");
    assert_eq!(initial.1, 101);
    assert_eq!(initial.0.mtu, 9000);
    let opens_after_start = host.tun.open_calls.load(Ordering::SeqCst);

    // Neither a CAS conflict nor a failed `-t` check may replace the running core's open device.
    let error = host
        .manager
        .reconcile(
            host.spec("tun: {enable: true, mtu: 1400}"),
            Some(stale_revision),
        )
        .await
        .unwrap_err();
    assert!(matches!(error, Error::RevisionConflict { .. }), "{error:?}");
    assert_eq!(host.open_device(), Some(initial.clone()));
    assert_eq!(
        host.tun.open_calls.load(Ordering::SeqCst),
        opens_after_start
    );

    let error = host
        .manager
        .reconcile(
            host.spec("tun: {enable: true, mtu: 1400}\nx-fake-core: {check-fail: 'bad syntax'}"),
            None,
        )
        .await
        .unwrap_err();
    assert!(matches!(error, Error::ConfigCheckFailed(_)), "{error:?}");
    assert_eq!(host.open_device(), Some(initial));
    assert_eq!(
        host.tun.open_calls.load(Ordering::SeqCst),
        opens_after_start
    );
    assert_eq!(host.effective_tun().await["file-descriptor"], 101);

    host.manager.shutdown().await.unwrap();
}

#[tokio::test]
async fn failed_switch_rolls_back_and_restores_the_previous_device() {
    let host = Host::new().await;

    // Cold-start without TUN, then fail a switch to TUN ON: rollback must close the unused device.
    host.reconcile("tun: {enable: false}").await;
    let outcome = host
        .reconcile("tun: {enable: true}\nx-fake-core: {exit-code: 23}")
        .await;
    assert!(
        matches!(outcome, ApplyOutcome::RolledBack { .. }),
        "{outcome:?}"
    );
    assert!(!host.is_open());
    assert_eq!(host.effective_tun().await["enable"], false);

    // Now run with `mtu: 9000` (`fd 102`), then fail a switch to `mtu: 1400` (`fd 103`):
    // rollback must reopen `mtu: 9000` (`fd 104`) and update the relaunched epoch's config to it.
    host.reconcile("tun: {enable: true}").await;
    assert_eq!(host.effective_tun().await["file-descriptor"], 102);

    let outcome = host
        .reconcile("tun: {enable: true, mtu: 1400}\nx-fake-core: {exit-code: 23}")
        .await;
    assert!(
        matches!(outcome, ApplyOutcome::RolledBack { .. }),
        "{outcome:?}"
    );
    let (reopened_request, reopened_fd) = host.open_device().expect("restored device");
    assert_eq!(reopened_request.mtu, 9000);
    assert_eq!(reopened_fd, 104);
    assert_eq!(host.effective_tun().await["mtu"], 9000);
    assert_eq!(host.effective_tun().await["file-descriptor"], 104);

    host.manager.shutdown().await.unwrap();
    assert!(!host.is_open());
}

#[tokio::test]
async fn a_core_that_dies_for_good_closes_the_device_without_a_transaction() {
    let host = Host::new().await;
    let mut spec = host.spec("tun: {enable: true}");
    spec.options.restart_policy = RestartPolicy::Never;

    host.manager.reconcile(spec, None).await.unwrap();
    assert!(host.is_open());
    let CoreState::Running { pid, .. } = host.manager.status().state else {
        panic!("core is not running")
    };

    let closed = host.tun.closed.notified();
    nyanpasu_utils::os::kill_pid::<String>(pid, None)
        .await
        .unwrap();
    tokio::time::timeout(Duration::from_secs(10), closed)
        .await
        .expect("the host TUN device closes when the core dies for good");
    assert!(!host.is_open());
    assert!(matches!(
        host.manager.status().state,
        CoreState::Stopped { .. }
    ));

    host.manager.shutdown().await.unwrap();
}

#[cfg(target_os = "linux")]
#[tokio::test]
async fn only_the_core_inherits_a_real_descriptor_across_spawns_and_crashes() {
    use std::os::{
        fd::{AsRawFd as _, OwnedFd},
        unix::net::UnixDatagram,
    };

    struct RealFdTun {
        binary: Utf8PathBuf,
        open: Mutex<Option<(HostTunRequest, OwnedFd)>>,
        peer: Mutex<Option<UnixDatagram>>,
    }

    impl HostTun for RealFdTun {
        fn core_binary(&self) -> Option<&Utf8Path> {
            Some(&self.binary)
        }

        fn open<'a>(
            &'a self,
            request: &'a HostTunRequest,
        ) -> BoxFuture<'a, Result<i32, HostTunError>> {
            Box::pin(async move {
                let mut open = self.open.lock().unwrap();
                if let Some((current, fd)) = open.as_ref()
                    && current == request
                {
                    return Ok(fd.as_raw_fd());
                }
                let (left, right) =
                    UnixDatagram::pair().map_err(|error| HostTunError(error.to_string()))?;
                let owned = OwnedFd::from(left);
                let raw = owned.as_raw_fd();
                *self.peer.lock().unwrap() = Some(right);
                *open = Some((request.clone(), owned));
                Ok(raw)
            })
        }

        fn set_inheritable(&self, inheritable: bool) {
            let open = self.open.lock().unwrap();
            let Some((_, fd)) = open.as_ref() else {
                return;
            };
            let flags = if inheritable { 0 } else { libc::FD_CLOEXEC };
            // SAFETY: `fd` is owned by `self.open` for the duration of this lock.
            assert_ne!(
                unsafe { libc::fcntl(fd.as_raw_fd(), libc::F_SETFD, flags) },
                -1
            );
        }

        fn close(&self) -> BoxFuture<'_, ()> {
            Box::pin(async move {
                *self.open.lock().unwrap() = None;
                *self.peer.lock().unwrap() = None;
            })
        }
    }

    fn has_cloexec(fd: i32) -> bool {
        // SAFETY: `F_GETFD` reads descriptor flags without mutating state.
        let flags = unsafe { libc::fcntl(fd, libc::F_GETFD) };
        assert_ne!(flags, -1);
        (flags & libc::FD_CLOEXEC) != 0
    }

    let (_guard, dir) = common::utf8_tempdir();
    let tun = Arc::new(RealFdTun {
        binary: inheriting_core_bin(),
        open: Mutex::new(None),
        peer: Mutex::new(None),
    });
    let manager = CoreManager::builder(ManagerOptions {
        runtime_dir: Some(dir.join("runtime")),
        ..ManagerOptions::default()
    })
    .host_tun(tun.clone())
    .build()
    .await
    .unwrap();

    let port = common::free_port();
    let state_file = dir.join("respawn.txt");
    let config = common::write_config(
        &dir,
        &format!(
            "external-controller: 127.0.0.1:{port}\n\
             tun: {{enable: true}}\n\
             x-fake-core:\n  crash-after-ms: 250\n  crash-times: 1\n  state-file: '{state_file}'\n"
        ),
    );
    let mut status_rx = manager.subscribe();
    manager
        .reconcile(common::mihomo_spec(&dir, config), None)
        .await
        .unwrap();

    let raw_fd = tun.open.lock().unwrap().as_ref().unwrap().1.as_raw_fd();
    let CoreState::Running { pid: first_pid, .. } = manager.status().state else {
        panic!("expected running core");
    };
    assert!(
        std::path::Path::new(&format!("/proc/{first_pid}/fd/{raw_fd}")).exists(),
        "initial core must inherit the open TUN descriptor"
    );
    assert!(
        has_cloexec(raw_fd),
        "FD_CLOEXEC must be restored in the host process right after launch"
    );

    let respawned_pid = tokio::time::timeout(Duration::from_secs(10), async {
        loop {
            status_rx.changed().await.unwrap();
            if let CoreState::Running { pid, .. } = status_rx.borrow().state
                && pid != first_pid
            {
                return pid;
            }
        }
    })
    .await
    .expect("supervisor respawns the crashed core");

    assert!(
        std::path::Path::new(&format!("/proc/{respawned_pid}/fd/{raw_fd}")).exists(),
        "respawned core must also inherit the open TUN descriptor"
    );
    assert!(
        has_cloexec(raw_fd),
        "FD_CLOEXEC must be restored again after supervisor respawn"
    );

    manager.shutdown().await.unwrap();
}
