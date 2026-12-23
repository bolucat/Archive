//! The macOS [`DnsController`]: one `State:` key in the dynamic store.
//!
//! Creating the key overrides resolution, deleting it restores whatever was
//! there, and it cannot survive a reboot. `networksetup -setdnsservers` has no
//! such property: its only restore is writing back a remembered value.
//!
//! The key names no real network service, and configd's IPMonitor ignores the
//! `ServerAddresses` of a service that is not primary. What it does accept from
//! one is a *supplemental* resolver. Matching the empty domain makes that
//! resolver answer every query and sort before the primary service's default
//! resolver, which is how VPNs take over DNS. The first resolver is also what
//! IPMonitor publishes to `/etc/resolv.conf`
//! (`configd/Plugins/IPMonitor/dns-configuration.c`, `ip_plugin.c`).
//!
//! Pointing the host at an address nobody answers on cuts it off the network,
//! so `apply` first proves that the core serves the address, then that the host
//! resolves through it, and removes the key when either proof fails.

use std::{
    net::{IpAddr, Ipv4Addr},
    process::Stdio,
    time::Duration,
};

use tokio::io::AsyncWriteExt;
use yaml_serde::{Mapping, Value};

use super::{DnsController, DnsError, DnsIntent, DnsOverrideRecord, DnsOverrideState};
use crate::{Epoch, runtime::BoxFuture};

/// The dynamic-store key every host of this product owns.
pub const STORE_KEY: &str = "State:/Network/Service/nyanpasu-dns/DNS";

/// The only port a system resolver address can be reached on.
const DNS_PORT: &str = "53";

/// How long the core may take to bind its DNS listener after it is ready:
/// mihomo opens its controller before it applies the `dns` section.
const LISTEN_TIMEOUT: Duration = Duration::from_secs(3);
/// How long IPMonitor may take to rebuild the resolver list. With
/// [`LISTEN_TIMEOUT`] this stays well inside the default `dns_timeout`.
const RESOLVER_TIMEOUT: Duration = Duration::from_secs(3);
const POLL_INTERVAL: Duration = Duration::from_millis(200);

pub struct MacosDnsController {
    store_key: String,
}

impl MacosDnsController {
    pub fn new(store_key: String) -> Self {
        Self { store_key }
    }

    /// The servers under the owned key, or `None` when it does not exist.
    async fn read_back(&self) -> Result<Option<Vec<String>>, DnsError> {
        let output = scutil(&format!("show {}\n", self.store_key)).await?;
        Ok(parse_store_servers(&output))
    }

    async fn remove(&self) -> Result<(), DnsError> {
        scutil(&format!("remove {}\n", self.store_key)).await?;
        if self.read_back().await?.is_some() {
            return Err(DnsError::Command(
                "read-back still shows the override after restore".into(),
            ));
        }
        Ok(())
    }

    async fn take_over(&self, servers: &[String], core_pid: Option<u32>) -> Result<(), DnsError> {
        wait_for_listener(servers, core_pid).await?;
        scutil(&set_script(&self.store_key, servers)).await?;
        let observed = self.read_back().await?;
        if observed.as_deref() != Some(servers) {
            return Err(DnsError::Command(format!(
                "read-back mismatch after apply: {observed:?}"
            )));
        }
        wait_for_first_resolver(servers).await
    }
}

impl DnsController for MacosDnsController {
    /// TUN alone cannot hijack lookups sent to a resolver on the local network:
    /// they leave through the LAN route and never enter the tunnel. So the host
    /// is pointed at the core whenever TUN is on and the core serves port 53.
    fn desired(&self, effective: &Mapping) -> Option<DnsIntent> {
        if !is_enabled(effective, "tun") || !is_enabled(effective, "dns") {
            return None;
        }
        let dns = effective.get("dns")?.as_mapping()?;
        let Some(server) = dns
            .get("listen")
            .and_then(Value::as_str)
            .and_then(system_resolver_address)
        else {
            tracing::warn!(
                "TUN is on but `dns.listen` is not an address on port 53; \
                 leaving the system DNS unchanged"
            );
            return None;
        };
        if uses_system_resolver(dns) {
            tracing::warn!(
                "`dns` forwards to the system resolver, which would loop back into the core; \
                 leaving the system DNS unchanged"
            );
            return None;
        }
        Some(DnsIntent {
            servers: vec![server.to_string()],
        })
    }

    fn apply<'a>(
        &'a self,
        intent: &'a DnsIntent,
        runtime_epoch: Epoch,
        core_pid: Option<u32>,
    ) -> BoxFuture<'a, Result<DnsOverrideRecord, DnsError>> {
        Box::pin(async move {
            let previous = self.read_back().await?.unwrap_or_default();
            if let Err(error) = self.take_over(&intent.servers, core_pid).await {
                // The key may also be left from an earlier apply whose core
                // served the address; it must not outlive that.
                if let Err(cleanup) = self.remove().await {
                    tracing::error!("failed to withdraw the dns override: {cleanup}");
                }
                return Err(error);
            }
            Ok(DnsOverrideRecord {
                interface: self.store_key.clone(),
                previous,
                applied: intent.servers.clone(),
                runtime_epoch: runtime_epoch.get(),
                owner_generation: None,
                state: DnsOverrideState::Applied,
            })
        })
    }

    /// Structural restore: deletes the owned key. No remembered value can be
    /// stale because nothing is written back.
    fn restore<'a>(
        &'a self,
        _record: &'a DnsOverrideRecord,
    ) -> BoxFuture<'a, Result<(), DnsError>> {
        Box::pin(self.remove())
    }
}

fn is_enabled(effective: &Mapping, section: &str) -> bool {
    effective
        .get(section)
        .and_then(|section| section.get("enable"))
        .and_then(Value::as_bool)
        .unwrap_or(false)
}

/// The address the host reaches a `dns.listen` value at, when a system resolver
/// can use it at all.
fn system_resolver_address(listen: &str) -> Option<IpAddr> {
    let (host, port) = listen.rsplit_once(':')?;
    if port != DNS_PORT {
        return None;
    }
    let host = host
        .strip_prefix('[')
        .and_then(|host| host.strip_suffix(']'))
        .unwrap_or(host);
    if host.is_empty() || host == "localhost" {
        return Some(Ipv4Addr::LOCALHOST.into());
    }
    let address: IpAddr = host.parse().ok()?;
    // Both wildcards accept IPv4: the cores bind `[::]` dual-stack.
    Some(if address.is_unspecified() {
        Ipv4Addr::LOCALHOST.into()
    } else {
        address
    })
}

/// Whether any upstream of the core is the resolver this override replaces.
fn uses_system_resolver(dns: &Mapping) -> bool {
    fn names_system(value: &Value) -> bool {
        match value {
            Value::String(server) => {
                let server = server.split('#').next().unwrap_or_default();
                server == "system" || server.starts_with("system://") || server == "dhcp://system"
            }
            Value::Sequence(servers) => servers.iter().any(names_system),
            Value::Mapping(policy) => policy.iter().any(|(_, servers)| names_system(servers)),
            _ => false,
        }
    }
    [
        "default-nameserver",
        "nameserver",
        "fallback",
        "proxy-server-nameserver",
        "direct-nameserver",
        "nameserver-policy",
        "proxy-server-nameserver-policy",
    ]
    .into_iter()
    .any(|key| dns.get(key).is_some_and(names_system))
}

fn set_script(store_key: &str, servers: &[String]) -> String {
    format!(
        "d.init\n\
         d.add ServerAddresses * {}\n\
         d.add SupplementalMatchDomains * \"\"\n\
         d.add SupplementalMatchOrders * # 1\n\
         set {store_key}\n",
        servers.join(" ")
    )
}

/// The `ServerAddresses` array in the output of scutil's `show`.
fn parse_store_servers(output: &str) -> Option<Vec<String>> {
    if output.contains("No such key") {
        return None;
    }
    Some(
        output
            .lines()
            .map(str::trim)
            .skip_while(|line| !line.starts_with("ServerAddresses"))
            .skip(1)
            .take_while(|line| *line != "}")
            .filter_map(|line| line.split_once(" : "))
            .map(|(_, server)| server.to_owned())
            .collect(),
    )
}

/// The nameservers of `resolver #1` in the output of `scutil --dns`.
fn parse_first_resolver(output: &str) -> Vec<String> {
    output
        .lines()
        .map(str::trim)
        .skip_while(|line| *line != "resolver #1")
        .skip(1)
        .take_while(|line| !line.is_empty() && !line.starts_with("resolver #"))
        .filter(|line| line.starts_with("nameserver["))
        .filter_map(|line| line.split_once(" : "))
        .map(|(_, server)| server.to_owned())
        .collect()
}

/// Whether `lsof -Fn` output names a socket bound to `server`. A connected
/// socket (`local->remote`) is one of the core's own upstream queries.
fn is_bound(lsof_output: &str, server: &str) -> bool {
    lsof_output
        .lines()
        .filter_map(|line| line.strip_prefix('n'))
        .filter_map(|name| name.strip_suffix(":53"))
        .filter(|name| !name.contains("->"))
        .map(|host| host.trim_matches(['[', ']']))
        .any(|host| host == "*" || host == server)
}

/// Proves the core itself holds every address. mihomo only logs a failed bind
/// and keeps running, and whatever took the port may well answer queries, so
/// neither a running core nor a DNS reply is evidence.
async fn wait_for_listener(servers: &[String], core_pid: Option<u32>) -> Result<(), DnsError> {
    let Some(pid) = core_pid else {
        return Err(DnsError::Command(
            "the core has no process to verify the dns listener of".into(),
        ));
    };
    let pid = pid.to_string();
    let deadline = tokio::time::Instant::now() + LISTEN_TIMEOUT;
    loop {
        // Exits non-zero when nothing matches, so only its output is read.
        let output = tokio::process::Command::new("/usr/sbin/lsof")
            .args(["-nP", "-a", "-p", &pid, "-iUDP:53", "-Fn"])
            .stdin(Stdio::null())
            .kill_on_drop(true)
            .output()
            .await?;
        let output = String::from_utf8_lossy(&output.stdout);
        if servers.iter().all(|server| is_bound(&output, server)) {
            return Ok(());
        }
        if tokio::time::Instant::now() >= deadline {
            return Err(DnsError::Command(format!(
                "the core is not listening on port 53 of {}; another program may hold the port",
                servers.join(", ")
            )));
        }
        tokio::time::sleep(POLL_INTERVAL).await;
    }
}

/// The key existing proves nothing about resolution; the resolver list does.
async fn wait_for_first_resolver(servers: &[String]) -> Result<(), DnsError> {
    let deadline = tokio::time::Instant::now() + RESOLVER_TIMEOUT;
    loop {
        let output = tokio::process::Command::new("/usr/sbin/scutil")
            .arg("--dns")
            .stdin(Stdio::null())
            .kill_on_drop(true)
            .output()
            .await?;
        let observed = parse_first_resolver(&String::from_utf8_lossy(&output.stdout));
        if observed == servers {
            return Ok(());
        }
        if tokio::time::Instant::now() >= deadline {
            return Err(DnsError::Command(format!(
                "the first system resolver is {observed:?} instead of {servers:?}"
            )));
        }
        tokio::time::sleep(POLL_INTERVAL).await;
    }
}

async fn scutil(script: &str) -> Result<String, DnsError> {
    let mut child = tokio::process::Command::new("/usr/sbin/scutil")
        .stdin(Stdio::piped())
        .stdout(Stdio::piped())
        .stderr(Stdio::piped())
        // The orchestrator bounds this call and drops the future on timeout;
        // without this the child would outlive it.
        .kill_on_drop(true)
        .spawn()?;
    child
        .stdin
        .as_mut()
        .expect("stdin was piped")
        .write_all(script.as_bytes())
        .await?;
    let output = child.wait_with_output().await?;
    if !output.status.success() {
        return Err(DnsError::Command(
            String::from_utf8_lossy(&output.stderr).into_owned(),
        ));
    }
    Ok(String::from_utf8_lossy(&output.stdout).into_owned())
}

#[cfg(test)]
mod tests {
    use super::*;

    fn desired(config: &str) -> Option<Vec<String>> {
        MacosDnsController::new(STORE_KEY.to_owned())
            .desired(&yaml_serde::from_str(config).unwrap())
            .map(|intent| intent.servers)
    }

    fn desired_for_listen(listen: &str) -> Option<Vec<String>> {
        desired(&format!(
            "tun: {{ enable: true }}\ndns: {{ enable: true, listen: {listen} }}\n"
        ))
    }

    #[test]
    fn a_port_53_listener_is_taken_over_at_its_reachable_address() {
        for (listen, server) in [
            ("'127.0.0.1:53'", "127.0.0.1"),
            ("':53'", "127.0.0.1"),
            ("'0.0.0.0:53'", "127.0.0.1"),
            ("'localhost:53'", "127.0.0.1"),
            ("'[::]:53'", "127.0.0.1"),
            ("'[::1]:53'", "::1"),
            ("'192.168.1.2:53'", "192.168.1.2"),
        ] {
            assert_eq!(
                desired_for_listen(listen),
                Some(vec![server.to_owned()]),
                "{listen}"
            );
        }
    }

    #[test]
    fn an_unusable_listener_is_not_taken_over() {
        for listen in [
            "null",
            "''",
            "'127.0.0.1:1053'",
            "'[::1]:5353'",
            "'dns.lan:53'",
        ] {
            assert_eq!(desired_for_listen(listen), None, "{listen}");
        }
        assert_eq!(
            desired("tun: { enable: true }\ndns: { enable: true }"),
            None
        );
    }

    #[test]
    fn both_tun_and_dns_have_to_be_enabled() {
        for config in [
            "tun: { enable: false }\ndns: { enable: true, listen: '127.0.0.1:53' }",
            "dns: { enable: true, listen: '127.0.0.1:53' }",
            "tun: { enable: true }\ndns: { enable: false, listen: '127.0.0.1:53' }",
            "tun: { enable: true }\ndns: { listen: '127.0.0.1:53' }",
            "tun: { enable: true }",
        ] {
            assert_eq!(desired(config), None, "{config}");
        }
    }

    /// The core reads the system resolver back from the host, so it would
    /// forward the query to itself.
    #[test]
    fn a_core_that_forwards_to_the_system_resolver_is_not_taken_over() {
        let with = |upstreams: &str| {
            desired(&format!(
                "tun: {{ enable: true }}\ndns: {{ enable: true, listen: '127.0.0.1:53', {upstreams} }}"
            ))
        };
        for upstreams in [
            "nameserver: [223.5.5.5, system]",
            "default-nameserver: ['system://']",
            "nameserver: ['dhcp://system']",
            "nameserver-policy: { '+.lan': system }",
            "nameserver-policy: { '+.lan': [1.1.1.1, 'system#DIRECT'] }",
        ] {
            assert_eq!(with(upstreams), None, "{upstreams}");
        }
        assert!(with("nameserver: [223.5.5.5, 'dhcp://en0'], fake-ip-filter: [system]").is_some());
    }

    #[test]
    fn the_key_registers_a_resolver_for_every_domain() {
        assert_eq!(
            set_script("State:/x/DNS", &["127.0.0.1".to_owned()]),
            "d.init\n\
             d.add ServerAddresses * 127.0.0.1\n\
             d.add SupplementalMatchDomains * \"\"\n\
             d.add SupplementalMatchOrders * # 1\n\
             set State:/x/DNS\n"
        );
    }

    #[test]
    fn read_back_takes_only_the_server_addresses() {
        let output = "<dictionary> {\n  ServerAddresses : <array> {\n    0 : 127.0.0.1\n    1 : ::1\n  }\n  SupplementalMatchDomains : <array> {\n    0 : \n  }\n  SupplementalMatchOrders : <array> {\n    0 : 1\n  }\n}\n";
        assert_eq!(
            parse_store_servers(output),
            Some(vec!["127.0.0.1".to_owned(), "::1".to_owned()])
        );
        assert_eq!(parse_store_servers("  No such key\n"), None);
    }

    #[test]
    fn only_the_first_unscoped_resolver_counts() {
        let output = "DNS configuration\n\nresolver #1\n  nameserver[0] : 127.0.0.1\n  flags    : Supplemental, Request A records\n  order    : 1\n\nresolver #2\n  nameserver[0] : 172.20.1.1\n  order    : 200000\n\nDNS configuration (for scoped queries)\n\nresolver #1\n  nameserver[0] : 172.20.1.1\n";
        assert_eq!(parse_first_resolver(output), ["127.0.0.1"]);
        assert!(parse_first_resolver("No DNS configuration available\n").is_empty());
    }

    #[test]
    fn only_a_socket_the_core_bound_counts_as_listening() {
        assert!(is_bound("p42\nf9\nn127.0.0.1:53\n", "127.0.0.1"));
        assert!(is_bound("p42\nf9\nn*:53\n", "127.0.0.1"));
        assert!(is_bound("p42\nf9\nn[::1]:53\n", "::1"));
        assert!(!is_bound("p42\nf9\nn[::1]:53\n", "127.0.0.1"));
        assert!(!is_bound(
            "p42\nf9\nn127.0.0.1:50000->127.0.0.1:53\n",
            "127.0.0.1"
        ));
        assert!(!is_bound("", "127.0.0.1"));
    }
}
