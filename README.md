# MODARA · AI Modding Launcher

An early desktop foundation for planning game mods with external AI tools. The current application is a **demonstration shell**: it has a dark Avalonia UI, navigation, seeded Minecraft/project content and a local brief-generation example. It does not connect to an agent, inspect a game installation, create a mod, build, test, or install anything.

## Run

Requirements: Windows 10/11 and .NET 10 SDK. Avalonia 12.2.1 targets .NET 10; the project was bootstrapped with the official `avalonia.mvvm` template. Restore and launch:

```powershell
dotnet restore src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet run --project src/Modnex.Launcher/Modnex.Launcher.csproj
```

Open **Projects**, enter a name and press Enter or **Create project**. Dashboard shows the updated list and count. Demo projects last until the launcher closes. **Games** searches the local catalog. Edit Minecraft and Forge versions and select **Check compatibility** to see the status of each operation. **Generate demo brief** creates a local example.

In **Projects → Assets**, open Aetherguard Armor to inspect example credits, licenses and processing history. **Edit manifest** validates [asset metadata](docs/modules/asset-pipeline.md) for the current session. No media files are imported.

In **AI Studio**, select a session project and expand **Edit brief details**. AI Agents and Skills change the labels in the preview. The five most recent revisions stay in memory. Navigate with Ctrl+1 through Ctrl+8. **Documentation** includes four offline guides.

## Repository

- `src/Modnex.Launcher/` — Avalonia desktop app and MVVM presentation layer.
- `tests/AssetManifest.Checks/` — asset provenance, validation and editor checks.
- `tests/GameRegistry.Checks/` — [registry and version comparison checks](docs/TESTING.md).
- `tests/Ui.Checks/` — headless navigation, layout and interaction checks.
- `docs/` — product, architecture, safety, and delivery notes.
- `docs/decisions/` — architecture decision records.

## Status

All eight sections have dedicated views and view models. The sidebar collapses to icons in narrow windows. Data is in memory. The [Minecraft adapter](docs/modules/minecraft-adapter.md) reports compatibility only. SQLite, provider integrations, game discovery, agent execution, workspace isolation, launcher build/test/install pipelines and localization are future work. Read [the roadmap](docs/ROADMAP.md) before treating any planned capability as available.

## Development

Keep presentation in view models, keep provider/game-specific behavior behind focused application boundaries, and mark sample data and unavailable integrations clearly. See [contributing](docs/CONTRIBUTING.md), [architecture](docs/ARCHITECTURE.md), and [testing](docs/TESTING.md).
