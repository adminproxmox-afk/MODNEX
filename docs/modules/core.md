# Core

- Owner: Daniil; cross-boundary changes jointly reviewed.
- Current: `Program` is the composition root and starts `LauncherRuntime`; runtime loads validated JSON configuration and starts/stops the application lifecycle. `TraceAppLogger` implements `IAppLogger`.
- Configuration: `%LOCALAPPDATA%/MODARA/settings.json`; missing file uses defaults; malformed, inaccessible, or unsupported settings show a startup error screen. Saving uses a temporary file and atomic replacement. Current UI displays configured language/theme/project root; editing settings is not wired yet.
- Logging: `System.Diagnostics.Trace` listeners, secret-key redaction, exception type only. No persistent log file is created by this implementation.
- Dependencies: Core should not depend on Avalonia or provider-specific libraries. UI calls application use cases.
- Composition: `LauncherBootstrap` explicitly constructs infrastructure and passes Core contracts/use cases to `LauncherRuntime`; add framework DI when concrete services make registration/lifetime management valuable. Do not introduce a custom general-purpose container.
- Next: wire settings editing, persistent diagnostics, and additional services when their consumers exist. Avoid inventing a general event bus until concrete consumers need it.
- Acceptance: startup/shutdown errors are surfaced, config validated, logs redact secrets, and service construction is testable.
