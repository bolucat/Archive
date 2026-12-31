use anyhow::{Result, ensure};
use nyanpasu_core_metadata::{CoreErrorKind, Sha256Hex};
use sha2::{Digest, Sha256};
use std::{
    fs::{File, OpenOptions},
    path::{Component, Path, PathBuf},
};

#[cfg(unix)]
fn valid_type(meta: &std::fs::Metadata, dir: bool) -> bool {
    use std::os::unix::fs::MetadataExt;
    if dir {
        meta.is_dir()
    } else {
        meta.is_file() && meta.nlink() == 1
    }
}

#[cfg(target_os = "macos")]
fn is_admin(uid: u32) -> bool {
    unsafe extern "C" {
        fn mbr_uid_to_uuid(uid: u32, user: *mut u8) -> i32;
        fn mbr_gid_to_uuid(gid: u32, group: *mut u8) -> i32;
        fn mbr_check_membership(user: *const u8, group: *const u8, member: *mut i32) -> i32;
    }
    let (mut user, mut group, mut member) = ([0; 16], [0; 16], 0);
    // SAFETY: both UUID buffers and the result outlive the membership calls.
    unsafe {
        mbr_uid_to_uuid(uid, user.as_mut_ptr()) == 0
            && mbr_gid_to_uuid(80, group.as_mut_ptr()) == 0
            && mbr_check_membership(user.as_ptr(), group.as_ptr(), &mut member) == 0
            && member == 1
    }
}

#[cfg(unix)]
fn open(path: &Path, dir: bool, _ancestor: bool, _install: bool) -> Result<File> {
    use std::os::unix::fs::{MetadataExt, OpenOptionsExt};
    let flags = libc::O_NOFOLLOW | libc::O_NONBLOCK | if dir { libc::O_DIRECTORY } else { 0 };
    let file = OpenOptions::new()
        .read(true)
        .custom_flags(flags)
        .open(path)?;
    let meta = file.metadata()?;
    ensure!(valid_type(&meta, dir), "invalid file type or link count");
    let trusted = meta.uid() == 0 && meta.mode() & 0o022 == 0;
    #[cfg(target_os = "macos")]
    let trusted = trusted
        || (_install
            && path.starts_with("/Applications")
            && meta.mode() & 0o002 == 0
            && (meta.mode() & 0o020 == 0 || meta.gid() == 80)
            && (meta.uid() == 0 || is_admin(meta.uid())));
    ensure!(trusted, "untrusted owner or writable");
    #[cfg(target_os = "macos")]
    reject_acl(&file)?;
    Ok(file)
}

#[cfg(target_os = "macos")]
fn reject_acl(file: &File) -> Result<()> {
    use std::{ffi::c_void, os::fd::AsRawFd};
    unsafe extern "C" {
        fn acl_get_fd_np(fd: i32, kind: i32) -> *mut c_void;
        fn acl_get_entry(acl: *mut c_void, index: i32, entry: *mut *mut c_void) -> i32;
        fn acl_get_tag_type(entry: *mut c_void, tag: *mut i32) -> i32;
        fn acl_free(ptr: *mut c_void) -> i32;
    }
    // System directories can carry deny-only ACLs. Reject any extended grant.
    let acl = unsafe { acl_get_fd_np(file.as_raw_fd(), 0x100) };
    if acl.is_null() {
        let error = std::io::Error::last_os_error();
        ensure!(
            error.raw_os_error() == Some(libc::ENOENT),
            "cannot inspect ACL"
        );
    } else {
        // SAFETY: Darwin indexes a live ACL from zero, returning EINVAL at the end.
        let mut entry = std::ptr::null_mut();
        let mut tag = 0;
        let deny_only = unsafe {
            let result = (0..).find_map(|index| {
                if acl_get_entry(acl, index, &mut entry) != 0 {
                    return Some(
                        std::io::Error::last_os_error().raw_os_error() == Some(libc::EINVAL),
                    );
                }
                // ACL_EXTENDED_DENY
                (acl_get_tag_type(entry, &mut tag) != 0 || tag != 2).then_some(false)
            });
            acl_free(acl);
            result == Some(true)
        };
        ensure!(deny_only, "untrusted extended ACL");
    }
    Ok(())
}

#[cfg(windows)]
fn open(path: &Path, dir: bool, ancestor: bool, _install: bool) -> Result<File> {
    use std::os::windows::fs::OpenOptionsExt;
    use windows::Win32::Storage::FileSystem::*;
    let mut options = OpenOptions::new();
    options
        .read(true)
        .custom_flags((FILE_FLAG_BACKUP_SEMANTICS | FILE_FLAG_OPEN_REPARSE_POINT).0);
    if dir {
        options.share_mode((FILE_SHARE_READ | FILE_SHARE_WRITE).0);
    } else {
        options.share_mode(FILE_SHARE_READ.0);
    }
    let file = options.open(path)?;
    ensure!(
        if dir {
            file.metadata()?.is_dir()
        } else {
            file.metadata()?.is_file()
        },
        "invalid file type"
    );
    nyanpasu_windows_security::store::verify(&file, dir, ancestor)?;
    Ok(file)
}

pub(super) struct Directory {
    pub path: PathBuf,
    handles: Vec<File>,
    install: bool,
}

impl Directory {
    pub fn open(path: &Path) -> Result<Self> {
        Self::walk(path, false, false)
    }

    pub fn ancestor(path: &Path) -> Result<Self> {
        Self::walk(path, true, false)
    }

    pub fn install(path: &Path) -> Result<Self> {
        Self::walk(path, false, true)
    }

    fn walk(path: &Path, ancestor: bool, install: bool) -> Result<Self> {
        ensure!(path.is_absolute(), "absolute directory required");
        let mut current = PathBuf::new();
        let mut handles = vec![];
        for component in path.components() {
            current.push(component);
            match component {
                #[cfg(windows)]
                Component::Prefix(p) if matches!(p.kind(), std::path::Prefix::Disk(_)) => continue,
                Component::RootDir | Component::Normal(_) => {}
                _ => anyhow::bail!("unsupported path"),
            }
            handles.push(open(&current, true, ancestor || current != path, install)?);
        }
        ensure!(!handles.is_empty(), "empty path");
        Ok(Self {
            path: current,
            handles,
            install,
        })
    }

    pub fn child(mut self, name: &str, create: bool) -> Result<Self> {
        self.path.push(name);
        if create && !self.path.try_exists()? {
            #[cfg(windows)]
            nyanpasu_windows_security::store::create_private(&self.path)?;
            #[cfg(unix)]
            {
                use std::os::unix::fs::DirBuilderExt;
                std::fs::DirBuilder::new().mode(0o700).create(&self.path)?;
            }
        }
        self.handles
            .push(open(&self.path, true, false, self.install)?);
        Ok(self)
    }

    pub fn sync(&self) -> Result<()> {
        #[cfg(unix)]
        self.handles
            .last()
            .expect("walk retains at least one handle")
            .sync_all()?;
        Ok(())
    }

    pub fn file(&self, name: &str) -> Result<File> {
        open(&self.path.join(name), false, false, self.install)
    }
}

pub(super) fn digest(mut file: &File) -> Result<Sha256Hex> {
    use std::io::{Read, Seek};
    file.rewind()?;
    let mut sha = Sha256::new();
    let mut buf = [0; 65536];
    let mut reader = file.take(super::archive::MAX_BINARY + 1);
    loop {
        let n = reader.read(&mut buf)?;
        if n == 0 {
            break;
        }
        sha.update(&buf[..n]);
    }
    ensure!(
        reader.limit() > 0 && file.metadata()?.len() > 0,
        CoreErrorKind::BinaryHashMismatch
    );
    Ok(Sha256Hex(sha.finalize().into()))
}

pub(super) fn verified(file: Result<File>, hash: Sha256Hex) -> Result<File> {
    let file = file.map_err(missing)?;
    ensure!(digest(&file)? == hash, CoreErrorKind::BinaryHashMismatch);
    Ok(file)
}

pub(super) fn missing(error: anyhow::Error) -> anyhow::Error {
    if error
        .downcast_ref::<std::io::Error>()
        .is_some_and(|e| e.kind() == std::io::ErrorKind::NotFound)
    {
        error.context(CoreErrorKind::CoreNotIngested)
    } else {
        error
    }
}

/// Retain the validated path chain and deny write/delete sharing until spawn.
/// On Unix, root owns every component and no other principal may replace it.
#[derive(Debug)]
pub struct LockedBinary {
    pub path: PathBuf,
    _chain: Vec<File>,
}

impl LockedBinary {
    pub(super) fn open(mut parent: Directory, name: &str, hash: Sha256Hex) -> Result<Self> {
        let file = verified(parent.file(name), hash)?;
        parent.handles.push(file);
        Ok(Self {
            path: parent.path.join(name),
            _chain: parent.handles,
        })
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    #[cfg(windows)]
    #[test]
    fn program_data_is_a_valid_system_ancestor() {
        // The service directory resolver uses FOLDERID_ProgramData.
        let data = crate::utils::dirs::service_data_dir();
        Directory::ancestor(data.parent().unwrap().parent().unwrap()).unwrap();
    }

    #[cfg(target_os = "macos")]
    #[test]
    fn applications_is_a_valid_install_ancestor() {
        Directory::install(Path::new("/Applications")).unwrap();
    }

    #[test]
    fn traversal_and_unprotected_parents_are_rejected() {
        assert!(Directory::open(Path::new("../cores")).is_err());
        let tmp = tempfile::tempdir().unwrap();
        assert!(Directory::open(tmp.path()).is_err());
    }

    #[cfg(windows)]
    #[test]
    fn trusted_installer_ancestors_are_accepted() {
        let windows = PathBuf::from(std::env::var_os("SystemRoot").unwrap());
        Directory::open(&windows.join("System32")).unwrap();
    }

    #[test]
    fn hard_links_are_rejected() {
        let tmp = tempfile::tempdir().unwrap();
        let path = tmp.path().join("core");
        std::fs::write(&path, b"core").unwrap();
        #[cfg(unix)]
        assert!(valid_type(&path.metadata().unwrap(), false));
        std::fs::hard_link(&path, tmp.path().join("other")).unwrap();
        #[cfg(unix)]
        assert!(!valid_type(&path.metadata().unwrap(), false));
        assert!(open(&path, false, false, false).is_err());
    }

    #[cfg(unix)]
    #[test]
    fn symlink_ancestors_are_rejected() {
        let tmp = tempfile::tempdir().unwrap();
        let path = tmp.path().join("redirect");
        std::os::unix::fs::symlink(tmp.path(), &path).unwrap();
        assert!(open(&path, true, true, false).is_err());
    }

    #[test]
    fn policy_rejected_record_does_not_block_publication() {
        use super::super::{Anchor, ClashCoreType, CoreType, Record, Store, replace};
        let tmp = tempfile::tempdir().unwrap();
        // Exercise the atomic publication step without requiring a privileged installation.
        let dir = Directory {
            path: tmp.path().to_owned(),
            #[cfg(unix)]
            handles: vec![File::open(tmp.path()).unwrap()],
            #[cfg(windows)]
            handles: vec![],
            install: false,
        };
        let core = CoreType::Clash(ClashCoreType::Mihomo);
        let mut record = Record {
            core_type: core.clone(),
            binary_sha256: Sha256Hex([1; 32]),
            version: "2.0.0".into(),
            anchor: Anchor::SignedManifest,
        };
        replace(&dir, "current.json", &record).unwrap();
        assert_eq!(
            Store::validate(&core, &record).unwrap_err().downcast_ref(),
            Some(&CoreErrorKind::TooNew)
        );
        record.version = "1.19.33".into();
        record.binary_sha256 = Sha256Hex([2; 32]);
        Store::validate(&core, &record).unwrap();
        Store::publish(&dir, &record).unwrap();
        let current: Record =
            serde_json::from_reader(File::open(dir.path.join("current.json")).unwrap()).unwrap();
        assert_eq!(current.binary_sha256, record.binary_sha256);
        Store::validate(&core, &current).unwrap();
    }

    #[test]
    fn replaced_bytes_change_the_digest() {
        let mut file = tempfile::tempfile().unwrap();
        use std::io::Write;
        file.write_all(b"core").unwrap();
        let before = digest(&file).unwrap();
        file.write_all(b"!").unwrap();
        assert_ne!(before, digest(&file).unwrap());
    }
}
