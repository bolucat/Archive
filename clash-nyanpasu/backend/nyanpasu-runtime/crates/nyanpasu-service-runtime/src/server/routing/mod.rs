use std::sync::Arc;

use axum::Router;
use tracing_attributes::instrument;

use super::{
    CoreManager, EventHub, Logger, consts::RuntimeInfos, transparent_proxy::TransparentProxy,
};

pub mod core;
pub mod logs;
mod middleware;
pub mod network;
pub mod status;
mod transparent_proxy;
pub mod ws;

#[cfg(test)]
mod tests;

#[derive(Clone)]
pub struct AppState {
    pub store: crate::core_store::Store,
    pub core_manager: CoreManager,
    pub hub: EventHub,
    pub runtime: Arc<RuntimeInfos>,
    pub logger: Logger<'static>,
    pub core_logs: nyanpasu_logging::LogsClient,
    pub logs: nyanpasu_logging::LogsClient,
    pub transparent_proxy: TransparentProxy,
}

#[instrument(skip(state))]
pub fn create_router(state: AppState) -> Router {
    tracing::info!("Applying routes...");
    let tracing_layer =
        tower_http::trace::TraceLayer::new_for_http().make_span_with(middleware::RequestSpan);
    // Request/response operations are time-bounded; `/ws/events` is a
    // long-lived stream and must never be cut off, so it is merged outside.
    let operations = Router::new()
        .merge(status::setup())
        .merge(core::setup())
        .merge(logs::setup())
        .merge(network::setup())
        .merge(transparent_proxy::setup())
        .layer(axum::middleware::from_fn(middleware::enforce_timeout));
    Router::new()
        .merge(operations)
        .merge(ws::setup())
        .layer(tracing_layer)
        // Successful viewer polls must not generate more service log records.
        .merge(logs::sessions(&state))
        .fallback(middleware::not_found)
        .method_not_allowed_fallback(middleware::method_not_allowed)
        .with_state(state)
        .layer(tower_http::catch_panic::CatchPanicLayer::custom(
            middleware::PanicEnvelope,
        ))
        .layer(tower_http::request_id::PropagateRequestIdLayer::x_request_id())
        .layer(tower_http::request_id::SetRequestIdLayer::x_request_id(
            tower_http::request_id::MakeRequestUuid,
        ))
}
