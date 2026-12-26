#![allow(unused_variables)]
use std::io::Result;

#[cfg(not(target_os = "android"))]
use tracing_attributes::instrument;

pub const NYANPASU_USER_GROUP: &str = "nyanpasu";

/// Creates the directory of the service socket and lets apps reach into it.
///
/// Apps may only use sockets labelled as app data. The socket inherits the label from the
/// directory, and its owner and mode then admit a single app.
#[cfg(target_os = "android")]
pub(crate) fn prepare_socket_dir() -> Result<()> {
    use std::os::unix::fs::{DirBuilderExt, PermissionsExt};

    let dir = super::ANDROID_SOCKET_DIR;
    std::fs::DirBuilder::new()
        .recursive(true)
        .mode(0o711)
        .create(dir)?;
    // The umask applied to the mode above.
    std::fs::set_permissions(dir, std::fs::Permissions::from_mode(0o711))?;
    let path = std::ffi::CString::new(dir)?;
    let label = c"u:object_r:app_data_file:s0".to_bytes_with_nul();
    // SAFETY: both strings are NUL-terminated and `label` is valid for its whole length.
    let result = unsafe {
        libc::lsetxattr(
            path.as_ptr(),
            c"security.selinux".as_ptr(),
            label.as_ptr().cast(),
            label.len(),
            0,
        )
    };
    if result != 0 {
        return Err(std::io::Error::last_os_error());
    }
    Ok(())
}

/// Hands the socket to the app: Android has no group that the app could join.
#[cfg(target_os = "android")]
pub(crate) fn grant_socket_to_app(placeholder: &str, owner_uid: Option<u32>) -> Result<()> {
    use std::os::unix::fs::PermissionsExt;

    let uid = owner_uid.ok_or_else(|| std::io::Error::other("the service has no owning app"))?;
    let path = super::get_name_string(placeholder);
    std::fs::set_permissions(&path, std::fs::Permissions::from_mode(0o600))?;
    std::os::unix::fs::chown(&path, Some(uid), Some(uid))
}

#[cfg(not(target_os = "android"))]
#[instrument]
pub(crate) fn change_socket_owner(placeholder: &str, owner_uid: Option<u32>) -> Result<()> {
    #[cfg(not(windows))]
    {
        use std::{io::Error as IoError, process::Command};
        let output = Command::new("chown")
            .arg(socket_owner(owner_uid))
            .arg(format!("/var/run/{placeholder}.sock"))
            .output()?;
        tracing::debug!("output: {:?}", output);
        if !output.status.success() {
            return Err(IoError::other("failed to change socket owner"));
        }
    }
    Ok(())
}

#[cfg(not(target_os = "android"))]
#[instrument]
pub(crate) fn change_socket_mode(placeholder: &str, owner_uid: Option<u32>) -> Result<()> {
    #[cfg(not(windows))]
    {
        use std::{io::Error as IoError, process::Command};
        let output = Command::new("chmod")
            .arg(socket_mode(owner_uid))
            .arg(format!("/var/run/{placeholder}.sock"))
            .output()?;
        tracing::debug!("output: {:?}", output);
        if !output.status.success() {
            return Err(IoError::other("failed to change socket mode"));
        }
    }
    Ok(())
}

#[cfg(not(any(windows, target_os = "android")))]
fn socket_owner(owner_uid: Option<u32>) -> String {
    owner_uid.map_or_else(
        || format!("root:{NYANPASU_USER_GROUP}"),
        |uid| format!("{uid}:{NYANPASU_USER_GROUP}"),
    )
}

#[cfg(not(any(windows, target_os = "android")))]
fn socket_mode(owner_uid: Option<u32>) -> &'static str {
    if owner_uid.is_some() { "660" } else { "664" }
}

#[cfg(all(test, not(any(windows, target_os = "android"))))]
mod tests {
    use super::{socket_mode, socket_owner};

    #[test]
    fn the_desktop_owner_can_access_the_socket_without_relogin() {
        assert_eq!(socket_owner(Some(1000)), "1000:nyanpasu");
        assert_eq!(socket_mode(Some(1000)), "660");
    }

    #[test]
    fn missing_owner_preserves_the_group_only_policy() {
        assert_eq!(socket_owner(None), "root:nyanpasu");
        assert_eq!(socket_mode(None), "664");
    }
}
