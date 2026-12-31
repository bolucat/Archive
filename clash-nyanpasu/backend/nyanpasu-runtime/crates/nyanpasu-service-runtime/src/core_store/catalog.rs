use anyhow::{Context, Result, bail, ensure};
use manifest_core::{
    ChecksumKind, DownloadOptions, ValidatedManifest, VariantSelection, plan_download,
    plan_version, select_variant, validate_manifest,
};
use manifest_metadata::SupportedPlatform;
use manifest_signature::{PublicKey, Signature, SignatureAlgorithm::Minisign, verify_sign};
use nyanpasu_core_metadata::CoreIdentity;
use sha2::{Digest, Sha256, Sha512};
use std::{
    fs::File,
    io::{Read, Seek},
};

use super::Slot;

const KEYS: [&str; 2] = [
    "RWRpTDpZxFsSKrJTgCF8gZvNYBlZ0OzfJUF56iKpmyc/p3Mhu2UHqytn",
    "RWTy4Atu5KrHYFgD2rmmk+8CCUAsFdy9ffYnflSEit9jxn9BaED8IYzC",
];

fn verify(raw: &[u8], signature: &[u8]) -> Result<ValidatedManifest> {
    let keys = KEYS
        .iter()
        .map(|key| PublicKey::parse(Minisign, key))
        .collect::<Result<Vec<_>, _>>()?;
    let signature = Signature::parse(Minisign, std::str::from_utf8(signature)?)?;
    verify_sign(&keys, raw, &signature)?;
    Ok(validate_manifest(serde_json::from_slice(raw)?)?)
}

fn platform() -> Result<SupportedPlatform> {
    use SupportedPlatform::*;
    Ok(match (std::env::consts::OS, std::env::consts::ARCH) {
        ("windows", "x86_64") => WindowsX86_64,
        ("windows", "aarch64") => WindowsArm64,
        ("linux", "x86_64") => LinuxAmd64,
        ("linux", "aarch64") => LinuxAarch64,
        ("macos", "x86_64") => DarwinX64,
        ("macos", "aarch64") => DarwinArm64,
        _ => bail!("unsupported service platform"),
    })
}

#[derive(Debug, PartialEq)]
pub(super) struct Plan {
    pub identity: CoreIdentity,
    pub format: super::archive::Format,
    pub binary: Option<String>,
}

pub(super) fn match_payload(
    slot: Slot,
    raw: &[u8],
    signature: &[u8],
    file: &mut File,
) -> Result<Plan> {
    let manifest = verify(raw, signature)?;
    let mut small = Sha256::new();
    let mut large = Sha512::new();
    let mut buf = [0; 65536];
    file.rewind()?;
    loop {
        let n = file.read(&mut buf)?;
        if n == 0 {
            break;
        }
        small.update(&buf[..n]);
        large.update(&buf[..n]);
    }
    file.rewind()?;
    let digests = [
        format!("sha256:{}", hex::encode(small.finalize())),
        format!("sha512:{}", hex::encode(large.finalize())),
    ];
    find(&manifest, slot, platform()?, &digests)
}

fn find(
    manifest: &ValidatedManifest,
    slot: Slot,
    target: SupportedPlatform,
    digests: &[String],
) -> Result<Plan> {
    let id = slot.kind.to_string().replace('-', "_");
    let resource = manifest
        .manifest()
        .resources
        .get(&id)
        .context("missing resource")?;
    ensure!(resource.category == "core", "wrong category");
    let channel = if slot.alpha {
        "channel:alpha"
    } else {
        "channel:stable"
    };
    let mut found = None;
    for variant in &resource.variants {
        if !variant.artifacts.contains_key(&target)
            || !variant
                .tags
                .iter()
                .filter(|tag| tag.id.starts_with("channel:"))
                .map(|tag| tag.id.as_str())
                .eq([channel])
        {
            continue;
        }
        let selected = select_variant(
            manifest,
            &id,
            target,
            VariantSelection {
                id: Some(&variant.id),
                tags: None,
            },
        )?;
        let versions = plan_version(&selected, Default::default(), &Default::default())?;
        if versions.remote().is_some() {
            continue;
        }
        for release in versions.releases() {
            let Some(checksum) = &release.checksum else {
                continue;
            };
            if !digests.contains(&checksum.to_string()) {
                continue;
            }
            let download = plan_download(
                &selected,
                DownloadOptions {
                    version: Some(&release.version),
                    ..Default::default()
                },
                &Default::default(),
            )?;
            let resolved = download.checksum().context("missing digest")?;
            ensure!(
                resolved.kind() == ChecksumKind::Authoritative && resolved.checksum() == checksum,
                "non-authoritative digest"
            );
            let plan = Plan {
                identity: CoreIdentity::from_tag(slot.kind, slot.alpha, download.version())
                    .context("invalid version")?,
                format: super::archive::Format::detect(download.artifact()),
                binary: download.binary().map(str::to_owned),
            };
            ensure!(
                found.as_ref().is_none_or(|old| old == &plan),
                "ambiguous archive"
            );
            found = Some(plan);
        }
    }
    found.context("no signed static release for payload")
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn production_signature_and_static_history() {
        let raw = include_bytes!("fixtures/resources.json");
        let sig = include_bytes!("fixtures/resources.json.minisig");
        // Shared with the app. Signatures cover the original bytes, including line endings.
        assert_eq!(
            hex::encode(Sha256::digest(format!("{}\n", KEYS.join("\n")))),
            "2e9ae76c2d68aac2a34d1129f9a4c87df3d88afad142a0d39e678e861ab2e1f5"
        );
        assert_eq!(
            hex::encode(Sha256::digest(raw)),
            "74ee7c83b3c8b01f9ec1973ab005b64291e21f6982c8a1c9af2cf2f2d18903f6"
        );
        assert_eq!(
            hex::encode(Sha256::digest(sig)),
            "8bb2c8bb2792a88dc7052679be0e11ae3a3293fdd157ed2464cd21371603dfc0"
        );
        let manifest = verify(raw, sig).unwrap();
        assert!(verify(&raw[1..], sig).is_err());
        let mut slot = Slot::new(&nyanpasu_utils::core::CoreType::Clash(
            nyanpasu_utils::core::ClashCoreType::Mihomo,
        ))
        .unwrap();
        let target = SupportedPlatform::WindowsX86_64;
        let selected = select_variant(
            &manifest,
            "mihomo",
            target,
            VariantSelection {
                id: None,
                tags: Some(&["channel:stable".into()]),
            },
        )
        .unwrap();
        let versions = plan_version(&selected, Default::default(), &Default::default()).unwrap();
        let digest = versions.releases()[1]
            .checksum
            .as_ref()
            .unwrap()
            .to_string();
        let digests = [digest];
        assert!(
            find(&manifest, slot, target, &digests)
                .unwrap()
                .binary
                .is_some()
        );
        slot.alpha = true;
        assert!(find(&manifest, slot, target, &digests).is_err());
    }
}
