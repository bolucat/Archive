//! The single source of truth for the IPC operation set.
//!
//! Each operation is a unit struct with one `IpcOperation` impl naming the
//! method, the path (always the existing `*_ENDPOINT` constant — never a fresh
//! string literal), the request body type and the payload carried in the
//! `data` field of the [`R`](super::R) envelope. The client's generic `call`
//! and the server's `register` both read the same impl, so a route can no
//! longer disagree with the client that talks to it.
//!
//! `/ws/events` is deliberately absent: it is a long-lived binary stream, not a
//! request/response operation, and has no `R` envelope. It keeps its own
//! constant in [`super::ws::events::EVENT_URI`].
//!
//! Written by hand on purpose. Ten impls cost less than a macro to maintain.

use std::fmt::Debug;

use http::Method;
use serde::{Serialize, de::DeserializeOwned};

use super::{
    R,
    core::{
        check::CORE_CHECK_ENDPOINT,
        v2::{
            CORE_V2_OPERATION_ENDPOINT, CORE_V2_STATUS_ENDPOINT, CORE_V2_SUBMIT_ENDPOINT,
            OperationInfo,
        },
    },
    log::{LOGS_INSPECT_ENDPOINT, LOGS_RETRIEVE_ENDPOINT, LogsResBody},
    network::{
        set_dns::{NETWORK_SET_DNS_ENDPOINT, NetworkSetDnsReq},
        transparent_proxy::{
            NETWORK_TRANSPARENT_PROXY_DIAGNOSTICS_ENDPOINT,
            NETWORK_TRANSPARENT_PROXY_RECONCILE_ENDPOINT,
            NETWORK_TRANSPARENT_PROXY_STATUS_ENDPOINT, NetworkTransparentProxyDiagnostics,
            NetworkTransparentProxyRequest, NetworkTransparentProxyStatus,
        },
    },
    status::{STATUS_ENDPOINT, StatusResBody},
};

/// One IPC operation: its wire address and its two body types.
pub trait IpcOperation {
    /// The HTTP method the operation is mounted with.
    const METHOD: Method;
    /// The endpoint path. Always one of the `*_ENDPOINT` constants.
    const PATH: &'static str;
    /// The JSON request body. `()` for the operations that send none — those
    /// are called with `None` and no body is written to the wire.
    type Req<'a>: Serialize;
    /// The payload carried in `R::data`.
    type Data: Serialize + DeserializeOwned + Debug;
}

/// The response envelope of `Op`, as it is decoded by the client.
pub type OpResponse<Op> = R<'static, <Op as IpcOperation>::Data>;

pub struct CoreLogFiles;
impl IpcOperation for CoreLogFiles {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = super::log::CORE_LOG_FILES_ENDPOINT;
    type Req<'a> = ();
    type Data = nyanpasu_logging::LogResult<Vec<nyanpasu_logging::LogFileInfo>>;
}
pub struct CoreLogOpen;
impl IpcOperation for CoreLogOpen {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::CORE_LOG_OPEN_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<nyanpasu_logging::OpenLogs>;
    type Data = nyanpasu_logging::LogResult<nyanpasu_logging::LogSession>;
}
pub struct CoreLogQuery;
impl IpcOperation for CoreLogQuery {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::CORE_LOG_QUERY_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<nyanpasu_logging::QueryLogs>;
    type Data = nyanpasu_logging::LogResult<nyanpasu_logging::LogPage>;
}
pub struct CoreLogClose;
impl IpcOperation for CoreLogClose {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::CORE_LOG_CLOSE_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<String>;
    type Data = nyanpasu_logging::LogResult<()>;
}

pub struct LogFiles;
impl IpcOperation for LogFiles {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = super::log::LOG_FILES_ENDPOINT;
    type Req<'a> = ();
    type Data = nyanpasu_logging::LogResult<Vec<nyanpasu_logging::LogFileInfo>>;
}
pub struct LogOpen;
impl IpcOperation for LogOpen {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::LOG_OPEN_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<nyanpasu_logging::OpenLogs>;
    type Data = nyanpasu_logging::LogResult<nyanpasu_logging::LogSession>;
}
pub struct LogQuery;
impl IpcOperation for LogQuery {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::LOG_QUERY_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<nyanpasu_logging::QueryLogs>;
    type Data = nyanpasu_logging::LogResult<nyanpasu_logging::LogPage>;
}
pub struct LogClose;
impl IpcOperation for LogClose {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = super::log::LOG_CLOSE_ENDPOINT;
    type Req<'a> = super::log::OwnedLogRequest<String>;
    type Data = nyanpasu_logging::LogResult<()>;
}

/// `GET /status`
pub struct Status;

impl IpcOperation for Status {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = STATUS_ENDPOINT;
    type Req<'a> = ();
    type Data = StatusResBody<'static>;
}

/// `POST /core/check`
pub struct CoreCheck;

impl IpcOperation for CoreCheck {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = CORE_CHECK_ENDPOINT;
    type Req<'a> = super::core::check::CoreCheckReq<'a>;
    type Data = ();
}

/// `GET /logs/retrieve`
pub struct LogsRetrieve;

impl IpcOperation for LogsRetrieve {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = LOGS_RETRIEVE_ENDPOINT;
    type Req<'a> = ();
    type Data = LogsResBody<'static>;
}

/// `GET /logs/inspect`
pub struct LogsInspect;

impl IpcOperation for LogsInspect {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = LOGS_INSPECT_ENDPOINT;
    type Req<'a> = ();
    type Data = LogsResBody<'static>;
}

/// `POST /v2/core/submit`
pub struct CoreV2Submit;

impl IpcOperation for CoreV2Submit {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = CORE_V2_SUBMIT_ENDPOINT;
    type Req<'a> = super::core::v2::CoreSubmitReq<'a>;
    type Data = OperationInfo;
}

/// `POST /v2/core/operation`
pub struct CoreV2Operation;

impl IpcOperation for CoreV2Operation {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = CORE_V2_OPERATION_ENDPOINT;
    type Req<'a> = super::core::v2::CoreOperationReq<'a>;
    type Data = OperationInfo;
}

/// Private full configuration for the currently applied process.
pub struct CoreV2EffectiveConfig;

impl IpcOperation for CoreV2EffectiveConfig {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = super::core::v2::CORE_V2_EFFECTIVE_CONFIG_ENDPOINT;
    type Req<'a> = ();
    type Data = Option<super::core::v2::CoreEffectiveConfig>;
}

/// Internal credentials for the currently applied process, or None if stopped.
pub struct CoreV2ApiConnection;

impl IpcOperation for CoreV2ApiConnection {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = super::core::v2::CORE_V2_API_CONNECTION_ENDPOINT;
    type Req<'a> = ();
    type Data = Option<super::core::v2::CoreApiConnection>;
}

/// `GET /v2/core/status`
pub struct CoreV2Status;

impl IpcOperation for CoreV2Status {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = CORE_V2_STATUS_ENDPOINT;
    type Req<'a> = ();
    type Data = super::status::CoreInfos;
}

/// `POST /network/set_dns`
pub struct NetworkSetDns;

impl IpcOperation for NetworkSetDns {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = NETWORK_SET_DNS_ENDPOINT;
    type Req<'a> = NetworkSetDnsReq<'a>;
    type Data = ();
}

/// `POST /network/transparent-proxy/reconcile`
pub struct NetworkTransparentProxyReconcile;

impl IpcOperation for NetworkTransparentProxyReconcile {
    const METHOD: Method = Method::POST;
    const PATH: &'static str = NETWORK_TRANSPARENT_PROXY_RECONCILE_ENDPOINT;
    type Req<'a> = NetworkTransparentProxyRequest;
    type Data = NetworkTransparentProxyStatus;
}

/// `GET /network/transparent-proxy/status`
pub struct NetworkTransparentProxyStatusQuery;

impl IpcOperation for NetworkTransparentProxyStatusQuery {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = NETWORK_TRANSPARENT_PROXY_STATUS_ENDPOINT;
    type Req<'a> = ();
    type Data = NetworkTransparentProxyStatus;
}

/// `GET /network/transparent-proxy/diagnostics`
pub struct NetworkTransparentProxyDiagnosticsQuery;

impl IpcOperation for NetworkTransparentProxyDiagnosticsQuery {
    const METHOD: Method = Method::GET;
    const PATH: &'static str = NETWORK_TRANSPARENT_PROXY_DIAGNOSTICS_ENDPOINT;
    type Req<'a> = ();
    type Data = NetworkTransparentProxyDiagnostics;
}

#[cfg(test)]
mod tests {
    use super::*;

    /// The contract must reproduce the pre-contract wire addresses exactly.
    /// A path or method typo here is a protocol break, so pin both literally
    /// rather than comparing a constant with itself.
    #[test]
    fn every_operation_keeps_its_legacy_path_and_method() {
        assert_eq!((Status::METHOD, Status::PATH), (Method::GET, "/status"));
        assert_eq!(
            (LogsRetrieve::METHOD, LogsRetrieve::PATH),
            (Method::GET, "/logs/retrieve")
        );
        assert_eq!(
            (LogsInspect::METHOD, LogsInspect::PATH),
            (Method::GET, "/logs/inspect")
        );
        assert_eq!(
            (NetworkSetDns::METHOD, NetworkSetDns::PATH),
            (Method::POST, "/network/set_dns")
        );
        assert_eq!(
            (
                NetworkTransparentProxyReconcile::METHOD,
                NetworkTransparentProxyReconcile::PATH
            ),
            (Method::POST, "/network/transparent-proxy/reconcile")
        );
        assert_eq!(
            (
                NetworkTransparentProxyStatusQuery::METHOD,
                NetworkTransparentProxyStatusQuery::PATH
            ),
            (Method::GET, "/network/transparent-proxy/status")
        );
        assert_eq!(
            (
                NetworkTransparentProxyDiagnosticsQuery::METHOD,
                NetworkTransparentProxyDiagnosticsQuery::PATH
            ),
            (Method::GET, "/network/transparent-proxy/diagnostics")
        );
        assert_eq!(
            (CoreCheck::METHOD, CoreCheck::PATH),
            (Method::POST, "/core/check")
        );
    }

    /// The v2 control-plane endpoints, pinned for the same reason.
    #[test]
    fn every_v2_operation_keeps_its_declared_address() {
        assert_eq!(
            (CoreV2Submit::METHOD, CoreV2Submit::PATH),
            (Method::POST, "/v2/core/submit")
        );
        assert_eq!(
            (CoreV2Operation::METHOD, CoreV2Operation::PATH),
            (Method::POST, "/v2/core/operation")
        );
        assert_eq!(
            (CoreV2Status::METHOD, CoreV2Status::PATH),
            (Method::GET, "/v2/core/status")
        );
    }
}
