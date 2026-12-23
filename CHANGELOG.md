# Changelog

All notable changes follow Keep a Changelog principles. The project uses semantic versioning once public releases begin.

## [Unreleased]

## [1.0.2] - 2026-12-23

### Fixed

- **Installer & broker persistence:** stopped binding the `PrivilegedEtwBroker` service to ephemeral Windows Logon SIDs (which broke Physical Disk and Network metrics after sign-out or reboot), cleared stale `BROKER_LOGON_ARGUMENT` registry values on upgrade/repair, and enabled `CaptureBrokerIdentity` in `InstallExecuteSequence` for silent (`/qn`) installs.
- **SQLite size-limit reclamation:** enabled `PRAGMA auto_vacuum = INCREMENTAL` before switching new databases to `WAL`, ran `incremental_vacuum` (or one-time `VACUUM`) plus `wal_checkpoint(TRUNCATE)` once after pruning rows, switched to `SqliteCacheMode.Private`, and fixed mixed-availability downsampling buckets so valid averages are marked `Partial` instead of `Error` or `WarmingUp`.
- **Non-draining broker status checks:** `SettingsPageViewModel` now probes the broker via a lightweight handshake (`ProbeAsync`) instead of calling `ReadNetworkBatchAsync([])`, so opening Settings or refreshing status no longer drains queued network ETW events or resets counters.
- **Windows service host & ETW lifecycle:** synchronized `WindowsServiceHost` status updates across threads, guarded `ControlHandler` against regressing from `ServiceStopped`, reported `ServiceRunning` only after the named pipe is created, rotated `startup.log` at 1 MiB, reset ETW event-loss watermarks inside the lock on session restart, and prevented disposing `_shutdown` while an ETW session thread is still winding down.
- **Graceful shutdown & diagnostics:** deferred final window close until `MonitoringRuntime.StopAsync()` (with a 10 s timeout) and DI disposal complete, added an `UnhandledException` trace handler, normalized `SelfProcessSampler` CPU usage by `Environment.ProcessorCount`, and disposed the current `Process` handle.
- **History & UI correctness:** showed all applications retained in History (removed the 5-minute hiding cutoff) distinguished by `LogicalApplicationId`, displayed `LogicalApplicationId` in the History picker, kept `HistoryNoSaved` on language switch when empty, aligned `PhysicalDiskMetricCollector` lower-bound tracking with `NetworkMetricCollector`, fixed non-percent chart summaries (`MetricSparklineLayout`), applied `FlowDirection`/`RequestedTheme` to the process-action confirmation dialog, disposed `InMemoryRandomAccessStream` after icon decoding, and improved narrow-window wrapping in `HistoryPage.xaml`.
- **Authenticode & script hardening:** called `Marshal.DestroyStructure<WinTrustFileInfo>` before freeing unmanaged memory, enabled cache-only chain revocation checks (`WTD_REVOKE_WHOLECHAIN`) rejecting revoked certificates, matched signed app/broker by certificate thumbprint, and hardened `Manage-PrivilegedBroker.ps1` argument quoting (`CommandLineToArgvW` rules) and SID validation.

### Removed

- Unused `WindowsProcessIoCounterReader` and `IProcessIoCounterReader` (restored the standalone `WindowsProcessResourceCounterReaderTests`).
- Redundant `#pragma warning disable CA1001` in `SettingsPageViewModel` and unused `using System.Linq;` in `CaptureBrokerIdentity`.

## [1.0.1] - 2026-11-28

### Fixed

- Physical Disk and Network were unavailable on every install because the unsigned Privileged Metrics Service rejected the unsigned app (shown as a protocol mismatch). The app now explains this on first launch with a consent dialog; **Allow** asks for administrator approval (UAC) and records an admin-only opt-in, and **Not now** keeps everything else working. Settings → Privileged metrics shows the state with Allow/Revoke. A signed service still requires the same publisher.
- Numbers no longer pick up Persian decimal and digit formatting in places that expect invariant values.
- Overview: missing icons, layout glitches, and duplicate application rows.
- History: chart axis labels and scaling.
- Settings: inconsistent gutter and spacing.

### Changed

- Lower overhead: sampling is throttled while the window is minimized, only the visible page updates, the default sampling interval is 2 s, the app uses non-concurrent GC, and the service is smaller. On a typical desktop this measured about 1.2% CPU and 96 MB RAM, down from 3–4% CPU and about 250 MB.
- The MSI shrank from 111 MB to 84 MB.
- About and Diagnostics now show the release version (1.0.1) without a source-revision suffix.

## [1.0.0] - 2026-11-27

### Added

- Logical-application monitoring for CPU, memory, process I/O, physical disk, network, and GPU.
- Single capture runtime and snapshot hub; UI consumes published snapshots rather than owning collectors.
- SQLite History v3 with 24-hour retention, application/process sessions, and PID + start-time identity.
- History page with range selection, gap-aware charts, hover tooltips, and honest empty/unavailable states.
- Process Intelligence (details, search, publisher, file version, architecture, parent, threads/handles) and PID + start-time process actions.
- Diagnostics center, metric availability metadata, and English/Persian localization.
- Privileged ETW broker, x64 MSI installer packaging, and public issue-reporting templates.
- Repository foundation, architecture, product, security, privacy, metric, performance, and design documentation.

### Changed

- Public README and contributor docs now describe the integrated product line instead of the older `main` snapshot.

### Removed

- Agent-only local tooling (`.agents/`, `AGENTS.md`, `skills-lock.json`) from the integration tree. These were development aids, not product runtime.
- Phase E1 History UX: gap-aware charts, timestamp-based hover tooltips with availability/reason, honest empty/unavailable presentation, and range persistence on the History page view-model.
