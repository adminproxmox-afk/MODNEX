# Technology stack

| Choice | Use | Reason / current status |
|---|---|---|
| C# / .NET 10 | Desktop application | .NET 10 SDK 10.0.203 and runtime are installed in the development environment. |
| Avalonia 12.2.1 | Desktop UI | Cross-platform XAML UI; official MVVM template restored successfully against `net10.0`. |
| CommunityToolkit.Mvvm 8.4.2 | View-model helpers | Source generators reduce property/command boilerplate; currently used by the shell. |
| System.Diagnostics.Trace | Initial logging | Uses configured trace listeners with key-based secret redaction; no file backend is configured by the app. |
| System.Text.Json | Settings | Versioned local JSON configuration with validation and atomic replacement. |
| xUnit v3 / Microsoft.Testing.Platform | Unit tests | Covers initial configuration behavior; runner selected in root `global.json` for .NET 10 SDK. |
| Fluent2Theme / Inter | UI theme and type | Included by template for a consistent dark desktop shell. |
| Microsoft.Data.Sqlite 10.0.16 | Local SQLite provider | First-party ADO.NET provider, compatible with this .NET 10 app; direct parameterized SQL avoids adding an ORM before the repository model warrants one. |
| Git | Versioning | Repository is already a Git checkout. |

Compatibility was checked against the installed SDK and a successful Avalonia template package restore. Official references: [Avalonia getting started](https://docs.avaloniaui.net/docs/get-started/) and [supported platforms](https://docs.avaloniaui.net/docs/supported-platforms). NuGet restore requires network/package source access. Package versions should be reviewed and pinned deliberately during upgrades. No change from the requested framework was needed.
