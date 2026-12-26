pub mod os;

/// Holds the service socket on Android, which has no `/var/run`. The daemon creates it anew on
/// every boot, and only root can, so no other process can take the socket's name.
pub(crate) const ANDROID_SOCKET_DIR: &str = "/dev/nyanpasu-service";

#[inline]
pub(crate) fn get_name_string(placeholder: &str) -> String {
    if cfg!(windows) {
        format!("\\\\.\\pipe\\{placeholder}")
    } else if cfg!(target_os = "android") {
        format!("{ANDROID_SOCKET_DIR}/{placeholder}.sock")
    } else {
        format!("/var/run/{placeholder}.sock")
    }
}

#[cfg(unix)]
pub(crate) async fn remove_socket_if_exists(placeholder: &str) -> Result<(), std::io::Error> {
    let path = std::path::PathBuf::from(get_name_string(placeholder));
    if tokio::fs::metadata(&path).await.is_ok() {
        tokio::fs::remove_file(&path).await?;
    }
    Ok(())
}

/// Get the current millisecond timestamp
pub fn get_current_ts() -> i64 {
    std::time::SystemTime::now()
        .duration_since(std::time::UNIX_EPOCH)
        .unwrap()
        .as_millis() as i64
}
