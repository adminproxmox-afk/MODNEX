# Testing strategy

## Desktop UI checks

Run `dotnet run --project tests/Ui.Checks` with .NET 10. The [console harness](../tests/Ui.Checks/Program.cs) uses Avalonia.Headless 12.2.1 in the test project only. It renders the real shell without opening desktop windows and checks the eight pages, focus, keyboard navigation, draft revisions, preferences, search, offline guides and resizing at 1280×820 and 900×620. No provider or game is started.

## Asset manifest checks

Run `dotnet run --project tests/AssetManifest.Checks` from the repository root with .NET 10. The [checks](../tests/AssetManifest.Checks/Program.cs) exercise the embedded sample, JSON round trips, malformed entries, path and size limits, credit and license metadata, transformation hashes, inventory projection, cancellation, session isolation and editor navigation. They use no real asset files or network sources.

## Game registry checks

From the repository root with .NET 10, run the [console checks](../tests/GameRegistry.Checks/Program.cs) directly. They use the launcher project and add no package dependencies. A failed check exits with a nonzero code.

```powershell
dotnet build Modnex.slnx
dotnet run --project tests/GameRegistry.Checks --no-build
```

These cover registry integrity, the Minecraft target matrix, unsupported versions, missing adapters, malformed reports, cancellation and comparison state in the Games view model. They do not launch a game or exercise the installer.

## Planned layers

- Core unit tests: project state transitions, brief validation, capability selection, path policy.
- Infrastructure tests: SQLite migrations/repositories in temporary databases; provider protocol parsing using fixtures, never real credentials by default.
- Adapter contract tests: declared version support, unsupported inputs, build/test outcomes and failure cases.
- UI tests: navigation, empty/loading/error states, keyboard access, narrow-window layout and demo labeling.
- End-to-end tests: opt-in environment with disposable workspace and known game fixture; no writes to a personal installation.

Test cancellation, malformed provider output, permission denial, disk-full/IO failures, path traversal and recovery. Keep user-facing “connected/supported/complete” states tied to observable checks. A future CI pipeline should restore/build/test on Windows and publish artifacts only from reviewed release workflows.
