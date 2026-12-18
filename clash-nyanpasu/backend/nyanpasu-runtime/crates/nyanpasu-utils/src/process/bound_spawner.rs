//! Dedicated long-lived OS thread for spawning `PR_SET_PDEATHSIG`-bound children on Linux.
//!
//! On Linux, `prctl(PR_SET_PDEATHSIG, ...)` fires when the OS **thread** that called `fork()`
//! exits, not only when the parent process exits. Spawning directly from a Tokio worker or
//! transient helper thread risks killing the child early if that thread retires. `BoundSpawner`
//! owns one persistent OS thread (explicitly held by the host — no global state) that performs
//! every bound spawn and stays alive until the spawner is dropped or the host process dies.

use std::sync::Arc;

use super::error::ProcessError;

#[cfg(target_os = "linux")]
type SpawnJob = Box<dyn FnOnce() + Send + 'static>;

/// Explicitly owned spawner thread for host-bound child processes.
pub struct BoundSpawner {
    #[cfg(target_os = "linux")]
    tx: Option<std::sync::mpsc::Sender<SpawnJob>>,
}

impl std::fmt::Debug for BoundSpawner {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("BoundSpawner").finish_non_exhaustive()
    }
}

impl BoundSpawner {
    /// Starts the dedicated spawner thread on Linux; no-op on other platforms.
    pub fn new() -> Result<Self, ProcessError> {
        #[cfg(target_os = "linux")]
        {
            let (tx, rx) = std::sync::mpsc::channel::<SpawnJob>();
            std::thread::Builder::new()
                .name("nyanpasu-bound-spawner".into())
                .spawn(move || {
                    while let Ok(job) = rx.recv() {
                        job();
                    }
                })
                .map_err(ProcessError::Io)?;
            Ok(Self { tx: Some(tx) })
        }
        #[cfg(not(target_os = "linux"))]
        {
            Ok(Self {})
        }
    }

    #[cfg(target_os = "linux")]
    pub(crate) async fn spawn_in_group(
        &self,
        group: Arc<processkit::ProcessGroup>,
        pk: processkit::Command,
    ) -> Result<Result<processkit::RunningProcess, processkit::Error>, ProcessError> {
        let tx = self
            .tx
            .as_ref()
            .ok_or_else(|| ProcessError::Engine("bound spawner stopped".into()))?;
        let rt = tokio::runtime::Handle::current();
        let (reply_tx, reply_rx) = tokio::sync::oneshot::channel();
        tx.send(Box::new(move || {
            let result = rt.block_on(group.start(&pk));
            let _ = reply_tx.send(result);
        }))
        .map_err(|_| ProcessError::Engine("bound spawner thread exited".into()))?;
        reply_rx
            .await
            .map_err(|_| ProcessError::Engine("bound spawner thread dropped spawn reply".into()))
    }

    #[cfg(not(target_os = "linux"))]
    pub(crate) async fn spawn_in_group(
        &self,
        group: Arc<processkit::ProcessGroup>,
        pk: processkit::Command,
    ) -> Result<Result<processkit::RunningProcess, processkit::Error>, ProcessError> {
        Ok(group.start(&pk).await)
    }
}

#[cfg(target_os = "linux")]
impl Drop for BoundSpawner {
    fn drop(&mut self) {
        // Closing the channel lets the dedicated OS thread exit without blocking
        // an async worker that might be dropping the last `Arc<BoundSpawner>`.
        self.tx.take();
    }
}
