# ADR 0003: Keep the first workflow explicitly demonstrative

- Status: Accepted
- Date: 2026-12-15

## Context

Provider and game-adapter contracts are not implemented. A realistic-looking fake connection or mod result would mislead users about capabilities and permissions.

## Decision

The first brief is deterministic local sample text. Mark provider unavailable and state that no agent ran or game artifact was produced. Project entries remain in memory.

## Consequences

The flow can be reviewed without network, credentials or game installation. It does not validate agent quality or mod compatibility. Revisit when there is a real adapter/provider and observable diagnostics.
