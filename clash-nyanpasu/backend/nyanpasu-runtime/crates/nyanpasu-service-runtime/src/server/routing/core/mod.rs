use axum::Router;
use nyanpasu_ipc::{
    api::contract::{CoreCheck, CoreV2Operation, CoreV2Status, CoreV2Submit},
    server::RegisterOperation,
};

use super::AppState;

pub mod check;
mod ingest;
use axum::routing::post;
use nyanpasu_ipc::api::core::ingest::{CURRENT, FINISH, INGEST};
pub mod v2;

pub fn setup() -> Router<AppState> {
    Router::new()
        .route(INGEST, post(ingest::ingest))
        .route(FINISH, post(ingest::finish))
        .route(CURRENT, post(ingest::current))
        .register(CoreCheck, check::check)
        .register(CoreV2Submit, v2::submit)
        .register(CoreV2Operation, v2::operation)
        .register(CoreV2Status, v2::status)
        .register(
            nyanpasu_ipc::api::contract::CoreV2EffectiveConfig,
            v2::effective_config,
        )
        .register(
            nyanpasu_ipc::api::contract::CoreV2ApiConnection,
            v2::api_connection,
        )
}
