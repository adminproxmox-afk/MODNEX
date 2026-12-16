# MODARA · AI Modding Launcher

An early desktop foundation for planning game mods with external AI tools. The application is a **demonstration shell** with dedicated sections for Dashboard, Games, Projects, AI Studio, AI Agents, Skills, Settings, and Documentation. Projects use local SQLite metadata persistence; asset manifests and most other pages remain local demo/session data. The Minecraft catalog reports a **planned** Java Edition 1.20.1 / Forge 47.4.28 target. Nothing here connects to an agent, inspects an installation, creates a real mod project, or runs build/test/install operations inside the launcher.

## Run

Requirements: Windows 10/11 and .NET 10 SDK. Restore and launch:

```powershell
dotnet restore src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet run --project src/Modnex.Launcher/Modnex.Launcher.csproj
```

Use **Create mod project** to open Projects and create a draft, select a saved project, edit its name/description, and refresh the persisted list. Records are stored at `%LOCALAPPDATA%\MODARA\modara.db`. Drafts may have an incomplete target and no workspace; folder creation and workspace selection are not implemented. The Forge sample under `fixtures/forge-1.20.1/` is a separate development fixture, not an in-launcher pipeline integration.

## Repository

- `src/Modnex.Launcher/` — Avalonia desktop app, local project persistence, page view models, and UI.
- `fixtures/` — separate sample mod project and artifact verification task.
- `tests/` — launcher test suite plus executable game registry, asset manifest, and UI checks.
- `docs/` — product, architecture, safety, team, and delivery notes.

## Status

Daniil's persistent project metadata work and the reviewed Vova foundation are integrated. The adapter reports planned support only. Provider execution, workspace binding, discovery, real asset processing, launcher build/test/install, and installation safety controls remain future work. Read [the roadmap](docs/ROADMAP.md) before treating any planned capability as available.

## Development

Run the xUnit suite with `dotnet test --solution Modnex.slnx`. Run executable checks with `dotnet run --project tests/GameRegistry.Checks`, `tests/AssetManifest.Checks`, and `tests/Ui.Checks`. Keep presentation in view models, keep provider/game-specific behavior behind focused application boundaries, and mark sample data and unavailable integrations clearly. See [contributing](docs/CONTRIBUTING.md), [architecture](docs/ARCHITECTURE.md), and [testing](docs/TESTING.md).
