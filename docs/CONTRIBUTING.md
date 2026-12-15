# Contributing

## Structure and code

Keep XAML focused on presentation and bind behavior to view models/use cases. Keep provider and game-specific logic outside views. Add dependencies only when a concrete feature needs them. Use async APIs for I/O and long-running work, cancellation where useful, and user-readable error states with diagnostic details in logs. Avoid giant view models as modules grow; split around actual responsibility.

## Changes

Describe behavior and status truthfully. Update relevant docs and ADRs when boundaries, persistence, security, or supported-game claims change. Keep sample data visibly sample. Do not commit credentials, user game paths, generated binaries, or real mod files. Review `git diff` before commit.

## Local commands

```powershell
dotnet restore src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet build src/Modnex.Launcher/Modnex.Launcher.csproj
dotnet run --project src/Modnex.Launcher/Modnex.Launcher.csproj
```

Automated test projects and CI are not set up yet; add them alongside the first persisted use case rather than claiming coverage prematurely.
