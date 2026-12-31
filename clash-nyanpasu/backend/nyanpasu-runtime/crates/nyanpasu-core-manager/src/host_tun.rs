//! A TUN device the host opens for a core that may not open one itself, such as an Android app's
//! `VpnService`. The core is a child of this process and inherits the descriptor.
//!
//! The manager validates a configuration before opening or replacing the device, re-enables
//! close-on-exec right after spawning the core that uses it, and closes the device once no live
//! core uses it. A device that cannot be opened never fails the transaction: the core runs with
//! TUN off.

use std::{net::Ipv4Addr, time::Duration};

use camino::Utf8Path;
use yaml_serde::{Mapping, Value};

use crate::{CoreKind, runtime::BoxFuture};

pub const INET4_PREFIX: u8 = 30;
/// The address mihomo gives a TUN device by default.
pub const INET6_ADDRESS: &str = "fdfe:dcba:9876::1";
pub const INET6_PREFIX: u8 = 126;

const DEFAULT_INET4: Ipv4Addr = Ipv4Addr::new(198, 18, 0, 1);
const DEFAULT_MTU: u32 = 9000;
pub(crate) const OPEN_TIMEOUT: Duration = Duration::from_secs(10);
/// Non-zero placeholder descriptor used only for `-t` dry-run validation before a device is opened.
pub(crate) const PREFLIGHT_DESCRIPTOR: i32 = 1;

/// The device a configuration needs. The core derives its own addresses from the same values.
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct HostTunRequest {
    /// The device's address, with the prefix [`INET4_PREFIX`].
    pub inet4: Ipv4Addr,
    /// Whether the device also has [`INET6_ADDRESS`].
    pub inet6: bool,
    pub mtu: u32,
}

/// An open host TUN device tracked by the manager, stamped with a monotone generation so replacing
/// a device is detected even when the OS reuses the descriptor number.
#[derive(Debug, Clone, PartialEq, Eq)]
pub(crate) struct OpenTun {
    pub request: HostTunRequest,
    pub descriptor: i32,
    pub generation: u64,
}

#[derive(Debug, thiserror::Error)]
#[error("{0}")]
pub struct HostTunError(pub String);

/// Opens and closes the host's TUN device. Calls are serialized by the manager.
pub trait HostTun: Send + Sync {
    /// The executable that runs while the device is open, when the usual one cannot use an
    /// inherited device.
    fn core_binary(&self) -> Option<&Utf8Path>;

    /// Returns the descriptor of the open device. An equal request may return the device that is
    /// already open; a different one opens a new device.
    fn open<'a>(&'a self, request: &'a HostTunRequest) -> BoxFuture<'a, Result<i32, HostTunError>>;

    /// Whether child processes started right now inherit the open device, under the same number.
    /// Enabled immediately before spawning a core that uses the device and cleared once the spawn
    /// completes, so other child processes cannot keep the device open after [`close`](Self::close).
    fn set_inheritable(&self, inheritable: bool);

    /// Closes the device, if one is open.
    fn close(&self) -> BoxFuture<'_, ()>;
}

impl HostTunRequest {
    /// The device `document` needs, or `None` with TUN off or a core that cannot inherit one.
    pub(crate) fn from_document(kind: CoreKind, document: &Mapping) -> Option<Self> {
        if kind != CoreKind::Mihomo || !tun_enabled(document) {
            return None;
        }
        let inet4 = document
            .get("dns")
            .and_then(|dns| dns.get("fake-ip-range"))
            .and_then(Value::as_str)
            .and_then(|range| range.split('/').next()?.parse().ok())
            .unwrap_or(DEFAULT_INET4);
        let mtu = document
            .get("tun")
            .and_then(|tun| tun.get("mtu"))
            .and_then(Value::as_u64)
            .and_then(|mtu| u32::try_from(mtu).ok())
            .filter(|mtu| *mtu > 0)
            .unwrap_or(DEFAULT_MTU);
        Some(Self {
            inet4,
            inet6: document
                .get("ipv6")
                .and_then(Value::as_bool)
                .unwrap_or(true),
            mtu,
        })
    }
}

pub(crate) fn tun_enabled(document: &Mapping) -> bool {
    document
        .get("tun")
        .and_then(|tun| tun.get("enable"))
        .and_then(Value::as_bool)
        .unwrap_or(false)
}

/// Points `document` at the open device, or turns TUN off without one.
pub(crate) fn rewrite(document: &mut Mapping, open: Option<(&HostTunRequest, i32)>) {
    let Some(tun) = document.get_mut("tun").and_then(Value::as_mapping_mut) else {
        return;
    };
    let Some((request, descriptor)) = open else {
        tun.remove("file-descriptor");
        tun.insert("enable".into(), false.into());
        return;
    };
    let mut set = |key: &str, value: Value| {
        tun.insert(key.into(), value);
    };
    set("file-descriptor", descriptor.into());
    set("mtu", request.mtu.into());
    let inet6 = request
        .inet6
        .then(|| format!("{INET6_ADDRESS}/{INET6_PREFIX}").into());
    set(
        "inet6-address",
        Value::Sequence(inet6.into_iter().collect()),
    );
    // The system stack answers through the kernel's routes, which lead a process outside the
    // device to the physical network.
    set("stack", "gvisor".into());
    // The host owns the routes, and an unprivileged core may not watch them.
    for key in [
        "auto-route",
        "auto-redirect",
        "auto-detect-interface",
        "strict-route",
    ] {
        set(key, false.into());
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    fn document(text: &str) -> Mapping {
        yaml_serde::from_str(text).unwrap()
    }

    #[test]
    fn the_request_follows_the_values_the_core_derives_its_addresses_from() {
        let request = |text| HostTunRequest::from_document(CoreKind::Mihomo, &document(text));

        assert_eq!(
            request("tun: {enable: true}"),
            Some(HostTunRequest {
                inet4: DEFAULT_INET4,
                inet6: true,
                mtu: DEFAULT_MTU,
            })
        );
        assert_eq!(
            request(
                "ipv6: false\ntun: {enable: true, mtu: 1400}\ndns: {fake-ip-range: 28.0.0.1/8}"
            ),
            Some(HostTunRequest {
                inet4: Ipv4Addr::new(28, 0, 0, 1),
                inet6: false,
                mtu: 1400,
            })
        );
        assert_eq!(request("tun: {enable: false}"), None);
        assert_eq!(request("mode: rule"), None);
    }

    #[test]
    fn only_mihomo_can_inherit_a_device() {
        let document = document("tun: {enable: true}");
        assert_eq!(
            HostTunRequest::from_document(CoreKind::ClashRust, &document),
            None
        );
    }

    #[test]
    fn an_open_device_replaces_what_only_a_privileged_core_can_do() {
        let mut document = document(
            "tun: {enable: true, stack: system, auto-route: true, auto-detect-interface: true, dns-hijack: ['any:53']}",
        );
        let request = HostTunRequest::from_document(CoreKind::Mihomo, &document).unwrap();
        rewrite(&mut document, Some((&request, 42)));

        let tun = &document["tun"];
        assert_eq!(tun["enable"], true);
        assert_eq!(tun["file-descriptor"], 42);
        assert_eq!(tun["stack"], "gvisor");
        assert_eq!(tun["auto-route"], false);
        assert_eq!(tun["auto-detect-interface"], false);
        assert_eq!(tun["inet6-address"][0], "fdfe:dcba:9876::1/126");
        assert_eq!(tun["dns-hijack"][0], "any:53");
    }

    #[test]
    fn without_a_device_tun_is_off() {
        let mut document = document("tun: {enable: true, stack: system, file-descriptor: 42}");
        rewrite(&mut document, None);
        assert!(!tun_enabled(&document));
        assert!(document["tun"].get("file-descriptor").is_none());
    }
}
