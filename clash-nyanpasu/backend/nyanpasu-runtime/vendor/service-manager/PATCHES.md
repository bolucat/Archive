# Local changes to service-manager 0.11.0

Source: the published 0.11.0 crate, licensed under MIT OR Apache-2.0 (see LICENSE-MIT and
LICENSE-APACHE). Upstream repository metadata (`.github/`, `.cargo_vcs_info.json`, `.gitignore`,
`CHANGELOG.md`) is not vendored.

## `src/sc.rs`: `ScServiceManager::status`

- The state is read from the unlocalized value of `sc query` (`<code>  <NAME>`, e.g.
  `4  RUNNING`) on any line, independent of the label and the separator. The `STATE` label is
  localized by `sc.exe` ("Состояние" on Russian Windows), so on non-English Windows every service
  read as stopped and `nyanpasu-service start` failed with 1056.
- Every `SERVICE_STATUS` state is mapped instead of "RUNNING or stopped". Pending states
  (`START_PENDING`, `STOP_PENDING`, `CONTINUE_PENDING`, `PAUSE_PENDING`) are polled for up to 10s
  until they settle; only `STOPPED` is reported as `Stopped`, everything else (including
  `PAUSED` and a state still pending after the timeout) as `Running`.
- Errors of `sc query` other than 1060 go through `wrap_output`, so the message falls back to
  stdout, where `sc.exe` writes it.

## `src/utils.rs`: `encoding::decode`

Command output is decoded with the console output code page (`GetConsoleOutputCP`, falling back
to `GetOEMCP` when there is no console) instead of the ANSI code page. Console tools such as
`sc.exe` write in the OEM code page (866 vs 1251 on Russian Windows), so errors were garbled.

## Tests

`cargo test --manifest-path vendor/service-manager/Cargo.toml --lib sc::` runs in CI
(`.github/workflows/ci.yml`), because the workspace excludes this directory.

Upstream: https://github.com/chipsenkbeil/service-manager-rs/pull/54. Drop this directory and
the `[patch.crates-io]` entry once a release containing these changes is available.
