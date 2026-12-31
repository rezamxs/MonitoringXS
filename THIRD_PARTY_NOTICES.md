# Third-Party Notices

Monitoring XS is licensed under the [MIT License](LICENSE). This project builds on the following third-party NuGet packages (declared in [`Directory.Packages.props`](Directory.Packages.props)) and Windows platform components, each governed by its own license.

## Runtime dependencies

- **CommunityToolkit.Mvvm** (`.NET Foundation` / Microsoft) — MIT License
- **Microsoft.Diagnostics.Tracing.TraceEvent** (Microsoft) — MIT License
- **Microsoft.Data.Sqlite** (Microsoft) — MIT License
- **SQLitePCLRaw.bundle_e_sqlite3** (Eric Sink) — Apache-2.0 License (bundles SQLite, Public Domain)
- **Microsoft.WindowsAppSDK** (Microsoft) — MIT License / Windows App SDK License Terms
- **Microsoft.Extensions.DependencyInjection / Logging** (Microsoft) — MIT License

## Build, packaging, and test dependencies

- **WiX Toolset (`WixToolset.Dtf.CustomAction`, `WixToolset.UI.wixext`, `WixToolset.Util.wixext`)** — Microsoft Reciprocal License (MS-RL) / WiX Toolset License
- **xUnit.v3 (`xunit.v3`, `xunit.runner.visualstudio`)** — Apache-2.0 License
- **TngTech.ArchUnitNET** — Apache-2.0 License
- **coverlet.collector** — MIT License
- **Microsoft.NET.Test.Sdk / Microsoft.NETFramework.ReferenceAssemblies** — MIT License

## Fonts and icons

Monitoring XS uses Windows system fonts (`Segoe UI Variable`, `Cascadia Mono`, `Segoe Fluent Icons`, and `Segoe MDL2 Assets`) provided by the operating system. No third-party font files are redistributed in this repository. Application branding icons under `src/MonitoringXS.App/Assets/Branding/` are original project assets.
