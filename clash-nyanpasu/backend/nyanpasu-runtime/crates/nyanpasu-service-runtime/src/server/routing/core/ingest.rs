use crate::{core_store::join_error, server::routing::AppState};
use anyhow::{Result, ensure};
use axum::{Json, body::Body, extract::State, http::StatusCode};
use futures_util::TryStreamExt;
use nyanpasu_core_metadata::CoreErrorKind;
use nyanpasu_ipc::api::{R, RBuilder, core::ingest::*};
use nyanpasu_utils::core::CoreType;
use std::{io, time::Duration};
use tokio::{
    io::{AsyncRead, AsyncReadExt, AsyncWriteExt},
    time::timeout,
};
use tokio_util::io::StreamReader;

const IDLE: Duration = Duration::from_secs(10);
const TOTAL: Duration = Duration::from_secs(110);

struct Upload {
    header: IngestHeader,
    manifest: Vec<u8>,
    signature: Vec<u8>,
    payload: std::fs::File,
}

async fn exact(reader: &mut (impl AsyncRead + Unpin), mut buf: &mut [u8]) -> Result<()> {
    while !buf.is_empty() {
        let n = timeout(IDLE, reader.read(buf)).await??;
        ensure!(n > 0, "short ingest");
        buf = &mut buf[n..];
    }
    Ok(())
}

async fn receive(mut reader: impl AsyncRead + Unpin) -> Result<Upload> {
    let mut prefix = [0; 4];
    exact(&mut reader, &mut prefix).await?;
    let size = u32::from_be_bytes(prefix) as usize;
    ensure!((1..=MAX_HEADER).contains(&size), "invalid header size");
    let mut control = vec![0; size];
    exact(&mut reader, &mut control).await?;
    let header: IngestHeader = serde_json::from_slice(&control)?;
    ensure!(header.valid(), "invalid ingest header");
    let mut manifest = vec![0; header.manifest_len as usize];
    let mut signature = vec![0; header.signature_len as usize];
    exact(&mut reader, &mut manifest).await?;
    exact(&mut reader, &mut signature).await?;
    let mut file = tokio::fs::File::from_std(tempfile::tempfile()?);
    let mut buffer = vec![0; 65536];
    let mut remaining = header.payload_len;
    while remaining > 0 {
        let size = remaining.min(buffer.len() as u64) as usize;
        exact(&mut reader, &mut buffer[..size]).await?;
        file.write_all(&buffer[..size]).await?;
        remaining -= size as u64;
    }
    ensure!(
        timeout(IDLE, reader.read(&mut prefix)).await?? == 0,
        "trailing data"
    );
    file.flush().await?;
    tokio::io::AsyncSeekExt::rewind(&mut file).await?;
    Ok(Upload {
        header,
        manifest,
        signature,
        payload: file.into_std().await,
    })
}

type Reply<T> = (StatusCode, Json<R<'static, T>>);
fn reply<T: serde::Serialize + serde::de::DeserializeOwned + std::fmt::Debug>(
    result: Result<T>,
) -> Reply<T> {
    match result {
        Ok(value) => (StatusCode::OK, Json(RBuilder::success(value))),
        Err(error) => {
            tracing::warn!(%error,"private core operation rejected");
            let kind = error
                .downcast_ref()
                .copied()
                .unwrap_or(CoreErrorKind::IngestRejected);
            (
                if kind == CoreErrorKind::Busy {
                    StatusCode::TOO_MANY_REQUESTS
                } else {
                    StatusCode::BAD_REQUEST
                },
                Json(RBuilder::other_error_with_kind(
                    "core store rejected request".into(),
                    Some(kind),
                    Some(kind.default_retryable()),
                )),
            )
        }
    }
}

pub async fn ingest(State(state): State<AppState>, body: Body) -> Reply<Ticket> {
    let Ok(_permit) = state.store.uploads.try_acquire() else {
        return reply(Err(CoreErrorKind::Busy.into()));
    };
    let result = timeout(TOTAL, async {
        let upload = receive(StreamReader::new(
            body.into_data_stream().map_err(io::Error::other),
        ))
        .await?;
        state
            .store
            .ingest(
                upload.header.core_type,
                upload.header.source,
                upload.manifest,
                upload.signature,
                upload.payload,
            )
            .await
    })
    .await;
    match result {
        Ok(result) => reply(result),
        Err(_) => (
            StatusCode::REQUEST_TIMEOUT,
            Json(RBuilder::other_error("ingest timeout".into())),
        ),
    }
}

pub async fn finish(State(state): State<AppState>, Json(req): Json<FinishReq>) -> Reply<bool> {
    reply(
        tokio::task::spawn_blocking(move || {
            state
                .store
                .finish(
                    &req.core_type,
                    req.binary_sha256,
                    req.transaction,
                    req.commit,
                )
                .map(|_| true)
        })
        .await
        .unwrap_or_else(|err| Err(join_error(err))),
    )
}

pub async fn current(
    State(state): State<AppState>,
    Json(core): Json<CoreType>,
) -> Reply<CurrentRes> {
    reply(
        tokio::task::spawn_blocking(move || {
            state
                .store
                .current(&core)
                .map(|current| CurrentRes { current })
        })
        .await
        .unwrap_or_else(|err| Err(join_error(err))),
    )
}

#[cfg(test)]
mod tests {
    use super::*;
    fn prefix(size: u64) -> Vec<u8> {
        let header = IngestHeader {
            format: 1,
            source: IngestSource::SignedManifest,
            core_type: CoreType::Clash(nyanpasu_utils::core::ClashCoreType::Mihomo),
            manifest_len: 1,
            signature_len: 1,
            payload_len: size,
        };
        let json = serde_json::to_vec(&header).unwrap();
        [(json.len() as u32).to_be_bytes().to_vec(), json, vec![0, 0]].concat()
    }

    #[test]
    fn store_errors_preserve_the_reason_and_retryability() {
        for kind in [
            CoreErrorKind::Busy,
            CoreErrorKind::CoreNotIngested,
            CoreErrorKind::BinaryHashMismatch,
            CoreErrorKind::UnsupportedSlot,
        ] {
            let (status, Json(body)) = reply::<CurrentRes>(Err(kind.into()));
            assert_eq!(body.error_kind.as_deref(), Some(kind.as_str()));
            assert_eq!(body.retryable, Some(kind == CoreErrorKind::Busy));
            assert_eq!(
                status == StatusCode::TOO_MANY_REQUESTS,
                kind == CoreErrorKind::Busy
            );
        }
    }

    #[tokio::test]
    #[should_panic(expected = "blocking worker panicked")]
    async fn worker_panics_propagate() {
        let error = tokio::task::spawn_blocking(|| panic!("blocking worker panicked"))
            .await
            .unwrap_err();
        let _ = join_error(error);
    }

    #[tokio::test]
    async fn large_stream_does_not_use_the_json_extractor() {
        let size = 51 * 1024 * 1024;
        let upload = receive(io::Cursor::new(prefix(size)).chain(tokio::io::repeat(7).take(size)))
            .await
            .unwrap();
        assert_eq!(upload.payload.metadata().unwrap().len(), size);
    }

    #[tokio::test]
    async fn lengths_are_exact() {
        for frame in [
            vec![255; 4],
            prefix(u64::MAX),
            prefix(3),
            [prefix(1), vec![1, 2]].concat(),
        ] {
            assert!(receive(frame.as_slice()).await.is_err());
        }
    }

    #[tokio::test]
    async fn dropped_writer_and_concurrent_uploads_are_bounded() {
        let new_store = || crate::core_store::Store::new(Default::default(), Default::default());
        let store = new_store();
        let shared = store.clone();
        let first = store.uploads.try_acquire().unwrap();
        let second = shared.uploads.try_acquire().unwrap();
        assert!(shared.uploads.try_acquire().is_err());
        assert!(new_store().uploads.try_acquire().is_ok());
        let (mut tx, rx) = tokio::io::duplex(4096);
        tx.write_all(&prefix(131072)).await.unwrap();
        drop(tx);
        assert!(receive(rx).await.is_err());
        drop((first, second));
        assert_eq!(store.uploads.available_permits(), 2);
    }

    #[tokio::test(start_paused = true)]
    async fn idle_and_total_deadlines() {
        let (mut tx, rx) = tokio::io::duplex(4096);
        tx.write_all(&prefix(3)).await.unwrap();
        assert!(receive(rx).await.is_err());
        let (mut tx, rx) = tokio::io::duplex(4096);
        tokio::spawn(async move {
            for byte in prefix(3) {
                if tx.write_all(&[byte]).await.is_err() {
                    break;
                }
                tokio::time::sleep(IDLE / 2).await;
            }
        });
        assert!(timeout(TOTAL, receive(rx)).await.is_err());
    }
}
