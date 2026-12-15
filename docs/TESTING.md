# Testing strategy

No automated tests exist in this foundation yet. Do not interpret a successful build as behavioral validation.

## Planned layers

- Core unit tests: project state transitions, brief validation, capability selection, path policy.
- Infrastructure tests: SQLite migrations/repositories in temporary databases; provider protocol parsing using fixtures, never real credentials by default.
- Adapter contract tests: declared version support, unsupported inputs, build/test outcomes and failure cases.
- UI tests: navigation, empty/loading/error states, keyboard access, narrow-window layout and demo labeling.
- End-to-end tests: opt-in environment with disposable workspace and known game fixture; no writes to a personal installation.

Test cancellation, malformed provider output, permission denial, disk-full/IO failures, path traversal and recovery. Keep user-facing “connected/supported/complete” states tied to observable checks. A future CI pipeline should restore/build/test on Windows and publish artifacts only from reviewed release workflows.
