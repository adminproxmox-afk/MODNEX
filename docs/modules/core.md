# Core

- Owner: Daniil; cross-boundary changes jointly reviewed.
- Current: Avalonia `App`/`Program` startup and `MainViewModel`; no application lifecycle coordinator, dependency composition, configuration layer, event bus, or production logger.
- Draft contracts: `IAppLogger` and general contracts in `Core/Contracts`.
- Dependencies: Core should not depend on Avalonia or provider-specific libraries. UI calls application use cases.
- Next: choose composition root/dependency registration, configuration source and logging implementation in an ADR. Prefer framework-supported DI at the composition root instead of a custom dependency-management abstraction. Avoid inventing a general event bus until concrete consumers need it.
- Acceptance: startup/shutdown errors are surfaced, config validated, logs redact secrets, and service construction is testable.
