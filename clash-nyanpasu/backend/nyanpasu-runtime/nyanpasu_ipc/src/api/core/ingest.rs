//! Binary request framing. The payload is never part of a JSON request.
use nyanpasu_core_metadata::Sha256Hex;
use nyanpasu_utils::core::CoreType;
use serde::{Deserialize, Serialize};
use uuid::Uuid;

pub const INGEST: &str = "/v2/core/ingest";
pub const FINISH: &str = "/v2/core/finish";
pub const CURRENT: &str = "/v2/core/current";
pub const MAX_HEADER: usize = 16 * 1024;
pub const MAX_MANIFEST: u32 = 2 * 1024 * 1024;
pub const MAX_SIGNATURE: u32 = 64 * 1024;
pub const MAX_ARCHIVE_BYTES: u64 = 128 * 1024 * 1024;

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(deny_unknown_fields)]
pub struct IngestHeader {
    pub format: u32,
    pub core_type: CoreType,
    pub source: IngestSource,
    pub manifest_len: u32,
    pub signature_len: u32,
    pub payload_len: u64,
}

impl IngestHeader {
    pub fn valid(&self) -> bool {
        self.format == 1
            && self.manifest_len <= MAX_MANIFEST
            && self.signature_len <= MAX_SIGNATURE
            && self.payload_len <= MAX_ARCHIVE_BYTES
            && match self.source {
                IngestSource::SignedManifest => {
                    self.manifest_len > 0 && self.signature_len > 0 && self.payload_len > 0
                }
                IngestSource::InstallDirectory => {
                    self.manifest_len == 0 && self.signature_len == 0 && self.payload_len == 0
                }
            }
    }
}

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(deny_unknown_fields)]
pub struct FinishReq {
    pub core_type: CoreType,
    pub binary_sha256: Sha256Hex,
    pub transaction: Uuid,
    pub commit: bool,
}

#[derive(Debug, Clone, Serialize, Deserialize)]
pub struct CurrentRes {
    pub current: Option<Record>,
}

#[derive(
    Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize, strum::Display, strum::EnumString,
)]
#[serde(rename_all = "snake_case")]
#[strum(serialize_all = "snake_case")]
pub enum IngestSource {
    SignedManifest,
    InstallDirectory,
}

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(deny_unknown_fields)]
pub struct Record {
    pub core_type: CoreType,
    pub binary_sha256: Sha256Hex,
    pub version: String,
    pub anchor: IngestSource,
}

#[derive(Debug, Clone, Serialize, Deserialize)]
pub struct Ticket {
    pub transaction: Uuid,
    pub record: Record,
}
