use super::{CoreIdentity, CoreType, Sha256Hex, Slot, Store, Uuid};
use anyhow::{Context, Result, ensure};
use nyanpasu_core_metadata::CoreErrorKind;
use semver::Version;
use serde::Deserialize;
use sha2::{Digest, Sha256};
use std::{collections::BTreeMap, fmt, io};

const SNAPSHOT: &[u8] = include_bytes!("../../../../core-compat.json");

#[derive(Deserialize)]
#[serde(try_from = "PolicyDocument")]
struct Policy {
    slots: BTreeMap<String, Rule>,
}

#[derive(Deserialize)]
struct PolicyDocument {
    schema: u32,
    slots: BTreeMap<String, Rule>,
}

#[derive(Deserialize)]
#[serde(tag = "kind", rename_all = "snake_case")]
enum Rule {
    Stable {
        min: Version,
        max_exclusive: Version,
    },
    Exact {
        builds: Vec<String>,
    },
    Unsupported,
}

impl TryFrom<PolicyDocument> for Policy {
    type Error = anyhow::Error;

    fn try_from(document: PolicyDocument) -> Result<Self> {
        ensure!(document.schema == 1, "invalid policy schema");
        for core in CoreType::get_supported_cores() {
            let slot = Slot::new(core)?;
            let rule = document
                .slots
                .get(core.as_ref())
                .context("missing policy rule")?;
            let valid = match rule {
                Rule::Stable { min, max_exclusive } => {
                    !slot.alpha
                        && min.pre.is_empty()
                        && max_exclusive.pre.is_empty()
                        && min.cmp_precedence(max_exclusive).is_lt()
                }
                Rule::Exact { builds } => {
                    slot.alpha
                        && builds.iter().all(|build| {
                            CoreIdentity::from_tag(slot.kind, true, build)
                                .is_some_and(|id| id.version() == build)
                        })
                }
                Rule::Unsupported => true,
            };
            ensure!(valid, "invalid policy rule for {}", core.as_ref());
        }
        Ok(Self {
            slots: document.slots,
        })
    }
}

pub(crate) fn digest() -> Sha256Hex {
    Sha256Hex(Sha256::digest(SNAPSHOT).into())
}

impl Rule {
    fn check(&self, identity: &CoreIdentity) -> Result<()> {
        match self {
            Self::Stable { min, max_exclusive } => {
                let version = Version::parse(identity.version())?;
                ensure!(version.cmp_precedence(min).is_ge(), CoreErrorKind::TooOld);
                ensure!(
                    version.cmp_precedence(max_exclusive).is_lt(),
                    CoreErrorKind::TooNew
                );
            }
            Self::Exact { builds } => {
                ensure!(
                    builds.iter().any(|build| build == identity.version()),
                    CoreErrorKind::UnknownBuild
                );
            }
            Self::Unsupported => anyhow::bail!(CoreErrorKind::UnsupportedSlot),
        }
        Ok(())
    }
}

pub(super) fn check(core: &CoreType, identity: &CoreIdentity) -> Result<()> {
    let policy: Policy = serde_json::from_slice(SNAPSHOT)?;
    policy
        .slots
        .get(core.as_ref())
        .context(CoreErrorKind::UnsupportedSlot)?
        .check(identity)
}

pub(crate) struct Binding {
    pub store: Store,
    pub core: CoreType,
    pub hash: Sha256Hex,
    pub transaction: Option<Uuid>,
}

impl fmt::Debug for Binding {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.debug_struct("Binding")
            .field("core", &self.core)
            .field("hash", &self.hash)
            .finish_non_exhaustive()
    }
}

impl nyanpasu_core_manager::spec::ExecutionGuard for Binding {
    fn acquire(&self, path: &camino::Utf8Path) -> io::Result<Box<dyn Send + Sync>> {
        let (_, locked) = self
            .store
            .resolve(&self.core, self.hash, self.transaction)
            .map_err(io::Error::other)?;
        if locked.path != path.as_std_path() {
            return Err(io::Error::other("core path changed"));
        }
        Ok(Box::new(locked))
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn policy_covers_each_slot_and_enforces_boundaries() {
        let policy: Policy = serde_json::from_slice(SNAPSHOT).unwrap();
        for core in CoreType::get_supported_cores() {
            let slot = Slot::new(core).unwrap();
            let rule = &policy.slots[core.as_ref()];
            if let Rule::Stable { min, max_exclusive } = rule {
                assert!(!slot.alpha);
                let identity =
                    |v: &Version| CoreIdentity::from_tag(slot.kind, false, &v.to_string()).unwrap();
                check(core, &identity(min)).unwrap();
                assert!(check(core, &identity(max_exclusive)).is_err());
            } else {
                assert!(slot.alpha);
                assert!(matches!(rule, Rule::Exact { .. }));
            }
        }
    }
    #[test]
    fn decoding_checks_every_slot_before_any_lookup() {
        use serde_json::json;
        let snapshot = || serde_json::from_slice::<serde_json::Value>(SNAPSHOT).unwrap();
        let mut missing = snapshot();
        missing["slots"].as_object_mut().unwrap().remove("meow");
        assert!(serde_json::from_value::<Policy>(missing).is_err());
        for (key, invalid) in [
            ("meow", json!({"kind":"exact","builds":[]})),
            (
                "meow-alpha",
                json!({"kind":"stable","min":"0.1.0","max_exclusive":"1.0.0"}),
            ),
            (
                "mihomo",
                json!({"kind":"stable","min":"1.0.0-a","max_exclusive":"2.0.0"}),
            ),
            (
                "mihomo",
                json!({"kind":"stable","min":"1.0.0+a","max_exclusive":"1.0.0+b"}),
            ),
            (
                "clash-rs-alpha",
                json!({"kind":"exact","builds":["0.1.2-alpha+sha.ABCDEF0"]}),
            ),
            (
                "clash-rs-alpha",
                json!({"kind":"exact","builds":[format!("0.1.2-alpha+sha.{}", "a".repeat(41))]}),
            ),
        ] {
            let mut doc = snapshot();
            doc["slots"][key] = invalid;
            assert!(serde_json::from_value::<Policy>(doc).is_err());
        }

        let mut doc = snapshot();
        doc["slots"]["meow"] = json!({"kind":"unsupported"});
        let policy: Policy = serde_json::from_value(doc).unwrap();
        let id = CoreIdentity::from_tag(
            nyanpasu_core_metadata::ClashCoreKind::Meow,
            false,
            "0.1.0+build",
        )
        .unwrap();
        assert_eq!(
            policy.slots["meow"].check(&id).unwrap_err().downcast_ref(),
            Some(&CoreErrorKind::UnsupportedSlot)
        );
    }

    #[test]
    fn transition_snapshot_rejects_unknown_builds() {
        use nyanpasu_utils::core::ClashCoreType;
        let core = CoreType::Clash(ClashCoreType::MihomoAlpha);
        let identity =
            CoreIdentity::from_tag(Slot::new(&core).unwrap().kind, true, "alpha-1234567").unwrap();
        assert_eq!(
            check(&core, &identity).unwrap_err().downcast_ref(),
            Some(&CoreErrorKind::UnknownBuild)
        );
    }

    #[test]
    fn exact_builds_do_not_match_prefixes() {
        let slot = Slot {
            kind: nyanpasu_core_metadata::ClashCoreKind::Meow,
            alpha: true,
        };
        let rule = Rule::Exact {
            builds: vec!["alpha-12345678".into()],
        };
        let id = |v| CoreIdentity::from_tag(slot.kind, true, v).unwrap();
        rule.check(&id("alpha-12345678")).unwrap();
        assert!(rule.check(&id("alpha-1234567")).is_err());
    }
}
