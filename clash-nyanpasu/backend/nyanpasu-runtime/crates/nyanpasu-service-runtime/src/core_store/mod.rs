//! The service is the sole writer. Only confirmed records survive a restart.
mod archive;
mod catalog;
mod guard;
pub(crate) mod policy;

use anyhow::{Context, Result, ensure};
use nyanpasu_core_metadata::{ClashCoreKind, CoreIdentity, Sha256Hex};
use nyanpasu_utils::core::{ClashCoreType, CoreType};
use parking_lot::Mutex;
use serde::Serialize;
use std::{
    collections::HashMap,
    fs::{self, File},
    io::Write,
    path::{Path, PathBuf},
    sync::Arc,
    time::{Duration, Instant},
};
use strum::EnumProperty;
use tempfile::{NamedTempFile, TempDir};
use uuid::Uuid;

use guard::{Directory, LockedBinary};
use nyanpasu_core_metadata::CoreErrorKind;

#[cfg(windows)]
pub(crate) fn ensure_service_dirs() -> Result<()> {
    let data = crate::utils::dirs::service_data_dir();
    let config = crate::utils::dirs::service_config_dir();
    let program_data = data
        .parent()
        .and_then(Path::parent)
        .context("missing ProgramData")?;
    for (name, expected) in [("data", data.as_path()), ("config", config.as_path())] {
        let dir = Directory::ancestor(program_data)?
            .child(crate::consts::APP_NAME, true)?
            .child(name, true)?;
        ensure!(dir.path == expected, "unexpected service path");
    }
    Ok(())
}

pub(crate) fn join_error(error: tokio::task::JoinError) -> anyhow::Error {
    match error.try_into_panic() {
        Ok(panic) => std::panic::resume_unwind(panic),
        Err(cancelled) => cancelled.into(),
    }
}

#[derive(Debug, Clone, Copy)]
struct Slot {
    kind: ClashCoreKind,
    alpha: bool,
}

impl Slot {
    fn new(core: &CoreType) -> Result<Self> {
        use ClashCoreType::*;
        let CoreType::Clash(slot) = core else {
            anyhow::bail!(CoreErrorKind::UnsupportedSlot)
        };
        let kind = match slot {
            Mihomo | MihomoAlpha => ClashCoreKind::Mihomo,
            Meow | MeowAlpha => ClashCoreKind::Meow,
            ClashRust | ClashRustAlpha => ClashCoreKind::ClashRust,
        };
        Ok(Self {
            kind,
            alpha: matches!(slot, MihomoAlpha | MeowAlpha | ClashRustAlpha),
        })
    }
}

use nyanpasu_ipc::api::core::ingest::{IngestSource as Anchor, Record, Ticket};

struct Candidate {
    staged: TempDir,
    record: Record,
    transaction: Uuid,
    created: Instant,
    checked: bool,
}

#[derive(Clone)]
pub struct Store {
    pub(crate) uploads: Arc<tokio::sync::Semaphore>,
    data: PathBuf,
    install: PathBuf,
    pending: Arc<Mutex<HashMap<CoreType, Candidate>>>,
}

fn read<T: serde::de::DeserializeOwned>(dir: &Directory, name: &str) -> Result<T> {
    let file = dir.file(name)?;
    ensure!(file.metadata()?.len() <= 16384, "record too large");
    Ok(serde_json::from_reader(file)?)
}

fn replace(dir: &Directory, name: &str, value: &impl Serialize) -> Result<()> {
    let mut tmp = NamedTempFile::new_in(&dir.path)?;
    serde_json::to_writer(&mut tmp, value)?;
    tmp.flush()?;
    tmp.as_file().sync_all()?;
    tmp.persist(dir.path.join(name))?;
    dir.sync()
}

// Only replace a missing or corrupt plain file in an already verified directory.
// An ACL, reparse point or hard-link failure must never authorize replacement.
fn repair_binary<T>(staged: &Path, dest: &Path, verify: impl Fn() -> Result<T>) -> Result<T> {
    match verify() {
        Err(error)
            if matches!(
                error.downcast_ref::<CoreErrorKind>(),
                Some(CoreErrorKind::CoreNotIngested | CoreErrorKind::BinaryHashMismatch)
            ) =>
        {
            fs::rename(staged, dest)?;
            verify()
        }
        result => result,
    }
}

impl Store {
    pub fn new(data: PathBuf, install: PathBuf) -> Self {
        Self {
            data,
            install,
            uploads: Arc::new(tokio::sync::Semaphore::new(2)),
            pending: Default::default(),
        }
    }

    fn data_directory(&self) -> Result<Directory> {
        #[cfg(windows)]
        {
            let parent = self.data.parent().context("missing service directory")?;
            let dir = Directory::open(parent)?.child("data", false)?;
            ensure!(dir.path == self.data, "unexpected service data path");
            Ok(dir)
        }
        #[cfg(unix)]
        Directory::ancestor(&self.data)
    }

    fn directory(&self, core: &CoreType, create: bool) -> Result<Directory> {
        Slot::new(core)?;
        self.data_directory()?
            .child("cores", create)?
            .child(core.as_ref(), create)
    }

    /// Run once before accepting requests. Only remove our own abandoned
    /// staging directories and non-current content-addressed copies.
    pub(crate) fn recover(&self) -> Result<()> {
        let root = self.data_directory()?.child("cores", true)?;
        for core in CoreType::get_supported_cores() {
            if !root.path.join(core.as_ref()).try_exists()? {
                continue;
            }
            let dir = self.directory(core, false)?;
            let current = if dir.path.join("current.json").try_exists()? {
                let Ok(record) = read::<Record>(&dir, "current.json") else {
                    continue;
                };
                if record.core_type != *core {
                    continue;
                }
                Some(record.binary_sha256)
            } else {
                None
            };
            for item in fs::read_dir(&dir.path)? {
                let item = item?;
                let Ok(name) = item.file_name().into_string() else {
                    continue;
                };
                if (name.starts_with(".candidate-")
                    || name.parse::<Sha256Hex>().is_ok_and(|h| Some(h) != current))
                    && item.file_type()?.is_dir()
                    && Directory::open(&item.path()).is_ok()
                {
                    let _ = fs::remove_dir_all(item.path());
                }
            }
        }
        Ok(())
    }

    pub(crate) fn clear(data: &Path) -> Result<()> {
        if !data.try_exists()? {
            return Ok(());
        }
        let parent = Self::new(data.to_owned(), PathBuf::new()).data_directory()?;
        let path = data.join("cores");
        if path.try_exists()? {
            let store = parent.child("cores", false)?;
            drop(store);
            fs::remove_dir_all(path)?;
        }
        Ok(())
    }

    pub fn current(&self, core: &CoreType) -> Result<Option<Record>> {
        let Some(record) = self.current_record(core)? else {
            return Ok(None);
        };
        Self::validate(core, &record)?;
        let parent = self
            .directory(core, false)?
            .child(&record.binary_sha256.to_string(), false)
            .map_err(guard::missing)?;
        LockedBinary::open(parent, core.get_executable_name(), record.binary_sha256)?;
        Ok(Some(record))
    }

    fn current_record(&self, core: &CoreType) -> Result<Option<Record>> {
        let dir = self.directory(core, true)?;
        if !dir.path.join("current.json").try_exists()? {
            return Ok(None);
        }
        read(&dir, "current.json").map(Some)
    }

    fn validate(core: &CoreType, record: &Record) -> Result<CoreIdentity> {
        let slot = Slot::new(core)?;
        ensure!(&record.core_type == core, "slot mismatch");
        let identity = CoreIdentity::from_tag(slot.kind, slot.alpha, &record.version)
            .context("invalid record")?;
        ensure!(identity.version() == record.version, "noncanonical record");
        policy::check(core, &identity)?;
        Ok(identity)
    }

    /// Staging and all file handles are dropped on error, cancellation or timeout.
    pub async fn ingest(
        &self,
        core: CoreType,
        source: Anchor,
        manifest: Vec<u8>,
        signature: Vec<u8>,
        mut payload: File,
    ) -> Result<Ticket> {
        let slot = Slot::new(&core)?;
        let store = self.clone();
        let requested = core.clone();
        let (staged, hash, expected, locked) = tokio::task::spawn_blocking(move || -> Result<_> {
            let core = requested;
            let dir = store.directory(&core, true)?;
            let staged = tempfile::Builder::new()
                .prefix(".candidate-")
                .tempdir_in(&dir.path)?;
            let name = core.get_executable_name();
            let mut out = File::create_new(staged.path().join(name))?;
            let mut expected = None;
            let hash = match source {
                Anchor::SignedManifest => {
                    let plan = catalog::match_payload(slot, &manifest, &signature, &mut payload)?;
                    let hash = archive::extract(&plan, &mut payload, &mut out)?;
                    expected = Some(plan.identity);
                    hash
                }
                Anchor::InstallDirectory => {
                    let install = Directory::install(&store.install)?;
                    archive::copy(install.file(name)?, &mut out)?
                }
            };
            #[cfg(unix)]
            {
                use std::os::unix::fs::PermissionsExt;
                out.set_permissions(fs::Permissions::from_mode(0o700))?;
            }
            out.sync_all()?;
            drop(out);
            let parent = Directory::open(staged.path())?;

            let locked = LockedBinary::open(parent, name, hash)?;
            Ok((staged, hash, expected, locked))
        })
        .await
        .map_err(join_error)??;
        if let Some(signed) = &expected {
            policy::check(&core, signed)?;
        }
        let identity = probe(slot, &locked).await?;
        policy::check(&core, &identity)?;
        drop(locked);
        ensure!(
            expected.is_none_or(|version| version == identity),
            "signed version mismatch"
        );
        let record = Record {
            core_type: core.clone(),
            binary_sha256: hash,
            version: identity.version().into(),
            anchor: source,
        };
        let transaction = Uuid::new_v4();
        let candidate = Candidate {
            staged,
            record: record.clone(),
            transaction,
            created: Instant::now(),
            checked: false,
        };
        self.register(candidate)?;
        let pending = Arc::downgrade(&self.pending);
        tokio::spawn(async move {
            tokio::time::sleep(LIFETIME).await;
            if let Some(map) = pending.upgrade() {
                map.lock().retain(|_, item| item.transaction != transaction);
            }
        });
        Ok(Ticket {
            transaction,
            record,
        })
    }

    fn register(&self, candidate: Candidate) -> Result<()> {
        let core = candidate.record.core_type.clone();
        let mut pending = self.pending.lock();
        ensure!(
            pending
                .get(&core)
                .is_none_or(|item| item.created.elapsed() >= LIFETIME),
            CoreErrorKind::Busy
        );
        pending.insert(core, candidate);
        Ok(())
    }

    pub fn resolve(
        &self,
        core: &CoreType,
        hash: Sha256Hex,
        transaction: Option<Uuid>,
    ) -> Result<(Record, LockedBinary)> {
        let pending = self.pending.lock();
        let (record, parent) = if let Some(id) = transaction {
            let candidate = pending.get(core).context("no candidate")?;
            candidate.matches(id, hash)?;
            (
                candidate.record.clone(),
                Directory::open(candidate.staged.path())?,
            )
        } else {
            let record = self
                .current_record(core)?
                .context(CoreErrorKind::CoreNotIngested)?;
            ensure!(
                record.binary_sha256 == hash,
                CoreErrorKind::BinaryHashMismatch
            );
            (
                record,
                self.directory(core, false)?
                    .child(&hash.to_string(), false)?,
            )
        };
        Self::validate(core, &record)?;
        Ok((
            record,
            LockedBinary::open(parent, core.get_executable_name(), hash)?,
        ))
    }

    pub fn checked(&self, core: &CoreType, hash: Sha256Hex, id: Uuid) -> Result<()> {
        let mut pending = self.pending.lock();
        let candidate = pending.get_mut(core).context("no candidate")?;
        candidate.matches(id, hash)?;
        candidate.checked = true;
        Ok(())
    }

    pub fn finish(&self, core: &CoreType, hash: Sha256Hex, id: Uuid, commit: bool) -> Result<()> {
        let mut pending = self.pending.lock();
        let candidate = pending.get(core).context("no candidate")?;
        candidate.matches(id, hash)?;
        if !commit {
            pending.remove(core);
            return Ok(());
        }
        ensure!(candidate.checked, "candidate not checked");
        Self::validate(core, &candidate.record)?;
        let dir = self.directory(core, false)?;
        let name = core.get_executable_name();
        let dest = self
            .directory(core, false)?
            .child(&hash.to_string(), true)?;
        let _locked = repair_binary(
            &candidate.staged.path().join(name),
            &dest.path.join(name),
            || guard::verified(dest.file(name), hash),
        )?;
        dest.sync()?;
        Self::publish(&dir, &candidate.record)?;
        pending.remove(core);
        Ok(())
    }

    fn publish(dir: &Directory, record: &Record) -> Result<()> {
        // Old metadata is only a cleanup hint. Never require the old version
        // to pass today's policy before publishing its verified replacement.
        let old = read::<Record>(dir, "current.json").ok();
        replace(dir, "current.json", record)?;
        if let Some(old) = old.filter(|item| {
            item.core_type == record.core_type && item.binary_sha256 != record.binary_sha256
        }) {
            // Running images may still be in use on Windows.
            let _ = fs::remove_dir_all(dir.path.join(old.binary_sha256.to_string()));
        }
        Ok(())
    }
}

const LIFETIME: Duration = Duration::from_secs(600);
impl Candidate {
    fn matches(&self, id: Uuid, hash: Sha256Hex) -> Result<()> {
        ensure!(
            id == self.transaction
                && self.record.binary_sha256 == hash
                && self.created.elapsed() < LIFETIME,
            "stale candidate"
        );
        Ok(())
    }
}

async fn probe(slot: Slot, locked: &LockedBinary) -> Result<CoreIdentity> {
    use std::process::Stdio;
    use tokio::io::AsyncReadExt;
    let mut child = tokio::process::Command::new(&locked.path)
        .arg(slot.kind.get_str("VersionFlag").context("missing flag")?)
        .current_dir(locked.path.parent().context("missing probe directory")?)
        .kill_on_drop(true)
        .stdin(Stdio::null())
        .stderr(Stdio::null())
        .stdout(Stdio::piped())
        .spawn()?;
    let mut output = String::new();
    tokio::time::timeout(Duration::from_secs(10), async {
        child
            .stdout
            .take()
            .context("missing piped stdout")?
            .take(16385)
            .read_to_string(&mut output)
            .await?;
        ensure!(
            output.len() <= 16384 && child.wait().await?.success(),
            "version probe failed"
        );
        CoreIdentity::from_banner(slot.kind, slot.alpha, &output)
            .context("unexpected version banner")
    })
    .await?
}

#[cfg(test)]
mod tests {
    use super::*;
    fn slot() -> CoreType {
        CoreType::Clash(ClashCoreType::Mihomo)
    }
    fn candidate() -> Candidate {
        Candidate {
            staged: tempfile::tempdir().unwrap(),
            record: Record {
                core_type: slot(),
                binary_sha256: Sha256Hex([4; 32]),
                version: "1.19.33".into(),
                anchor: Anchor::SignedManifest,
            },
            transaction: Uuid::new_v4(),
            created: Instant::now(),
            checked: false,
        }
    }
    #[test]
    fn rejects_records_from_unknown_sources() {
        let mut record = serde_json::to_value(candidate().record).unwrap();
        record["anchor"] = "admin_approved".into();
        assert!(serde_json::from_value::<Record>(record).is_err());
    }
    #[test]
    fn checked_transaction_keeps_its_slot_until_abort_or_expiry() {
        let store = Store::new(PathBuf::new(), PathBuf::new());
        let first = candidate();
        let id = first.transaction;
        let hash = first.record.binary_sha256;
        store.register(first).unwrap();
        store.checked(&slot(), hash, id).unwrap();
        let other = store.clone();
        let mut second = candidate();
        second.record.binary_sha256 = Sha256Hex([5; 32]);
        let busy = other.register(second).unwrap_err();
        assert_eq!(busy.downcast_ref(), Some(&CoreErrorKind::Busy));
        assert!(CoreErrorKind::Busy.default_retryable());
        let mut independent = candidate();
        independent.record.core_type = CoreType::Clash(ClashCoreType::Meow);
        other.register(independent).unwrap();
        assert_eq!(store.pending.lock().len(), 2);
        store.finish(&slot(), hash, id, false).unwrap();
        let mut expired = candidate();
        expired.created -= LIFETIME;
        store.register(expired).unwrap();
        store.register(candidate()).unwrap();
        assert!(other.finish(&slot(), hash, id, false).is_err());
        assert_eq!(store.pending.lock().len(), 2);
    }

    #[test]
    fn missing_and_corrupt_copies_require_verified_replacement() {
        let dir = tempfile::tempdir().unwrap();
        let path = dir.path().join("core");
        let staged = dir.path().join("staged");
        for (old, kind) in [
            (None, CoreErrorKind::CoreNotIngested),
            (Some("corrupt"), CoreErrorKind::BinaryHashMismatch),
            (Some(""), CoreErrorKind::BinaryHashMismatch),
        ] {
            std::fs::write(&staged, "verified").unwrap();
            if let Some(bytes) = old {
                std::fs::write(&path, bytes).unwrap();
            }
            let hash = guard::digest(&File::open(&staged).unwrap()).unwrap();
            let verify = || guard::verified(File::open(&path).map_err(Into::into), hash);
            assert_eq!(verify().unwrap_err().downcast_ref(), Some(&kind));
            repair_binary(&staged, &path, verify).unwrap();
            assert_eq!(std::fs::read(&path).unwrap(), b"verified");
            // A retry after the binary was committed can reuse the verified copy.
            repair_binary(&staged, &path, verify).unwrap();
        }
        std::fs::write(&staged, "other").unwrap();
        assert!(
            repair_binary::<File>(&staged, &path, || anyhow::bail!("untrusted owner")).is_err()
        );
        assert!(staged.exists());
    }

    #[test]
    fn confirmation_requires_the_matching_checked_transaction() {
        let store = Store::new(PathBuf::new(), PathBuf::new());
        let item = candidate();
        let path = item.staged.path().to_owned();
        let hash = item.record.binary_sha256;
        let id = item.transaction;
        store.pending.lock().insert(slot(), item);
        assert!(store.checked(&slot(), hash, Uuid::new_v4()).is_err());
        assert!(store.checked(&slot(), Sha256Hex([0; 32]), id).is_err());
        assert_eq!(
            store
                .finish(&slot(), hash, id, true)
                .unwrap_err()
                .to_string(),
            "candidate not checked"
        );
        store.checked(&slot(), hash, id).unwrap();
        store.finish(&slot(), hash, id, false).unwrap();
        assert!(!path.exists());
        assert!(store.finish(&slot(), hash, id, true).is_err());
    }
}
