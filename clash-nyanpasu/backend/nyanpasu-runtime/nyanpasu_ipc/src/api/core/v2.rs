//! The v2 control-plane wire: submit / operation query / status.
//!
//! Deliberate absences:
//!
//! - No shutdown command: the daemon's own lifecycle belongs to the OS
//!   service layer, never to the core wire.
//! - No caller paths: the caller ships the config *bytes*; the daemon
//!   materializes them itself (design §16.2).
//! - Advisory checks use the separate `/core/check` endpoint.

use std::borrow::Cow;

use serde::{Deserialize, Serialize};

use crate::api::{
    R,
    status::{ConfigRevisionInfo, RevisionIdInfo},
};

pub const CORE_V2_SUBMIT_ENDPOINT: &str = "/v2/core/submit";
pub const CORE_V2_OPERATION_ENDPOINT: &str = "/v2/core/operation";
pub const CORE_V2_STATUS_ENDPOINT: &str = "/v2/core/status";
pub const CORE_V2_API_CONNECTION_ENDPOINT: &str = "/v2/core/api-connection";

/// Private local-IPC response. Never forward this credential-bearing object to
/// status events or the UI. The service socket's ACL is the authorization gate.
#[derive(Clone, PartialEq, Serialize, Deserialize)]
pub struct CoreApiConnection {
    pub instance_id: String,
    pub controller: crate::api::status::CoreControllerInfo,
    pub secret: Option<String>,
}

impl std::fmt::Debug for CoreApiConnection {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("CoreApiConnection")
            .field("instance_id", &self.instance_id)
            .finish_non_exhaustive()
    }
}

/// Per-request controller settings; omission is reserved for older clients.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct LocalIpcSettingsInfo {
    pub policy: LocalIpcPolicyInfo,
    pub keep_http_controller: bool,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
#[serde(rename_all = "snake_case")]
pub enum LocalIpcPolicyInfo {
    Force,
    Prefer,
    Disable,
}

pub const CORE_V2_EFFECTIVE_CONFIG_ENDPOINT: &str = "/v2/core/effective-config";

/// Private on-demand response, never a status broadcast.
#[derive(Clone, PartialEq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct CoreEffectiveConfig {
    pub instance_id: String,
    pub revision: ConfigRevisionInfo,
    pub config: String,
}

impl std::fmt::Debug for CoreEffectiveConfig {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("CoreEffectiveConfig")
            .field("instance_id", &self.instance_id)
            .field("revision", &self.revision)
            .finish_non_exhaustive()
    }
}

/// Submit one mutating operation. The reply is the operation's registry
/// snapshot at admission time — usually `queued` — not its result; poll or
/// long-poll [`CoreOperationReq`] for that.
#[derive(Debug, Serialize, Deserialize, Clone)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct CoreSubmitReq<'n> {
    /// Lowercase hex in 16-8-8 format: the idempotency identity. The same id
    /// with the same payload attaches to the original operation; the same id
    /// with a different payload fails with `error_kind =
    /// "operation_conflict"`.
    pub operation_id: Cow<'n, str>,
    pub command: CoreCommandInfo<'n>,
}

#[derive(Debug, Serialize, Deserialize, Clone)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
#[serde(tag = "type", rename_all = "snake_case")]
pub enum CoreCommandInfo<'n> {
    /// The single mutating convergence command: make the runtime match this
    /// core + config. Start, patch, reload, restart, and switch are derived
    /// inside the transaction, never chosen by the caller — and the config
    /// check runs inside it too (a rejection is a clean abort with
    /// `error_kind = "invalid_config"` or `"config_check_failed"`).
    Reconcile {
        #[serde(default, skip_serializing_if = "Option::is_none")]
        local_ipc: Option<LocalIpcSettingsInfo>,
        core_type: Cow<'n, nyanpasu_utils::core::CoreType>,
        binary_sha256: nyanpasu_core_metadata::Sha256Hex,
        /// The full config document, as text. Never a path.
        config: Cow<'n, str>,
        /// FNV-1a hex digest of `config` as the caller computed it; verified
        /// on receipt when present.
        #[serde(default, skip_serializing_if = "Option::is_none")]
        expected_digest: Option<Cow<'n, str>>,
        /// Compare-and-swap token: the revision the caller believes is
        /// applied. `None` reconciles unconditionally; a mismatch changes
        /// nothing and fails with `error_kind = "revision_conflict"`.
        #[serde(default, skip_serializing_if = "Option::is_none")]
        expected_applied: Option<RevisionIdInfo>,
    },
    Stop,
    Recover,
}

/// Query one operation, optionally long-polling for its terminal state.
#[derive(Debug, Serialize, Deserialize, Clone)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct CoreOperationReq<'n> {
    pub operation_id: Cow<'n, str>,
    /// Long-poll bound in milliseconds: the reply returns the moment the
    /// operation reaches a terminal state, or with its current state when the
    /// bound (server-clamped) elapses.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub wait_ms: Option<u64>,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
#[serde(rename_all = "snake_case")]
pub enum OperationPhase {
    Queued,
    Running,
    Succeeded,
    Failed,
}

/// How a reconcile transaction carried the change. `RolledBack` is a
/// *successfully completed* transaction whose desired config did not take
/// effect; `revision` is then the one actually running.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
#[serde(rename_all = "snake_case")]
pub enum ReconcileOutcomeKind {
    /// Nothing was running; the desired runtime was started cold.
    Started,
    Noop,
    Patched,
    Reloaded,
    Restarted,
    Switched,
    RolledBack,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct ReconcileOutcomeInfo {
    pub outcome: ReconcileOutcomeKind,
    /// The revision the core is running now.
    pub revision: ConfigRevisionInfo,
    /// Durability or degradation warnings the transaction survived.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub warning: Option<String>,
    /// Why the desired config was rejected; set only for `RolledBack`.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub failed_apply: Option<String>,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
#[serde(tag = "type", rename_all = "snake_case")]
pub enum OperationOutputInfo {
    Reconciled(ReconcileOutcomeInfo),
    Stopped,
    Recovered,
    /// Never produced through this wire (there is no shutdown command); kept
    /// so a locally submitted shutdown observed through the registry decodes.
    ShutDown,
}

#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct OperationErrorInfo {
    /// The wire spelling of the [`CoreErrorKind`](crate::api::CoreErrorKind)
    /// classification, absent when the failure is unclassified — never
    /// guessed.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub kind: Option<Cow<'static, str>>,
    pub message: String,
    /// Whether resubmitting the same envelope can plausibly succeed.
    pub retryable: bool,
}

/// One operation as the registry sees it.
#[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
#[cfg_attr(feature = "specta", derive(specta::Type))]
pub struct OperationInfo {
    pub id: String,
    pub phase: OperationPhase,
    /// Present exactly when `phase == succeeded`.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub output: Option<OperationOutputInfo>,
    /// Present exactly when `phase == failed`.
    #[serde(default, skip_serializing_if = "Option::is_none")]
    pub error: Option<OperationErrorInfo>,
}

pub type CoreSubmitRes<'a> = R<'a, OperationInfo>;
pub type CoreOperationRes<'a> = R<'a, OperationInfo>;

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn a_reconcile_submit_roundtrips_with_every_optional_present() {
        let request = CoreSubmitReq {
            operation_id: Cow::Borrowed("00112233445566778899aabbccddeeff"),
            command: CoreCommandInfo::Reconcile {
                binary_sha256: nyanpasu_core_metadata::Sha256Hex([0xab; 32]),
                local_ipc: None,
                core_type: Cow::Owned(nyanpasu_utils::core::CoreType::Clash(
                    nyanpasu_utils::core::ClashCoreType::Mihomo,
                )),
                config: Cow::Borrowed("external-controller: 127.0.0.1:9090\n"),
                expected_digest: Some(Cow::Borrowed("cbf29ce484222325")),
                expected_applied: Some(RevisionIdInfo {
                    epoch: 3,
                    generation: 7,
                    effective_hash: "fedcba9876543210".into(),
                }),
            },
        };
        let encoded = serde_json::to_string(&request).unwrap();
        assert!(encoded.contains("\"type\":\"reconcile\""));
        let decoded: CoreSubmitReq<'_> = serde_json::from_str(&encoded).unwrap();
        assert_eq!(decoded.operation_id, request.operation_id);
        assert!(matches!(decoded.command, CoreCommandInfo::Reconcile { .. }));
    }

    #[test]
    fn checks_and_reconciles_require_a_canonical_hash() {
        for digest in [
            None,
            Some("A".repeat(64)),
            Some("f".repeat(63)),
            Some("f".repeat(64)),
        ] {
            let mut check =
                serde_json::json!({"core_type":{"clash":"mihomo"},"config_file":"cfg.yaml"});
            let mut command = serde_json::json!({"type":"reconcile","core_type":{"clash":"mihomo"},"config":"mixed-port: 7890"});
            if let Some(hash) = &digest {
                check["binary_sha256"] = hash.clone().into();
                command["binary_sha256"] = hash.clone().into();
            }
            let valid = digest == Some("f".repeat(64));
            assert_eq!(
                serde_json::from_value::<crate::api::core::check::CoreCheckReq>(check).is_ok(),
                valid
            );
            assert_eq!(
                serde_json::from_value::<CoreCommandInfo>(command).is_ok(),
                valid
            );
        }
    }

    #[test]
    fn bare_commands_and_optionals_stay_off_the_wire() {
        let request = CoreSubmitReq {
            operation_id: Cow::Borrowed("00112233445566778899aabbccddeeff"),
            command: CoreCommandInfo::Stop,
        };
        let encoded = serde_json::to_string(&request).unwrap();
        assert!(encoded.contains("\"type\":\"stop\""));
        assert!(!encoded.contains("expected_digest"));

        let query = CoreOperationReq {
            operation_id: Cow::Borrowed("00112233445566778899aabbccddeeff"),
            wait_ms: None,
        };
        assert!(!serde_json::to_string(&query).unwrap().contains("wait_ms"));
    }

    #[test]
    fn operation_info_roundtrips_in_both_terminal_shapes() {
        let succeeded = OperationInfo {
            id: "00112233445566778899aabbccddeeff".into(),
            phase: OperationPhase::Succeeded,
            output: Some(OperationOutputInfo::Reconciled(ReconcileOutcomeInfo {
                outcome: ReconcileOutcomeKind::Started,
                revision: ConfigRevisionInfo {
                    epoch: 1,
                    generation: 1,
                    source_hash: "0123456789abcdef".into(),
                    effective_hash: "fedcba9876543210".into(),
                },
                warning: None,
                failed_apply: None,
            })),
            error: None,
        };
        let encoded = serde_json::to_string(&succeeded).unwrap();
        assert!(encoded.contains("\"outcome\":\"started\""));
        assert_eq!(
            serde_json::from_str::<OperationInfo>(&encoded).unwrap(),
            succeeded
        );

        let failed = OperationInfo {
            id: "00112233445566778899aabbccddeeff".into(),
            phase: OperationPhase::Failed,
            output: None,
            error: Some(OperationErrorInfo {
                kind: Some(Cow::Borrowed("quarantined")),
                message: "manager is quarantined".into(),
                retryable: false,
            }),
        };
        let encoded = serde_json::to_string(&failed).unwrap();
        assert_eq!(
            serde_json::from_str::<OperationInfo>(&encoded).unwrap(),
            failed
        );
    }
}

#[cfg(test)]
mod api_connection_tests {
    use super::*;

    #[test]
    fn credentials_roundtrip_but_debug_is_redacted() {
        let binding = CoreApiConnection {
            instance_id: "opaque-process-id".into(),
            controller: crate::api::status::CoreControllerInfo::Http(
                "http://localhost:9090/".into(),
            ),
            secret: Some("private-controller-secret".into()),
        };
        let json = serde_json::to_string(&binding).unwrap();
        assert_eq!(
            serde_json::from_str::<CoreApiConnection>(&json).unwrap(),
            binding
        );
        assert!(!format!("{binding:?}").contains("private-controller-secret"));
    }
}
