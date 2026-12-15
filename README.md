# MODARA · AI Modding Launcher

An early desktop foundation for planning game mods with external AI tools. The current application is a **demonstration shell**: it has a dark Avalonia UI, navigation, a demo Minecraft catalog entry, persistent project drafts, and a local brief-generation example. Startup loads validated local settings and reports startup errors in the UI. It does not connect to an agent, inspect a game installation, create a mod, build, or install anything.

## Run

Requirements: Windows 10/11 and .NET 10 SDK. Avalonia 12.2.1 targets .NET 10; the project was bootstrapped with the official `avalonia.mvvm` template. Restore and launch:

```powershell
dotnet restore src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet run --project src/Modnex.Launcher/Modnex.Launcher.csproj
```

Use **Create mod project** to open Projects, where you can create a draft, select a saved project, edit its name/description, and refresh the persisted list. Records are stored at `%LOCALAPPDATA%\MODARA\modara.db`. Drafts currently use the illustrative Minecraft catalog key; workspace selection and project folder creation are not implemented. Use **Generate demo brief** to see an explicitly illustrative AI brief. App settings are stored separately at `%LOCALAPPDATA%\MODARA\settings.json`.

## Repository

- `src/Modnex.Launcher/` — Avalonia desktop app and MVVM presentation layer.
- `docs/` — product, architecture, safety, and delivery notes.
- `docs/decisions/` — architecture decision records.

## Status

The app currently has one shell view; the sidebar changes the active section label and provides initial navigation affordances. The Dashboard and Projects page load persisted project records and support create/list/update. The reviewed Core/Game/Workspace/AI/Pipeline contracts and most of the SQLite schema remain preparation. Provider integrations, game discovery, workspace binding, project folder creation, agent execution, build/test/install pipelines, settings editing and localization are future work. Thirteen automated tests cover settings, project persistence/migration and view-model behavior. Read [the roadmap](docs/ROADMAP.md) before treating any planned capability as available.

## Development

Keep presentation in view models, keep provider/game-specific behavior behind focused application boundaries, and mark sample data and unavailable integrations clearly. See [contributing](docs/CONTRIBUTING.md), [architecture](docs/ARCHITECTURE.md), and [testing](docs/TESTING.md).
