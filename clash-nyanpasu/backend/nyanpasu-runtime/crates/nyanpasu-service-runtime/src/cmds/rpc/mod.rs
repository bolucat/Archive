use std::{borrow::Cow, net::IpAddr};

use clap::{
    Subcommand,
    builder::{PossibleValuesParser, TypedValueParser},
};
use nyanpasu_ipc::{
    api::{
        core::v2::{
            CoreCommandInfo, CoreOperationReq, CoreSubmitReq, OperationOutputInfo, OperationPhase,
        },
        network::set_dns::NetworkSetDnsReq,
    },
    client::shortcuts::Client,
};
use nyanpasu_utils::core::CoreType;

fn core_type_parser() -> impl TypedValueParser<Value = CoreType> {
    let cores = CoreType::get_supported_cores();
    PossibleValuesParser::new(cores.iter().map(CoreType::as_ref)).map(move |name| {
        cores
            .iter()
            .find(|core| core.as_ref() == name)
            .expect("clap validated the supported core name")
            .clone()
    })
}

#[derive(Debug, Subcommand)]
pub enum RpcCommand {
    /// Stop the running core
    StopCore,
    /// Dry-run a config against a core binary without touching the running core
    CheckConfig {
        #[clap(long)]
        binary_sha256: nyanpasu_core_metadata::Sha256Hex,
        /// The core type to check the config against
        #[arg(long, value_parser = core_type_parser())]
        core_type: CoreType,

        /// The path to the core config file
        #[clap(long)]
        config_file: std::path::PathBuf,
    },
    /// Get the logs of the service
    InspectLogs,
    /// Set the dns servers
    SetDns { dns_servers: Option<Vec<IpAddr>> },
}

pub async fn rpc(commands: RpcCommand) -> Result<(), crate::cmds::CommandError> {
    match commands {
        RpcCommand::StopCore => {
            stop_core(Client::service_default()).await?;
        }
        RpcCommand::CheckConfig {
            binary_sha256,
            core_type,
            config_file,
        } => {
            let client = Client::service_default();
            let payload = nyanpasu_ipc::api::core::check::CoreCheckReq {
                binary_sha256,
                transaction: None,
                core_type: Cow::Borrowed(&core_type),
                config_file: Cow::Borrowed(&config_file),
            };
            client
                .check_config(&payload)
                .await
                .map_err(|e| crate::cmds::CommandError::Other(e.into()))?;
        }
        RpcCommand::InspectLogs => {
            let client = Client::service_default();
            let logs = client
                .inspect_logs()
                .await
                .map_err(|e| crate::cmds::CommandError::Other(e.into()))?;
            for log in logs.logs {
                println!("{}", log.trim_matches('\n'));
            }
        }
        RpcCommand::SetDns { dns_servers } => {
            let client = Client::service_default();
            client
                .set_dns(&NetworkSetDnsReq {
                    dns_servers: dns_servers
                        .as_ref()
                        .map(|v| v.iter().map(Cow::Borrowed).collect()),
                })
                .await
                .map_err(|e| crate::cmds::CommandError::Other(e.into()))?;
        }
    }
    Ok(())
}

async fn stop_core(client: &Client) -> anyhow::Result<()> {
    let id = nyanpasu_core_manager::OperationId::generate().to_string();
    let mut operation = client
        .submit_core(&CoreSubmitReq {
            operation_id: Cow::Borrowed(&id),
            command: CoreCommandInfo::Stop,
        })
        .await?;
    while matches!(
        operation.phase,
        OperationPhase::Queued | OperationPhase::Running
    ) {
        operation = client
            .core_operation(&CoreOperationReq {
                operation_id: Cow::Borrowed(&id),
                wait_ms: Some(30_000),
            })
            .await?;
    }
    if let Some(error) = operation.error {
        anyhow::bail!("{}", error.message);
    }
    anyhow::ensure!(
        operation.phase == OperationPhase::Succeeded
            && operation.output == Some(OperationOutputInfo::Stopped),
        "unexpected result for stop operation {id}"
    );
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::ffi::OsStr;

    #[test]
    fn accepts_only_supported_core_names() {
        let parser = core_type_parser();
        let cmd = clap::Command::new("test");
        let parse = |name: &str| parser.parse_ref(&cmd, None, OsStr::new(name));
        for core in CoreType::get_supported_cores() {
            assert_eq!(parse(core.as_ref()).unwrap(), *core);
        }
        for name in [
            "not-a-core",
            "singbox",
            r#""singbox""#,
            r#"{"clash":"mihomo"}"#,
        ] {
            assert_eq!(
                parse(name).unwrap_err().kind(),
                clap::error::ErrorKind::InvalidValue
            );
        }
    }
}
