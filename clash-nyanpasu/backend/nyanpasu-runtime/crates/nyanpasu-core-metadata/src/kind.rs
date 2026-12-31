use schemars::JsonSchema;
use serde::{Deserialize, Serialize};
use specta::Type;

#[derive(Debug, Clone, Copy, Eq, PartialEq, Hash, Type, JsonSchema, Serialize, Deserialize)]
#[serde(untagged)]
pub enum CoreKind {
    Clash(ClashCoreKind),
    SingBox,
}

#[derive(Debug, Clone, Copy, Eq, PartialEq, Hash, Type, JsonSchema, Serialize, Deserialize)]
#[repr(u8)]
/// Supported Clash core kinds. This is used to gate the launch arguments and api favors.
///
/// For example:
/// for Mihomo, we prefer the unix socket or named pipe for ipc,
/// while for Meow, we use the http api.
#[derive(strum::AsRefStr, strum::Display, strum::EnumProperty)]
#[strum(serialize_all = "kebab-case")]
pub enum ClashCoreKind {
    #[serde(rename = "mihomo")]
    #[strum(props(Banner = "Mihomo Meta ", VersionFlag = "-v"))]
    Mihomo,
    #[serde(rename = "clash-rs")]
    #[strum(serialize = "clash-rs")]
    #[strum(props(Banner = "clash-rs ", VersionFlag = "-V"))]
    ClashRust,
    #[serde(rename = "meow")]
    #[strum(props(Banner = "Meow Meta ", VersionFlag = "-v"))]
    Meow,
}
