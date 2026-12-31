# Monitoring XS

**English** | [فارسی](README.fa.md)

[![CI](https://github.com/rezamxs/MonitoringXS/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/rezamxs/MonitoringXS/actions/workflows/ci.yml)
[![CodeQL](https://github.com/rezamxs/MonitoringXS/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/rezamxs/MonitoringXS/actions/workflows/codeql.yml)
[![Release](https://img.shields.io/github/v/release/rezamxs/MonitoringXS?sort=semver&include_prereleases=true&style=flat-square&color=087F8C)](https://github.com/rezamxs/MonitoringXS/releases)
[![Release asset downloads](https://img.shields.io/github/downloads/rezamxs/MonitoringXS/total?style=flat-square&label=asset%20downloads&color=4267AC)](https://github.com/rezamxs/MonitoringXS/releases)
[![MIT license](https://img.shields.io/badge/license-MIT-42526A?style=flat-square)](LICENSE)

**Which app is using your memory?** Monitoring XS groups related Windows processes into a single application card. Compare CPU, memory, disk, network and GPU usage, then inspect individual processes. Missing measurements stay visibly unavailable.

[Download the Windows beta](https://github.com/rezamxs/MonitoringXS/releases/tag/v1.0.2) · [Architecture](docs/ARCHITECTURE.md) · [Performance report](docs/PERFORMANCE.md)

![Monitoring XS running on Windows showing grouped applications with live CPU, memory, I/O, disk, network, and GPU metrics](docs/images/running-apps.png)

<details>
<summary>Example · How four browser processes become one app card</summary>

![Four example browser processes grouped into one application with combined CPU and memory usage](docs/images/process-grouping.png)

*Illustration with sample data. The four processes together use 12.4% CPU and 1,024 MB of memory.*

</details>

---

## Download and install

Latest beta pre-release: **[v1.0.2 — MonitoringXS-1.0.2-x64.msi](https://github.com/rezamxs/MonitoringXS/releases/tag/v1.0.2)** ([all releases](https://github.com/rezamxs/MonitoringXS/releases)).

1. Download `MonitoringXS-1.0.2-x64.msi` and run it. Setup requests administrator approval (UAC) once for per-machine installation.
2. The installer is **not code-signed yet**, so Windows SmartScreen may show *"Windows protected your PC"*. Select **More info → Run anyway** only if you downloaded it from this repository's Releases page.
3. Launch **Monitoring XS** from the Start Menu (a Desktop shortcut is optional).

The MSI is self-contained (no separate .NET or Windows App SDK runtime required) and supports install, repair, major upgrade, silent install (`/qn`), and uninstall ([details](docs/INSTALLER.md)). User settings and History in `%LOCALAPPDATA%\MonitoringXS` are preserved across uninstall; remove that folder manually for a full cleanup.

### System requirements

| Mode | Requirements |
| --- | --- |
| **Run** | Windows 10 1809 (build 17763) or later, or Windows 11 — x64 (ARM64 targeted, not yet packaged) |
| **Build from source** | `.NET 10 SDK` (`10.0.100` or later feature band, see [`global.json`](global.json)), Visual Studio 2026 with **WinUI application development** workload and current Windows SDK |

---

## Features at a glance

| Area | Implemented in `main` |
| --- | --- |
| **Application discovery** | Win32 and MSIX discovery, portable/unregistered apps kept separate, logical-application grouping with evidence, confidence, and Beginner/Advanced views |
| **Core metrics** | Per-application CPU, working set, and Process I/O from Windows process counters |
| **Disk & Network** | Physical disk and TCP/UDP network attribution via kernel ETW through the optional `LocalSystem` `PrivilegedEtwBroker` service |
| **GPU** | Engine utilization and dedicated/shared GPU memory via Windows WDDM performance counters (`GPU Engine`, `GPU Process Memory`) |
| **History** | Local SQLite store (`WAL` + incremental auto-vacuum) with 24-hour retention, 5-minute downsampling, PID + start-time sessions, 5 m–24 h ranges, gap-aware charts, and hover tooltips — closed apps remain inspectable within retention |
| **Process Intelligence** | Search, publisher, file version, architecture, parent, threads/handles, safe copy details, and End Task / End Process Tree / Open File Location with PID + start-time revalidation |
| **Diagnostics** | Unified health center over the existing snapshot/broker/history surfaces (no second polling loop) |
| **Localization & UI** | English and Persian (`fa-IR`, full RTL), System/Light/Dark themes, adaptive layouts, and explicit availability states |
| **Efficiency & Packaging** | Single capture runtime (`MonitoringRuntime` / snapshot hub), throttled sampling when minimized, non-concurrent GC, trimmed broker service, and x64 MSI installer |

### Not finished yet

- Dashboard and Portable Apps pages are deferred and hidden from navigation.
- Stopped-application actions (graceful close, restart, uninstall).
- Broader validation across GPU drivers/vendors, remote sessions, virtual adapters, High Contrast, 150–200% scaling, Snap Layouts, and screen readers.
- Authenticode release signing and multi-session/RDP dynamic broker session routing.

---

## How it works

```mermaid
flowchart TD
  A["Windows collectors"] --> C["Capture pipeline"]
  B["Optional ETW broker"] --> C
  C --> D["Application snapshots"]
  D --> E["WinUI views"]
  D --> F["Local history queue"]
  F --> G["SQLite"]
```

### What happens when a collector stalls?

The [capture pipeline](src/MonitoringXS.Application/MonitoringCapturePipeline.cs) enforces a deadline for each source. [Pipeline tests](tests/MonitoringXS.Application.Tests/MonitoringCapturePipelineTests.cs) cover slow collectors, cancellation and recovery on the next cycle.

In the [26 July 2026 Windows 10 run](docs/PERFORMANCE.md#2026-07-26-gpu-stabilization-rerun), UI Automation recorded **90 responsive samples out of 90**. CPU usage averaged **0.67% and 0.64%** across two 30-second intervals after warm-up. These figures describe a single machine running the WinUI Debug harness. The report also documents gaps in GPU coverage.

### Runtime components

1. **Single capture runtime:** `MonitoringRuntime` collects immutable snapshots and pushes them to `MonitoringSnapshotHub`; UI views subscribe without starting duplicate collectors.
2. **Unelevated app + restricted broker:** The main app always runs unelevated (`asInvoker`). Physical Disk and Network require kernel ETW, which runs inside `MonitoringXS.PrivilegedEtwBroker` (`LocalSystem`) over a per-user, per-session named pipe protected by explicit ACLs, executable path/ACL checks, and strict v1 JSON framing. See [docs/SECURITY.md](docs/SECURITY.md) and [ADR 0004](docs/adr/0004-privileged-etw-broker-service.md).
3. **Local-only History:** Samples are written asynchronously to `%LOCALAPPDATA%\MonitoringXS\history.db`. The UI reads through `IMetricHistoryStore` and never opens SQLite directly.

### Privileged metrics permission (unsigned beta builds)

Signed broker builds authenticate the app by trusted certificate. Because beta builds are not code-signed yet, the service refuses the unsigned app until an administrator explicitly opts in:

- On first launch, **Allow** triggers a single UAC prompt and writes `HKLM\SOFTWARE\MonitoringXS\PrivilegedMetrics`, `AllowUnsignedClient = 1` (admin-only protected DACL).
- **Not now** keeps CPU, memory, Process I/O, GPU, and History running normally; only Disk and Network stay unavailable.
- Toggle or revoke access anytime in **Settings → Privileged metrics**. Uninstall and major upgrades remove the setting automatically.

Nothing leaves your PC. There is no telemetry or outbound network traffic.

---

## Build from source

```powershell
git clone https://github.com/rezamxs/MonitoringXS.git
cd MonitoringXS
dotnet restore MonitoringXS.sln
# Integration tests build this helper outside the solution, matching CI:
dotnet restore tests/MonitoringXS.ProcessActionTestHelper/MonitoringXS.ProcessActionTestHelper.csproj
dotnet build MonitoringXS.sln -c Release --no-restore
dotnet test MonitoringXS.sln -c Release --no-build
```

Run locally (x64):

```powershell
dotnet run --project src/MonitoringXS.App/MonitoringXS.App.csproj -c Debug -p:Platform=x64
```

### Managing the broker from source

Install (elevated PowerShell):

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Install
```

Check status (unelevated) or remove (elevated):

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Status
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Remove
```

Build the MSI locally (output: `.artifacts\validation\installer-packaging\package`):

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\installer\Build-Installer.ps1" -Configuration Release
```

---

## Project structure

| Project | Role |
| --- | --- |
| `src/MonitoringXS.Core` | Immutable domain models and abstractions |
| `src/MonitoringXS.Application` | Capture runtime, snapshot hub, and use cases |
| `src/MonitoringXS.Platform.Windows` | Discovery, metadata, ETW/PDH readers, broker IPC, and process actions |
| `src/MonitoringXS.Collectors` | Metric sampling, rate calculation, and application aggregation |
| `src/MonitoringXS.Storage` | SQLite history store and JSON settings/override stores |
| `src/MonitoringXS.DesignSystem` | Precision Glass design tokens |
| `src/MonitoringXS.App` | WinUI 3 views, view models, and English/Persian resources |
| `src/MonitoringXS.PrivilegedBroker` | Optional `LocalSystem` kernel ETW broker service |
| `src/MonitoringXS.ElevatedHelper` | Deliberate stub reserved for future allowlisted elevated operations |

Architecture boundaries are enforced by `MonitoringXS.ArchitectureTests` (`ArchUnitNET`). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

---

## Documentation

- [Product specification](docs/PRODUCT_SPEC.md) · [Architecture](docs/ARCHITECTURE.md) · [Metric semantics](docs/METRICS.md)
- [Application attribution](docs/APPLICATION_ATTRIBUTION.md) · [Performance](docs/PERFORMANCE.md) · [Design system](docs/DESIGN_SYSTEM.md)
- [Security](docs/SECURITY.md) · [Privacy](docs/PRIVACY.md) · [Windows installer](docs/INSTALLER.md)
- [Development setup](docs/DEVELOPMENT.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Engineering style](docs/ENGINEERING_STYLE.md)
- [Changelog](CHANGELOG.md) · [Archived notes](docs/archive/README.md)

## Status and releases

Public beta (`main`). Pushing a `v*` tag automatically verifies version alignment with `installer/InstallerVersion.props`, builds the x64 MSI, and publishes a GitHub pre-release via [release.yml](.github/workflows/release.yml).

## Contributing & feedback

- **Bugs:** [Bug Report](https://github.com/rezamxs/MonitoringXS/issues/new?template=bug_report.yml)
- **Feature ideas:** [Feature Request](https://github.com/rezamxs/MonitoringXS/issues/new?template=feature_request.yml)
- **Security vulnerabilities:** follow [SECURITY.md](SECURITY.md) — never disclose security issues in public issues.

See [CONTRIBUTING.md](CONTRIBUTING.md) and [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) before opening a pull request.

## Third-party notices and license

Third-party package and font attributions are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

[MIT License](LICENSE) — created and maintained by [rezamxs](https://github.com/rezamxs).
