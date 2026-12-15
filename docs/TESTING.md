# Testing strategy

No automated tests exist in this foundation yet. Do not interpret a successful build as behavioral validation.

## Planned layers

- Contract validation tests: all `LoaderSelection` state/key/version combinations, incomplete draft targets versus executable targets, capability evidence for one exact target/operation, and SHA-256 digest binding for approved brief and tool requests.
- Core unit tests: project state transitions, brief validation, capability selection, path policy.
- Infrastructure tests: SQLite migrations/repositories in temporary databases; provider protocol parsing using fixtures, never real credentials by default.
- Adapter contract tests: declared version support, unsupported inputs, build/test outcomes and failure cases.
- UI tests: navigation, empty/loading/error states, keyboard access, narrow-window layout and demo labeling.
- End-to-end tests: opt-in environment with disposable workspace and known game fixture; no writes to a personal installation.

Test cancellation, malformed provider output, permission denial, disk-full/IO failures, path traversal and recovery. For the reviewed contract edge cases, include draft save without workspace, denied execution with missing/stale workspace, Build verified with Install unsupported, read-only discovery scope, package replacement, cancellation after install write, failed rollback, and brief edits invalidating approval. These cases are acceptance targets; no automated test project exists yet. Keep user-facing “connected/supported/complete” states tied to observable checks. A future CI pipeline should restore/build/test on Windows and publish artifacts only from reviewed release workflows.
