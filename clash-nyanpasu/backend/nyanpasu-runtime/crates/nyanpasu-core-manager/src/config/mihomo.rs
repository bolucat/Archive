//! Deny-by-default classification of Mihomo runtime-config changes, and the
//! `GET /configs` projection used to verify a `PATCH`.
//!
//! Every field table here mirrors Mihomo's own config schema and its Clash
//! RESTful API surface, so nothing in this module generalizes to another core:
//! Other cores use sibling classifiers on top of [`super::diff`].

use std::collections::BTreeSet;

use yaml_serde::{Mapping, Value};

use crate::{
    Error, InstanceSpec,
    config::{
        clash,
        diff::{DiffEntry, collect_leaves, diff, value_at},
    },
    kind::CoreKind,
};

/// Mihomo's numeric inbound listeners. Zeroing them is what lets a bootstrap
/// epoch overlap the outgoing one instead of fighting it for ports.
const INBOUND_PORT_FIELDS: &[&str] = &[
    "port",
    "socks-port",
    "redir-port",
    "tproxy-port",
    "mixed-port",
];

const PATCH_FIELDS: &[&str] = &[
    "port",
    "socks-port",
    "redir-port",
    "tproxy-port",
    "mixed-port",
    "tun",
    "tuic-server",
    "ss-config",
    "vmess-config",
    "tcptun-config",
    "udptun-config",
    "allow-lan",
    "skip-auth-prefixes",
    "lan-allowed-ips",
    "lan-disallowed-ips",
    "bind-address",
    "mode",
    "log-level",
    "ipv6",
    "sniffing",
    "tcp-concurrent",
    "find-process-mode",
    "interface-name",
];

const TUN_PATCH_FIELDS: &[&str] = &[
    "enable",
    "device",
    "stack",
    "dns-hijack",
    "auto-route",
    "auto-detect-interface",
    "mtu",
    "gso",
    "gso-max-size",
    "inet6-address",
    "iproute2-table-index",
    "iproute2-rule-index",
    "auto-redirect",
    "auto-redirect-input-mark",
    "auto-redirect-output-mark",
    "auto-redirect-iproute2-fallback-rule-index",
    "loopback-address",
    "strict-route",
    "route-address",
    "route-address-set",
    "route-exclude-address",
    "route-exclude-address-set",
    "include-interface",
    "exclude-interface",
    "include-uid",
    "include-uid-range",
    "exclude-uid",
    "exclude-uid-range",
    "include-android-user",
    "include-package",
    "exclude-package",
    "include-mac-address",
    "exclude-mac-address",
    "endpoint-independent-nat",
    "udp-timeout",
    "icmp-timeout",
    "file-descriptor",
    "inet4-route-address",
    "inet6-route-address",
    "inet4-route-exclude-address",
    "inet6-route-exclude-address",
    "recvmsgx",
    "sendmsgx",
];

const TUIC_SERVER_PATCH_FIELDS: &[&str] = &[
    "enable",
    "listen",
    "token",
    "users",
    "certificate",
    "private-key",
    "congestion-controller",
    "max-idle-time",
    "authentication-timeout",
    "alpn",
    "max-udp-relay-packet-size",
    "cwnd",
    "bbr-profile",
];

const RELOAD_FIELDS: &[&str] = &[
    "proxies",
    "proxy-groups",
    "proxy-providers",
    "rule-providers",
    "providers",
    "rules",
    "hosts",
    "dns",
];

/// Zeroes Mihomo's inbound surface so a bootstrap epoch can run alongside the
/// outgoing one. Only reached through `prepare_bootstrap`, which the graceful
/// switch path gates on [`CoreKind::Mihomo`].
pub(super) fn zero_inbounds(document: &mut Mapping) {
    for key in INBOUND_PORT_FIELDS {
        zero_listener(document, key);
    }
    if let Some(tun) = document
        .get_mut(Value::String("tun".to_owned()))
        .and_then(Value::as_mapping_mut)
    {
        let enable = Value::String("enable".to_owned());
        if tun.get(&enable).and_then(Value::as_bool) == Some(true) {
            tun.insert(enable, Value::from(false));
        }
    }
}

fn zero_listener(document: &mut Mapping, key: &str) {
    let key = Value::String(key.to_owned());
    if document
        .get(&key)
        .and_then(Value::as_i64)
        .filter(|value| *value != 0)
        .is_some()
    {
        document.insert(key, Value::from(0));
    }
}

#[derive(Debug)]
pub(crate) enum ConfigChange {
    Noop,
    Patch {
        patch: Box<clash_api::ConfigPatch>,
        projection: RuntimeProjection,
    },
    Reload,
    Switch,
}

#[derive(Debug)]
pub(crate) struct RuntimeProjection {
    pub(super) expected: Vec<(Vec<String>, Value)>,
}

impl RuntimeProjection {
    /// `actual` is the `GET /configs` response, typed or raw.
    pub(crate) fn verify(&self, actual: &impl serde::Serialize) -> Result<bool, Error> {
        let actual = yaml_serde::to_value(actual)?;
        Ok(self.expected.iter().all(|(path, expected)| {
            value_at(&actual, path).is_some_and(|actual| actual == expected)
        }))
    }
}

pub(crate) fn restoration_patch(
    bootstrap: &Mapping,
    desired: &Mapping,
) -> Result<Option<(Box<clash_api::ConfigPatch>, RuntimeProjection)>, Error> {
    match classify_documents(bootstrap, desired)? {
        ConfigChange::Noop => Ok(None),
        ConfigChange::Patch { patch, projection } => Ok(Some((patch, projection))),
        ConfigChange::Reload | ConfigChange::Switch => Err(Error::InvalidConfig(
            "graceful bootstrap cannot be restored losslessly with ConfigPatch".into(),
        )),
    }
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub(crate) enum OverlapBlock {
    DnsListen,
    InboundSurface,
}

/// One side of a classification: the two documents an epoch was planned from
/// and the process spec it would run under. Bundling them keeps each side
/// together instead of interleaving six references in which the four
/// `&Mapping` are mutually interchangeable and so are the two `&InstanceSpec`.
#[derive(Clone, Copy)]
pub(crate) struct ConfigClassificationView<'a> {
    pub source: &'a Mapping,
    pub effective: &'a Mapping,
    pub spec: &'a InstanceSpec,
    pub host_tun_generation: Option<u64>,
}

pub(crate) fn classify(
    current: ConfigClassificationView<'_>,
    desired: ConfigClassificationView<'_>,
) -> Result<ConfigChange, Error> {
    if process_spec_changed(current.spec, desired.spec) {
        return Ok(ConfigChange::Switch);
    }

    if desired.spec.core.kind == CoreKind::Meow {
        return Ok(super::meow::classify(current, desired));
    }
    let source_diff = diff(current.source, desired.source);
    if desired.spec.core.kind != CoreKind::Mihomo {
        // Non-mihomo kinds degrade to Switch. An identical config is still a
        // Noop — but only when the *effective* documents also match: a
        // capability change (e.g. the binary was replaced in place and now
        // resolves a different version) can alter the derived config and the
        // resolved controller without any source edit, and that must restart.
        let unchanged =
            source_diff.is_empty() && diff(current.effective, desired.effective).is_empty();
        return Ok(if unchanged {
            ConfigChange::Noop
        } else {
            ConfigChange::Switch
        });
    }

    if source_diff.iter().any(|entry| {
        entry
            .path
            .first()
            .is_some_and(|root| clash::CONTROLLER_FIELDS.contains(&root.as_str()))
            || is_dns_listen(&entry.path)
    }) {
        return Ok(ConfigChange::Switch);
    }
    if current.host_tun_generation != desired.host_tun_generation
        || inherited_tun_changed(current.effective, desired.effective)
    {
        return Ok(ConfigChange::Switch);
    }
    classify_documents(current.effective, desired.effective)
}

/// A core inherits a TUN descriptor when it starts and closes it with the listener, so any change
/// to a device it was given needs a new process.
fn inherited_tun_changed(current: &Mapping, desired: &Mapping) -> bool {
    let [current, desired] = [current, desired].map(|document| document.get("tun"));
    current != desired
        && [current, desired]
            .into_iter()
            .flatten()
            .any(|tun| tun.get("file-descriptor").is_some())
}

fn process_spec_changed(current: &InstanceSpec, desired: &InstanceSpec) -> bool {
    current.core.kind != desired.core.kind
        || current.core.binary_path != desired.core.binary_path
        || current.core.version != desired.core.version
        || current.core.features != desired.core.features
        || current.working_dir != desired.working_dir
        || current.options.startup_timeout != desired.options.startup_timeout
        || current.options.health != desired.options.health
        || current.options.restart_policy != desired.options.restart_policy
        || current.options.backoff != desired.options.backoff
}

fn classify_documents(current: &Mapping, desired: &Mapping) -> Result<ConfigChange, Error> {
    if dns_listen(current) != dns_listen(desired) {
        return Ok(ConfigChange::Switch);
    }
    let changes = diff(current, desired);
    if changes.is_empty() {
        return Ok(ConfigChange::Noop);
    }

    let patchable = changes.iter().all(|entry| {
        entry.new.is_some()
            && entry.path.first().is_some_and(|root| {
                PATCH_FIELDS.contains(&root.as_str()) && patch_nested_path_is_supported(&entry.path)
            })
    });
    if patchable {
        return build_patch(desired, &changes);
    }

    let reloadable = changes.iter().all(|entry| {
        entry.path.first().is_some_and(|root| {
            RELOAD_FIELDS.contains(&root.as_str())
                && !is_dns_listen(&entry.path)
                && !(root == "dns" && entry.path.len() == 1)
        })
    });
    Ok(if reloadable {
        ConfigChange::Reload
    } else {
        ConfigChange::Switch
    })
}

fn patch_nested_path_is_supported(path: &[String]) -> bool {
    match path.first().map(String::as_str) {
        Some("tun") => path
            .get(1)
            .is_some_and(|field| TUN_PATCH_FIELDS.contains(&field.as_str())),
        Some("tuic-server") => path
            .get(1)
            .is_some_and(|field| TUIC_SERVER_PATCH_FIELDS.contains(&field.as_str())),
        Some(_) => path.len() == 1,
        None => false,
    }
}

fn build_patch(desired: &Mapping, changes: &[DiffEntry]) -> Result<ConfigChange, Error> {
    let roots: BTreeSet<&str> = changes
        .iter()
        .filter_map(|entry| entry.path.first().map(String::as_str))
        .collect();
    let mut document = Mapping::new();
    for root in roots {
        let key = Value::String(root.to_owned());
        let Some(value) = desired.get(&key) else {
            return Ok(ConfigChange::Switch);
        };
        let value = match root {
            "tun" => filter_mapping(value, TUN_PATCH_FIELDS)?,
            "tuic-server" => filter_mapping(value, TUIC_SERVER_PATCH_FIELDS)?,
            _ => value.clone(),
        };
        document.insert(key, value);
    }
    for required_enable in ["tun", "tuic-server"] {
        if document.contains_key(Value::String(required_enable.to_owned()))
            && document
                .get(Value::String(required_enable.to_owned()))
                .and_then(Value::as_mapping)
                .and_then(|mapping| mapping.get(Value::String("enable".to_owned())))
                .and_then(Value::as_bool)
                .is_none()
        {
            return Ok(ConfigChange::Switch);
        }
    }
    let Ok(patch) = yaml_serde::from_value::<clash_api::ConfigPatch>(Value::Mapping(document))
    else {
        return Ok(ConfigChange::Switch);
    };
    let serialized = yaml_serde::to_value(&patch)?;
    let mut expected = Vec::new();
    collect_leaves(&serialized, &mut Vec::new(), &mut expected);
    Ok(ConfigChange::Patch {
        patch: Box::new(patch),
        projection: RuntimeProjection { expected },
    })
}

fn filter_mapping(value: &Value, allowed: &[&str]) -> Result<Value, Error> {
    let mapping = value
        .as_mapping()
        .ok_or_else(|| Error::InvalidConfig("patchable nested config must be a mapping".into()))?;
    let mut filtered = Mapping::new();
    for (key, value) in mapping {
        let Some(key_text) = key.as_str() else {
            return Err(Error::InvalidConfig("config keys must be strings".into()));
        };
        if allowed.contains(&key_text) {
            filtered.insert(key.clone(), value.clone());
        }
    }
    Ok(Value::Mapping(filtered))
}

fn is_dns_listen(path: &[String]) -> bool {
    path.first().is_some_and(|value| value == "dns")
        && path.get(1).is_some_and(|value| value == "listen")
}

fn dns_listen(document: &Mapping) -> Option<&Value> {
    document
        .get(Value::String("dns".into()))
        .and_then(Value::as_mapping)
        .and_then(|dns| dns.get(Value::String("listen".into())))
}

pub(crate) fn overlap_block(document: &Mapping) -> Option<OverlapBlock> {
    if let Some(listen) = document
        .get(Value::String("dns".into()))
        .and_then(Value::as_mapping)
        .and_then(|dns| dns.get(Value::String("listen".into())))
    {
        return match listen.as_str() {
            Some("") => None,
            Some(_) => Some(OverlapBlock::DnsListen),
            None if listen.is_null() => None,
            None => Some(OverlapBlock::InboundSurface),
        };
    }
    for key in INBOUND_PORT_FIELDS {
        if document
            .get(Value::String((*key).into()))
            .is_some_and(|value| value.as_i64().is_none())
        {
            return Some(OverlapBlock::InboundSurface);
        }
    }
    if let Some(tun) = document.get(Value::String("tun".into())) {
        let Some(tun) = tun.as_mapping() else {
            return Some(OverlapBlock::InboundSurface);
        };
        if tun
            .get(Value::String("enable".into()))
            .is_some_and(|enable| enable.as_bool().is_none())
        {
            return Some(OverlapBlock::InboundSurface);
        }
    }
    if let Some(tuic) = document.get(Value::String("tuic-server".into())) {
        let Some(tuic) = tuic.as_mapping() else {
            return Some(OverlapBlock::InboundSurface);
        };
        match tuic.get(Value::String("enable".into())) {
            Some(enable) if enable.as_bool() == Some(false) => {}
            None if tuic.is_empty() => {}
            Some(_) | None => return Some(OverlapBlock::InboundSurface),
        }
    }
    for key in [
        "ss-config",
        "vmess-config",
        "tcptun-config",
        "udptun-config",
    ] {
        if document
            .get(Value::String(key.into()))
            .is_some_and(|value| value.as_str() != Some(""))
        {
            return Some(OverlapBlock::InboundSurface);
        }
    }
    for key in ["listeners", "tunnels"] {
        if document
            .get(Value::String(key.into()))
            .is_some_and(nonempty_collection)
        {
            return Some(OverlapBlock::InboundSurface);
        }
    }
    for key in document.keys().filter_map(Value::as_str) {
        let inbound_like = key.ends_with("-port")
            || key.contains("listener")
            || key.contains("inbound")
            || key.contains("tunnel");
        if inbound_like && !PATCH_FIELDS.contains(&key) && !matches!(key, "listeners" | "tunnels") {
            return Some(OverlapBlock::InboundSurface);
        }
    }
    None
}

fn nonempty_collection(value: &Value) -> bool {
    match value {
        Value::Null => false,
        Value::String(value) => !value.is_empty(),
        Value::Sequence(value) => !value.is_empty(),
        Value::Mapping(value) => !value.is_empty(),
        Value::Bool(_) | Value::Number(_) | Value::Tagged(_) => true,
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::{CoreSpec, InstanceOptions};

    fn mapping(yaml: &str) -> Mapping {
        yaml_serde::from_str(yaml).unwrap()
    }

    fn spec(kind: CoreKind, binary: &str) -> InstanceSpec {
        InstanceSpec {
            core: CoreSpec {
                execution_guard: None,
                kind,
                binary_path: binary.into(),
                version: None,
                features: Vec::new(),
            },
            config_path: "source.yaml".into(),
            working_dir: ".".into(),
            pid_file: None,
            options: InstanceOptions::default(),
        }
    }

    #[test]
    fn policy_is_not_a_process_option_but_backoff_still_is() {
        let current = spec(CoreKind::Mihomo, "mihomo");
        let mut desired = current.clone();
        desired.options.local_ipc = Some(crate::LocalIpcSettings {
            policy: crate::LocalIpcPolicy::Disable,
            keep_http_controller: false,
        });
        assert!(!process_spec_changed(&current, &desired));
        desired.options.backoff =
            nyanpasu_utils::process::Backoff::exponential(nyanpasu_utils::process::BackoffRange {
                initial: std::time::Duration::from_millis(10),
                max: std::time::Duration::from_secs(2),
            });
        assert!(process_spec_changed(&current, &desired));
    }

    #[test]
    fn projection_does_not_treat_absent_false_or_zero_as_observed_values() {
        let projection = super::RuntimeProjection {
            expected: vec![
                (vec!["allow-lan".into()], Value::Bool(false)),
                (vec!["mixed-port".into()], yaml_serde::to_value(0).unwrap()),
            ],
        };
        let missing = yaml_serde::from_str::<clash_api::RuntimeConfig>("{}").unwrap();
        assert!(!projection.verify(&missing).unwrap());
        let present =
            yaml_serde::from_str::<clash_api::RuntimeConfig>("allow-lan: false\nmixed-port: 0")
                .unwrap();
        assert!(projection.verify(&present).unwrap());
    }

    #[test]
    fn patch_reload_and_switch_are_deny_by_default() {
        assert!(matches!(
            classify_documents(&mapping("allow-lan: false"), &mapping("allow-lan: true")).unwrap(),
            ConfigChange::Patch { .. }
        ));
        assert!(matches!(
            classify_documents(
                &mapping("rules: [MATCH,DIRECT]"),
                &mapping("rules: [MATCH,REJECT]")
            )
            .unwrap(),
            ConfigChange::Reload
        ));
        for desired in [
            "external-controller: 127.0.0.1:9091",
            "secret: changed",
            "dns: { listen: '127.0.0.1:1053' }",
            "unknown-field: true",
        ] {
            assert!(matches!(
                classify_documents(&Mapping::new(), &mapping(desired)).unwrap(),
                ConfigChange::Switch
            ));
        }
    }

    #[test]
    fn deletion_is_never_patch() {
        assert!(matches!(
            classify_documents(&mapping("allow-lan: true"), &Mapping::new()).unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn dns_root_shape_changes_are_never_reloadable() {
        let current = mapping("dns: {listen: '127.0.0.1:1053', ipv6: false}");
        for desired in ["dns: null", "dns: disabled", "dns: [invalid]"] {
            assert!(
                matches!(
                    classify_documents(&current, &mapping(desired)).unwrap(),
                    ConfigChange::Switch
                ),
                "{desired} bypassed dns.listen protection"
            );
        }
        assert!(matches!(
            classify_documents(&mapping("dns: {ipv6: false}"), &mapping("dns: null")).unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn identical_config_is_noop_for_every_kind() {
        for kind in [CoreKind::Mihomo, CoreKind::ClashRust, CoreKind::Meow] {
            let spec = spec(kind, "core");
            assert!(
                matches!(
                    classify(
                        ConfigClassificationView {
                            source: &mapping("mixed-port: 7890"),
                            effective: &Mapping::new(),
                            spec: &spec,
                            host_tun_generation: None,
                        },
                        ConfigClassificationView {
                            source: &mapping("mixed-port: 7890"),
                            effective: &Mapping::new(),
                            spec: &spec,
                            host_tun_generation: None,
                        },
                    )
                    .unwrap(),
                    ConfigChange::Noop
                ),
                "{kind:?} should noop on an identical config"
            );
        }
    }

    #[test]
    fn meow_patches_only_enable_and_checks_both_documents_and_process_spec() {
        let spec = spec(CoreKind::Meow, "meow");
        let old = mapping(
            "tun: {enable: true, auto-route: {enable: true}, inet4-address: '192.0.2.1/30'}",
        );
        let new = mapping(
            "tun: {enable: false, auto-route: {enable: true}, inet4-address: '192.0.2.1/30'}",
        );
        let classify_meow = |source: &Mapping, effective: &Mapping, desired_spec: &InstanceSpec| {
            classify(
                ConfigClassificationView {
                    source: &old,
                    effective: &old,
                    spec: &spec,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source,
                    effective,
                    spec: desired_spec,
                    host_tun_generation: None,
                },
            )
            .unwrap()
        };
        let ConfigChange::Patch { patch, .. } = classify_meow(&new, &new, &spec) else {
            panic!("expected Meow enable patch");
        };
        assert_eq!(
            serde_json::to_value(patch).unwrap(),
            serde_json::json!({"tun": {"enable": false}})
        );
        for yaml in [
            "tun: {auto-route: {enable: true}, inet4-address: '192.0.2.1/30'}",
            "tun: {enable: null}",
            "tun: {enable: 'false'}",
            "tun: {enable: false, mtu: 1500}",
            "tun: {enable: false}\ndns: {enable: true}",
            "tun: {enable: false}\nunknown: true",
        ] {
            let invalid = mapping(yaml);
            assert!(
                matches!(classify_meow(&invalid, &new, &spec), ConfigChange::Switch),
                "source {yaml}"
            );
            assert!(
                matches!(classify_meow(&new, &invalid, &spec), ConfigChange::Switch),
                "effective {yaml}"
            );
        }
        let mut other = spec.clone();
        other.core.binary_path = "other-meow".into();
        assert!(matches!(
            classify_meow(&new, &new, &other),
            ConfigChange::Switch
        ));
        assert!(matches!(
            classify_meow(
                &old,
                &mapping("tun: {enable: true}\nexternal-controller: new"),
                &spec
            ),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn non_mihomo_noop_requires_unchanged_effective_config() {
        // Same source, but capability resolution rewrote the controller:
        // the derived config changed, so this must restart, not noop.
        let spec = spec(CoreKind::ClashRust, "clash-rs");
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &mapping("mixed-port: 7890"),
                    effective: &mapping("external-controller: 127.0.0.1:9090"),
                    spec: &spec,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source: &mapping("mixed-port: 7890"),
                    effective: &mapping("external-controller-pipe: /tmp/core-1.sock"),
                    spec: &spec,
                    host_tun_generation: None,
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn mihomo_effective_controller_rewrite_switches() {
        // Same guarantee as above for the kind that *can* reconcile in place:
        // a controller the orchestrator rewrote is never patched or reloaded,
        // so an epoch's plan and its live instance cannot disagree on it.
        let spec = spec(CoreKind::Mihomo, "mihomo");
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &mapping("mixed-port: 7890"),
                    effective: &mapping("external-controller: 127.0.0.1:9090"),
                    spec: &spec,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source: &mapping("mixed-port: 7890"),
                    effective: &mapping("external-controller-pipe: /tmp/core-1.sock"),
                    spec: &spec,
                    host_tun_generation: None,
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn new_host_tun_generation_switches_even_when_descriptor_number_is_reused() {
        let spec = spec(CoreKind::Mihomo, "mihomo");
        let effective = mapping("tun: {enable: true, file-descriptor: 42}");
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &mapping("dns: {fake-ip-range: 198.18.0.1/16}\ntun: {enable: true}"),
                    effective: &effective,
                    spec: &spec,
                    host_tun_generation: Some(1),
                },
                ConfigClassificationView {
                    source: &mapping("dns: {fake-ip-range: 28.0.0.1/8}\ntun: {enable: true}"),
                    effective: &effective,
                    spec: &spec,
                    host_tun_generation: Some(2),
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn controller_process_and_unsupported_core_changes_switch() {
        let current = spec(CoreKind::Mihomo, "mihomo");
        let mut changed_binary = current.clone();
        changed_binary.core.binary_path = "other-mihomo".into();
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &mapping("external-controller: 127.0.0.1:9090"),
                    effective: &Mapping::new(),
                    spec: &current,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source: &mapping("external-controller: 127.0.0.1:9091"),
                    effective: &Mapping::new(),
                    spec: &current,
                    host_tun_generation: None,
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &Mapping::new(),
                    effective: &Mapping::new(),
                    spec: &current,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source: &Mapping::new(),
                    effective: &Mapping::new(),
                    spec: &changed_binary,
                    host_tun_generation: None,
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
        assert!(matches!(
            classify(
                ConfigClassificationView {
                    source: &Mapping::new(),
                    effective: &Mapping::new(),
                    spec: &current,
                    host_tun_generation: None,
                },
                ConfigClassificationView {
                    source: &Mapping::new(),
                    effective: &Mapping::new(),
                    spec: &spec(CoreKind::ClashRust, "clash-rs"),
                    host_tun_generation: None,
                },
            )
            .unwrap(),
            ConfigChange::Switch
        ));
    }

    #[test]
    fn nonzero_ports_are_zeroable_but_other_inbounds_block_overlap() {
        assert_eq!(overlap_block(&mapping("mixed-port: 7890")), None);
        for yaml in [
            "listeners: [{name: inbound}]",
            "tunnels: [tcp/1.1.1.1:1]",
            "dns: {listen: '127.0.0.1:1053'}",
            "tcptun-config: inbound",
            "new-listener: true",
            "dns: {listen: 1053}",
            "tun: {enable: yes}",
        ] {
            assert!(overlap_block(&mapping(yaml)).is_some(), "{yaml}");
        }
    }

    #[test]
    fn every_config_patch_field_has_a_runtime_projection() {
        let desired = mapping(
            r#"
port: 1
socks-port: 2
redir-port: 3
tproxy-port: 4
mixed-port: 5
tun:
  enable: true
  device: tun0
  stack: system
  dns-hijack: ['any:53']
  auto-route: true
  auto-detect-interface: true
  mtu: 1400
  gso: true
  gso-max-size: 32000
  inet6-address: ['fd00::1/126']
  iproute2-table-index: 100
  iproute2-rule-index: 10000
  auto-redirect: true
  auto-redirect-input-mark: 1
  auto-redirect-output-mark: 2
  auto-redirect-iproute2-fallback-rule-index: 3
  loopback-address: ['127.0.0.1']
  strict-route: true
  route-address: ['10.0.0.0/8']
  route-address-set: [private]
  route-exclude-address: ['192.0.2.0/24']
  route-exclude-address-set: [excluded]
  include-interface: [Ethernet]
  exclude-interface: [Loopback]
  include-uid: [1000]
  include-uid-range: ['1000:1001']
  exclude-uid: [1002]
  exclude-uid-range: ['1002:1003']
  include-android-user: [0]
  include-package: [app]
  exclude-package: [blocked]
  include-mac-address: ['00:11:22:33:44:55']
  exclude-mac-address: ['00:11:22:33:44:66']
  endpoint-independent-nat: true
  udp-timeout: 30
  icmp-timeout: 30
  file-descriptor: 4
  inet4-route-address: ['10.0.0.0/8']
  inet6-route-address: ['fd00::/8']
  inet4-route-exclude-address: ['192.0.2.0/24']
  inet6-route-exclude-address: ['2001:db8::/32']
  recvmsgx: true
  sendmsgx: true
tuic-server:
  enable: true
  listen: '127.0.0.1:443'
  token: [token]
  users: {user: pass}
  certificate: cert
  private-key: key
  congestion-controller: bbr
  max-idle-time: 10
  authentication-timeout: 5
  alpn: [h3]
  max-udp-relay-packet-size: 1200
  cwnd: 10
  bbr-profile: default
ss-config: ss
vmess-config: vmess
tcptun-config: tcp
udptun-config: udp
allow-lan: true
skip-auth-prefixes: ['127.0.0.1/32']
lan-allowed-ips: ['10.0.0.0/8']
lan-disallowed-ips: ['192.0.2.0/24']
bind-address: '*'
mode: rule
log-level: debug
ipv6: true
sniffing: true
tcp-concurrent: true
find-process-mode: strict
interface-name: Ethernet
"#,
        );
        let ConfigChange::Patch { patch, projection } =
            classify_documents(&Mapping::new(), &desired).unwrap()
        else {
            panic!("complete expressible document must patch")
        };
        let Value::Mapping(patch_document) = yaml_serde::to_value(&patch).unwrap() else {
            unreachable!()
        };
        let roots: BTreeSet<&str> = patch_document.keys().filter_map(Value::as_str).collect();
        assert_eq!(roots, PATCH_FIELDS.iter().copied().collect());

        let mut runtime = mapping(
            r#"
port: 0
socks-port: 0
redir-port: 0
tproxy-port: 0
mixed-port: 0
tun: {}
tuic-server: {}
ss-config: ''
vmess-config: ''
tcptun-config: null
udptun-config: null
authentication: null
skip-auth-prefixes: null
lan-allowed-ips: null
lan-disallowed-ips: null
allow-lan: false
bind-address: '*'
inbound-tfo: false
inbound-mptcp: false
mode: rule
unified-delay: false
log-level: info
ipv6: false
interface-name: ''
routing-mark: 0
geox-url: {}
geo-auto-update: false
geo-update-interval: 0
geodata-mode: false
geodata-loader: ''
geosite-matcher: ''
tcp-concurrent: false
find-process-mode: off
sniffing: false
global-ua: ''
etag-support: false
keep-alive-idle: 0
keep-alive-interval: 0
disable-keep-alive: false
"#,
        );
        merge(&mut runtime, &patch_document);
        let runtime: clash_api::RuntimeConfig =
            yaml_serde::from_value(Value::Mapping(runtime)).unwrap();
        assert!(projection.verify(&runtime).unwrap());
        assert_eq!(
            projection.expected.len(),
            leaf_count(&Value::Mapping(patch_document))
        );
    }

    fn merge(target: &mut Mapping, patch: &Mapping) {
        for (key, value) in patch {
            if let (Some(target), Some(patch)) = (
                target.get_mut(key).and_then(Value::as_mapping_mut),
                value.as_mapping(),
            ) {
                merge(target, patch);
            } else {
                target.insert(key.clone(), value.clone());
            }
        }
    }

    fn leaf_count(value: &Value) -> usize {
        value
            .as_mapping()
            .filter(|mapping| !mapping.is_empty())
            .map(|mapping| mapping.values().map(leaf_count).sum())
            .unwrap_or(1)
    }
}
