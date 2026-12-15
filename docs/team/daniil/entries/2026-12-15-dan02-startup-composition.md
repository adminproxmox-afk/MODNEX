# DAN-02 — Startup, configuration and logging

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Human authorship: implementation and this record were prepared in assistant session at Daniil's request; no human code authorship is claimed.
- Status: complete for the agreed foundation scope.

## Work completed

- Added ADR 0006: explicit composition in the Avalonia executable while the service graph remains small; framework DI is deferred until concrete services justify it.
- Added `LauncherRuntime` lifecycle and startup handoff. Settings are loaded and validated before showing the main shell. Shutdown errors are logged and return a nonzero exit code.
- Added versioned JSON settings under the local application data folder. Missing settings use defaults; malformed/inaccessible/unsupported settings produce a user-facing startup error. Save validates and uses temporary-file replacement.
- Added `TraceAppLogger` with line-break sanitization, sensitive-key redaction and exception-type-only output. No persistent file sink was added.
- The settings screen displays language, theme and project root from the loaded config. Settings editing is future work.
- Added four unit tests and selected Microsoft.Testing.Platform for .NET 10 `dotnet test` in `global.json`.

## Checks

- `dotnet restore Modnex.slnx` — succeeded.
- `dotnet test --solution Modnex.slnx --no-restore` — passed 4, failed 0.
- `dotnet build Modnex.slnx --no-restore` — succeeded, 0 warnings and 0 errors.
- `git diff --check` — succeeded; Git only reported expected LF-to-CRLF working-copy notices.

## Limits / follow-up

- Only schema version 1, English and dark theme are accepted; the UI cannot edit or save settings yet.
- Trace persistence depends on host listeners. Secret redaction is property-key based, so callers must not place secrets in free-form messages or innocuous keys.
- No database, background workers, persistent logger, provider or event bus was introduced.
