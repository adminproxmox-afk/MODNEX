# Testing strategy

The foundation includes `tests/Modnex.Launcher.Tests`, covering settings validation/JSON behavior, project create/list/get/update, duplicate and invalid input, status transitions, storage errors, migration rollback and backup integrity, Dashboard/Projects view-model loading, create/update and error states, and pipeline request/result preflight checks. `GameRegistry.Checks`, `AssetManifest.Checks`, and `Ui.Checks` are executable check projects; run them with `dotnet run --project <project-path>`. Run the xUnit suite with `.NET 10 SDK`: `dotnet test --solution Modnex.slnx`. The root `global.json` selects Microsoft.Testing.Platform for `dotnet test`.

## Planned layers

- Contract validation tests: all `LoaderSelection` state/key/version combinations, incomplete draft targets versus executable targets, capability evidence for one exact target/operation, and SHA-256 digest binding for approved brief and tool requests.
- Core unit tests: project state transitions, brief validation, capability selection, path policy.
- Infrastructure tests: SQLite migrations/repositories in temporary databases; provider protocol parsing using fixtures, never real credentials by default.
- SQLite migration tests: apply embedded migrations to a temporary database; verify version, transactional rollback on failure and online backup integrity. Automated restore UI and full backup restoration are not implemented.
- Adapter contract tests: declared version support, unsupported inputs, build/test outcomes and failure cases.
- UI tests: navigation, empty/loading/error states, keyboard access, narrow-window layout and demo labeling.
- End-to-end tests: opt-in environment with disposable workspace and known game fixture; no writes to a personal installation.

Test cancellation, malformed provider output, permission denial, disk-full/IO failures, path traversal and recovery. For the reviewed contract edge cases, include draft save without workspace, denied execution with missing/stale workspace, Build verified with Install unsupported, read-only discovery scope, package replacement, cancellation after install write, failed rollback, and brief edits invalidating approval. These cases remain acceptance targets and are not all automated yet. Keep user-facing “connected/supported/complete” states tied to observable checks. A future CI pipeline should restore/build/test on Windows and publish artifacts only from reviewed release workflows.
