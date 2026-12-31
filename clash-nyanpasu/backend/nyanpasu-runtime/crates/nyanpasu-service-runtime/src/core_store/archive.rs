use anyhow::{Context, Result, ensure};
use flate2::read::GzDecoder;
use manifest_core::{ArchiveEntry, select_binary};
use nyanpasu_core_metadata::Sha256Hex;
use sha2::{Digest, Sha256};
use std::{
    fs::File,
    io::{self, Read, Write},
};

pub(super) const MAX_BINARY: u64 = 256 * 1024 * 1024;
const MAX_ENTRIES: usize = 4096;

#[derive(Debug, PartialEq)]
pub(super) enum Format {
    Zip,
    TarGz,
    Gzip,
    Raw,
}

impl Format {
    pub(super) fn detect(name: &str) -> Self {
        if name.ends_with(".zip") {
            Self::Zip
        } else if name.ends_with(".tar.gz") {
            Self::TarGz
        } else if name.ends_with(".gz") {
            Self::Gzip
        } else {
            Self::Raw
        }
    }
}

fn selected(name: &str, entries: &[(String, bool)]) -> Result<usize> {
    select_binary(
        name,
        entries.iter().map(|(path, file)| {
            if *file {
                ArchiveEntry::Regular(path)
            } else {
                ArchiveEntry::Other(path)
            }
        }),
    )
    .context("missing, duplicate or special binary")
}

pub(super) fn copy(reader: impl Read, out: &mut File) -> Result<Sha256Hex> {
    let mut sha = Sha256::new();
    let mut reader = reader.take(MAX_BINARY + 1);
    let mut buf = [0; 65536];
    loop {
        let n = reader.read(&mut buf)?;
        if n == 0 {
            break;
        }
        sha.update(&buf[..n]);
        out.write_all(&buf[..n])?;
    }
    let written = MAX_BINARY + 1 - reader.limit();
    ensure!((1..=MAX_BINARY).contains(&written), "invalid binary size");
    Ok(Sha256Hex(sha.finalize().into()))
}

pub(super) fn extract(
    plan: &super::catalog::Plan,
    input: &mut File,
    out: &mut File,
) -> Result<Sha256Hex> {
    let mut directory = Vec::new();
    match plan.format {
        Format::Zip => {
            let name = plan.binary.as_deref().context("missing binary")?;
            let mut archive = zip::ZipArchive::new(input)?;
            ensure!(archive.len() <= MAX_ENTRIES, "too many entries");
            for index in 0..archive.len() {
                let entry = archive.by_index_raw(index)?;
                let regular = entry.is_file()
                    && entry
                        .unix_mode()
                        .is_none_or(|m| matches!(m & 0o170000, 0 | 0o100000));
                directory.push((std::str::from_utf8(entry.name_raw())?.to_owned(), regular));
            }
            copy(archive.by_index(selected(name, &directory)?)?, out)
        }
        Format::TarGz => {
            let name = plan.binary.as_deref().context("missing binary")?;
            let mut digest = None;
            let mut archive = tar::Archive::new(GzDecoder::new(input).take(2 * MAX_BINARY + 1));
            for entry in archive.entries()? {
                ensure!(directory.len() < MAX_ENTRIES, "too many entries");
                let entry = entry?;
                let path = std::str::from_utf8(&entry.path_bytes())?.to_owned();
                let regular = entry.header().entry_type().is_file();
                if path == name && regular {
                    ensure!(out.metadata()?.len() == 0, "duplicate binary");
                    digest = Some(copy(entry, out)?);
                }
                directory.push((path, regular));
            }
            let mut remaining = archive.into_inner();
            io::copy(&mut remaining, &mut io::sink())?;
            ensure!(remaining.limit() > 0, "archive too large");
            selected(name, &directory)?;
            digest.context("missing binary")
        }
        Format::Raw | Format::Gzip => {
            ensure!(plan.binary.is_none(), "unexpected archive selector");
            if plan.format == Format::Gzip {
                copy(GzDecoder::new(input), out)
            } else {
                copy(input, out)
            }
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn links_and_duplicates_never_select() {
        let mut entries = vec![("a".to_owned(), true)];
        assert_eq!(selected("a", &entries).unwrap(), 0);
        entries.push(("a".to_owned(), false));
        assert!(selected("a", &entries).is_err());
        entries[1].1 = true;
        assert!(selected("a", &entries).is_err());
        assert!(selected("../a", &entries).is_err());
    }
}
