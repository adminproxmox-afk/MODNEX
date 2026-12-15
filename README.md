# MODARA · AI Modding Launcher

An early desktop foundation for planning game mods with external AI tools. The current application is a **demonstration shell**: it has a dark Avalonia UI, navigation, seeded Minecraft/project content and a local brief-generation example. It does not connect to an agent, inspect a game installation, create a mod, build, test, or install anything.

## Run

Requirements: Windows 10/11 and .NET 10 SDK. Avalonia 12.2.1 targets .NET 10; the project was bootstrapped with the official `avalonia.mvvm` template. Restore and launch:

```powershell
dotnet restore src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet run --project src/Modnex.Launcher/Modnex.Launcher.csproj
```

Open **Projects**, enter a name and press Enter or **Create project**. Dashboard shows the updated list and count. Demo projects last until the launcher closes. **Games** filters the sample Minecraft entry as you type. **Generate demo brief** creates a local example.

## Repository

- `src/Modnex.Launcher/` — Avalonia desktop app and MVVM presentation layer.
- `docs/` — product, architecture, safety, and delivery notes.
- `docs/decisions/` — architecture decision records.

## Status

The sidebar switches between eight sections and collapses to icons in narrow windows. Dashboard, Projects and Games have dedicated views and view models. Data is in memory. SQLite, provider integrations, game adapters, agent execution, workspace isolation, build/test/install pipelines, localization, and automated tests are future work. Read [the roadmap](docs/ROADMAP.md) before treating any planned capability as available.

## Development

Keep presentation in view models, keep provider/game-specific behavior behind focused application boundaries, and mark sample data and unavailable integrations clearly. See [contributing](docs/CONTRIBUTING.md), [architecture](docs/ARCHITECTURE.md), and [testing](docs/TESTING.md).
