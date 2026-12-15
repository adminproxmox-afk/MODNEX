# ADR 0006: Startup, configuration and logging

- Status: accepted for the current foundation
- Date: 2026-12-15
- Owner: Daniil (human task owner confirmed; implementation authored in assistant session)

## Context

The Avalonia desktop shell needs one composition point, validated settings before the UI depends on them, safe startup/shutdown reporting, and an `IAppLogger` implementation. The service graph is still small and no persistent store/provider is implemented.

## Options considered

1. Add Microsoft.Extensions.Hosting and dependency injection now. This provides established lifecycle/DI patterns but adds framework packages before there are hosted workers or a meaningful registration graph.
2. Keep explicit composition in the executable. This is easy to inspect and test while there are only a few services, but requires deliberate wiring as the graph grows.
3. Add a custom service container. Rejected because it duplicates framework work without a concrete need.

For settings, use either a versioned local JSON file or environment variables only. JSON supports user preferences and can be validated; environment variables alone are not a user settings store. For logging, use configured `System.Diagnostics.Trace` listeners now or add a structured logging backend. The latter is deferred until persistence/diagnostic requirements are concrete.

## Decision

- `Program` is the composition root and explicitly creates `TraceAppLogger` and `LauncherRuntime`.
- `LauncherRuntime` loads configuration before constructing the UI and coordinates lifecycle startup/shutdown. Add framework DI when concrete services justify it; do not create a custom container.
- Settings are stored at `%LOCALAPPDATA%/MODARA/settings.json` (ApplicationData fallback where LocalApplicationData is unavailable). A missing file means defaults. A malformed, unreadable, or unsupported file is surfaced in a safe startup error window. Saving validates first and replaces via a temporary file.
- `TraceAppLogger` writes through configured `System.Diagnostics.Trace` listeners, redacts properties with sensitive key names, strips line breaks, and records exception type only. It does not create a persistent file.
- `.NET 10` test execution uses Microsoft.Testing.Platform selected by the root `global.json`.

## Consequences and limits

- Startup errors are visible, and shutdown failures produce a nonzero process exit code.
- Current settings support schema version 1, English UI label and dark theme; the UI displays these values but does not yet edit/save them.
- Default settings are not written until an explicit save occurs.
- Logging redaction is key-based. Callers must not put secrets or personal data in messages or properties under innocuous keys. Trace output depends on configured listeners and may not persist.
- The runtime lifecycle currently has no hosted background services. No database, provider, or event bus is introduced.

## Verification

The configuration test project covers defaults, validation codes, JSON round trip and malformed input. See `docs/TESTING.md` and Daniil's DAN-02 work entry.
