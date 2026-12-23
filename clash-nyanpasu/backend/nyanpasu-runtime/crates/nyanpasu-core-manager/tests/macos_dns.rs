//! `MacosDnsController` against the real configd. It changes the system DNS for
//! about a second, so it needs root and a free 127.0.0.1:53:
//!
//! ```sh
//! CARGO_TARGET_AARCH64_APPLE_DARWIN_RUNNER="sudo -E" \
//!     cargo test -p nyanpasu-core-manager --test macos_dns -- --ignored
//! ```
#![cfg(target_os = "macos")]

use std::{net::UdpSocket, process::Command};

use nyanpasu_core_manager::{
    DnsController, DnsIntent, Epoch,
    dns::macos::{MacosDnsController, STORE_KEY},
};

/// `scutil --dns` up to the second resolver.
fn first_resolver() -> String {
    let output = Command::new("/usr/sbin/scutil")
        .arg("--dns")
        .output()
        .unwrap();
    let output = String::from_utf8(output.stdout).unwrap();
    output
        .split("resolver #2")
        .next()
        .unwrap_or_default()
        .to_owned()
}

/// One test, because both halves change the same system state.
#[tokio::test]
#[ignore = "changes the system DNS; needs root"]
async fn the_override_is_the_first_resolver_only_while_the_core_listens() {
    let controller = MacosDnsController::new(STORE_KEY.to_owned());
    let intent = DnsIntent {
        servers: vec!["127.0.0.1".to_owned()],
    };
    let epoch = Epoch::new(1).unwrap();
    // This process stands in for the core.
    let pid = Some(std::process::id());
    let original = first_resolver();
    assert!(!original.contains("127.0.0.1"), "{original}");

    let socket = UdpSocket::bind("127.0.0.1:53").unwrap();
    let record = controller.apply(&intent, epoch, pid).await.unwrap();
    let applied = first_resolver();
    // Applying again is how every later transaction converges.
    controller.apply(&intent, epoch, pid).await.unwrap();
    controller.restore(&record).await.unwrap();
    tokio::time::sleep(std::time::Duration::from_secs(1)).await;
    let restored = first_resolver();
    assert!(applied.contains("nameserver[0] : 127.0.0.1"), "{applied}");
    assert_eq!(restored, original);

    // A core that lost its listener withdraws the override it had.
    controller.apply(&intent, epoch, pid).await.unwrap();
    drop(socket);
    let refused = controller.apply(&intent, epoch, pid).await;
    tokio::time::sleep(std::time::Duration::from_secs(1)).await;
    let withdrawn = first_resolver();
    assert!(refused.is_err());
    assert_eq!(withdrawn, original);
}
