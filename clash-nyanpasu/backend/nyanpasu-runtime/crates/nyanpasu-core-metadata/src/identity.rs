use std::{fmt, str::FromStr};

use semver::Version;
use serde::{Deserialize, Serialize};

use crate::ClashCoreKind;

/// The digest of the executable, independent of its packaging.
#[derive(Debug, Clone, Copy, Eq, PartialEq, Hash, Serialize, Deserialize)]
#[serde(try_from = "String", into = "String")]
#[derive(specta::Type)]
#[specta(transparent)]
pub struct Sha256Hex(#[specta(type=String)] pub [u8; 32]);

impl FromStr for Sha256Hex {
    type Err = &'static str;

    fn from_str(value: &str) -> Result<Self, Self::Err> {
        let mut bytes = [0; 32];
        if value.len() != 64
            || value.bytes().any(|b| b.is_ascii_uppercase())
            || hex::decode_to_slice(value, &mut bytes).is_err()
        {
            return Err("expected 64 lowercase hexadecimal digits");
        }
        Ok(Self(bytes))
    }
}

impl TryFrom<String> for Sha256Hex {
    type Error = &'static str;
    fn try_from(value: String) -> Result<Self, Self::Error> {
        value.parse()
    }
}

impl From<Sha256Hex> for String {
    fn from(value: Sha256Hex) -> Self {
        hex::encode(value.0)
    }
}

impl fmt::Display for Sha256Hex {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(&String::from(*self))
    }
}

/// Normalized catalog identity. Meow reports the base version in its banner
/// but its rolling release tag contains only the complete commit field.
#[derive(Debug, Clone, PartialEq, Eq, Serialize)]
#[serde(transparent)]
pub struct CoreIdentity(String);

impl CoreIdentity {
    pub fn from_banner(kind: ClashCoreKind, alpha: bool, banner: &str) -> Option<Self> {
        use strum::EnumProperty;
        let mut words = banner.lines().next()?.split_whitespace();
        for word in kind.get_str("Banner")?.split_whitespace() {
            if words.next()? != word {
                return None;
            }
        }
        let token = words.next()?;
        if alpha && kind == ClashCoreKind::Meow {
            let version = Version::parse(token).ok()?;
            if version.pre.as_str() != "alpha" {
                return None;
            }
            return Self::from_tag(kind, true, &format!("alpha-{}", version.build));
        }
        Self::from_tag(kind, alpha, token)
    }

    pub fn from_tag(kind: ClashCoreKind, alpha: bool, tag: &str) -> Option<Self> {
        if !alpha {
            let version = Version::parse(tag.strip_prefix('v').unwrap_or(tag)).ok()?;
            if !version.pre.is_empty() {
                return None;
            }
            return Some(Self(version.to_string()));
        }
        let version;
        let commit = if kind == ClashCoreKind::ClashRust {
            version = Version::parse(tag).ok()?;
            if version.pre.as_str() != "alpha" {
                return None;
            }
            version.build.as_str().strip_prefix("sha.")?
        } else {
            tag.strip_prefix("alpha-")?
        };
        ((7..=40).contains(&commit.len()) && commit.bytes().all(|b| b.is_ascii_hexdigit()))
            .then(|| Self(tag.to_ascii_lowercase()))
    }

    pub fn version(&self) -> &str {
        &self.0
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn digest_has_one_wire_spelling() {
        let hash = Sha256Hex([0xab; 32]);
        let json = serde_json::to_string(&hash).unwrap();
        assert_eq!(json, format!("\"{}\"", "ab".repeat(32)));
        assert_eq!(serde_json::from_str::<Sha256Hex>(&json).unwrap(), hash);
        for bad in [
            "A".repeat(64),
            "a".repeat(63),
            "0".repeat(65),
            "g".repeat(64),
        ] {
            assert!(serde_json::from_value::<Sha256Hex>(bad.into()).is_err());
        }
    }

    #[test]
    fn identity_preserves_build_and_checks_the_entire_commit() {
        use ClashCoreKind::*;
        assert_eq!(
            CoreIdentity::from_banner(Mihomo, false, "Mihomo Meta v1.2.3+Build.1")
                .unwrap()
                .version(),
            "1.2.3+Build.1"
        );
        assert!(CoreIdentity::from_banner(Mihomo, false, "Mihomo Meta\n1.2.3").is_none());
        for (kind, prefix) in [
            (ClashRust, "0.1.0-alpha+sha."),
            (Meow, "alpha-"),
            (Mihomo, "alpha-"),
        ] {
            for len in [6, 7, 40, 41] {
                let tag = format!("{prefix}{}", "A".repeat(len));
                assert_eq!(
                    CoreIdentity::from_tag(kind, true, &tag).map(|id| id.0),
                    matches!(len, 7 | 40).then(|| tag.to_lowercase())
                );
            }
        }
        for tag in [
            "v0.1.0-alpha+sha.1234567",
            "01.1.0-alpha+sha.1234567",
            "0.1.0-alpha+sha.1234567.x",
        ] {
            assert!(CoreIdentity::from_tag(ClashRust, true, tag).is_none());
        }
    }

    #[test]
    fn identities_are_slot_specific() {
        use ClashCoreKind::*;
        for (kind, alpha, banner, tag) in [
            (Mihomo, false, "Mihomo Meta v1.19.33 linux", "1.19.33"),
            (Meow, false, "Meow Meta 0.26.1", "v0.26.1"),
            (ClashRust, false, "clash-rs 0.10.10", "v0.10.10"),
            (
                Mihomo,
                true,
                "Mihomo Meta alpha-3f27ef3 windows",
                "alpha-3f27ef3",
            ),
            (
                Meow,
                true,
                "Meow Meta 0.26.1-alpha+33ec533",
                "alpha-33ec533",
            ),
            (
                ClashRust,
                true,
                "clash-rs 0.10.10-alpha+sha.02b7ee8",
                "0.10.10-alpha+sha.02b7ee8",
            ),
        ] {
            let observed = CoreIdentity::from_banner(kind, alpha, banner).unwrap();
            assert_eq!(observed, CoreIdentity::from_tag(kind, alpha, tag).unwrap());
            assert!(CoreIdentity::from_banner(kind, !alpha, banner).is_none());
            assert!(CoreIdentity::from_banner(kind, alpha, &format!("other {banner}")).is_none());
            assert_ne!(
                Some(observed),
                CoreIdentity::from_tag(kind, alpha, &format!("{tag}1"))
            );
        }
    }
}
