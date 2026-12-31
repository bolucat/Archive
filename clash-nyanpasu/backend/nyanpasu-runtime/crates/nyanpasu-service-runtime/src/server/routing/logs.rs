use axum::{Json, Router, extract::State, http::StatusCode};
use nyanpasu_ipc::{
    api::{
        RBuilder,
        contract::{LogsInspect, LogsRetrieve},
        log::{LogsRes, LogsResBody},
    },
    server::RegisterOperation,
};

use super::AppState;

use nyanpasu_ipc::api::{
    R,
    contract::{
        CoreLogClose, CoreLogFiles, CoreLogOpen, CoreLogQuery, LogClose, LogFiles, LogOpen,
        LogQuery,
    },
    log::OwnedLogRequest,
};
use nyanpasu_logging::{
    LogError, LogFileInfo, LogPage, LogResult, LogSession, LogsClient, OpenLogs, QueryLogs,
};

pub fn sessions(state: &AppState) -> Router<AppState> {
    Router::new()
        .register(LogFiles, list_files)
        .register(LogOpen, open_session)
        .register(LogQuery, query_session)
        .register(LogClose, close_session)
        .with_state(state.logs.clone())
        .merge(
            Router::new()
                .register(CoreLogFiles, list_files)
                .register(CoreLogOpen, open_session)
                .register(CoreLogQuery, query_session)
                .register(CoreLogClose, close_session)
                .with_state(state.core_logs.clone()),
        )
        .layer(axum::extract::DefaultBodyLimit::max(16 * 1024))
}
async fn bounded<T: serde::Serialize + serde::de::DeserializeOwned + std::fmt::Debug>(
    future: impl std::future::Future<Output = LogResult<T>>,
) -> Json<R<'static, LogResult<T>>> {
    Json(RBuilder::success(
        tokio::time::timeout(std::time::Duration::from_secs(4), future)
            .await
            .unwrap_or(Err(LogError::Unavailable)),
    ))
}
async fn list_files(
    State(logs): State<LogsClient>,
) -> Json<R<'static, LogResult<Vec<LogFileInfo>>>> {
    bounded(logs.catalog()).await
}
async fn open_session(
    State(logs): State<LogsClient>,
    Json(req): Json<OwnedLogRequest<OpenLogs>>,
) -> Json<R<'static, LogResult<LogSession>>> {
    bounded(logs.open(req.owner, req.request)).await
}
async fn query_session(
    State(logs): State<LogsClient>,
    Json(req): Json<OwnedLogRequest<QueryLogs>>,
) -> Json<R<'static, LogResult<LogPage>>> {
    bounded(logs.query(req.owner, req.request)).await
}
async fn close_session(
    State(logs): State<LogsClient>,
    Json(req): Json<OwnedLogRequest<String>>,
) -> Json<R<'static, LogResult<()>>> {
    bounded(logs.close(req.owner, req.request)).await
}

pub fn setup() -> Router<AppState> {
    Router::new()
        .register(LogsRetrieve, retrieve_logs)
        .register(LogsInspect, inspect_logs)
}

pub async fn retrieve_logs(State(state): State<AppState>) -> (StatusCode, Json<LogsRes<'static>>) {
    let logs = state.logger.retrieve_logs();
    (
        StatusCode::OK,
        Json(RBuilder::success(LogsResBody { logs })),
    )
}

pub async fn inspect_logs(State(state): State<AppState>) -> (StatusCode, Json<LogsRes<'static>>) {
    let logs = state.logger.inspect_logs();
    (
        StatusCode::OK,
        Json(RBuilder::success(LogsResBody { logs })),
    )
}
