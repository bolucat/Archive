use super::{Client, ClientError, Result};
use crate::api::{R, ResponseCode, core::ingest::*};
use reqwest::{Body, Method, RequestBuilder};
use std::{fmt::Debug, time::Duration};
use tokio::io::{AsyncRead, AsyncReadExt};
use tokio_util::io::ReaderStream;

impl Client {
    pub async fn ingest_core(
        &self,
        header: &IngestHeader,
        manifest: &[u8],
        signature: &[u8],
        payload: impl AsyncRead + Send + 'static,
    ) -> Result<Ticket> {
        if !header.valid()
            || manifest.len() != header.manifest_len as usize
            || signature.len() != header.signature_len as usize
        {
            return Err(ClientError::InvalidIngest);
        }
        let json = serde_json::to_vec(header).map_err(|_| ClientError::InvalidIngest)?;
        if json.len() > MAX_HEADER {
            return Err(ClientError::InvalidIngest);
        }
        let mut control = (json.len() as u32).to_be_bytes().to_vec();
        control.extend(json);
        control.extend_from_slice(manifest);
        control.extend_from_slice(signature);
        let stream = ReaderStream::new(
            std::io::Cursor::new(control).chain(payload.take(header.payload_len + 1)),
        );
        let request = self
            .request(Method::POST, INGEST)
            .header("content-type", "application/octet-stream")
            .timeout(Duration::from_secs(120))
            .body(Body::wrap_stream(stream));
        self.store_request(INGEST, request).await
    }

    pub async fn finish_core(&self, req: &FinishReq) -> Result<()> {
        self.store_request::<bool>(FINISH, self.request(Method::POST, FINISH).json(req))
            .await
            .map(|_| ())
    }

    /// Returns a record only after rechecking the private executable and its digest.
    /// No record is None. A missing or corrupt enrolled image is a server error
    /// with kind CoreNotIngested or BinaryHashMismatch, respectively.
    pub async fn current_core(
        &self,
        core: &nyanpasu_utils::core::CoreType,
    ) -> Result<Option<Record>> {
        Ok(self
            .store_request::<CurrentRes>(CURRENT, self.request(Method::POST, CURRENT).json(core))
            .await?
            .current)
    }

    async fn store_request<T: serde::Serialize + serde::de::DeserializeOwned + Debug>(
        &self,
        operation: &'static str,
        request: RequestBuilder,
    ) -> Result<T> {
        let bytes = self
            .send(operation, request)
            .await?
            .bytes()
            .await
            .map_err(|source| ClientError::Request { operation, source })?;
        let response: R<'_, T> = serde_json::from_slice(&bytes)
            .map_err(|source| ClientError::Decode { operation, source })?;
        if response.code != ResponseCode::Ok {
            return Err(ClientError::Server {
                operation,
                code: response.code,
                msg: response.msg.into_owned(),
                error_kind: response.error_kind.map(|k| k.into_owned()),
                retryable: response.retryable,
            });
        }
        response.data.ok_or(ClientError::EmptyData { operation })
    }
}
