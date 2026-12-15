# ADR 0005: Establish one shared contract vocabulary for module boundaries

- Status: Accepted (joint direction confirmed by Daniil; Vova sign-off relayed by Daniil)
- Date: 2026-12-15
- Review record: [FND-01 reconciliation](../reviews/FND-01-reconciliation.md)

## Context

The Avalonia starter had a single unstructured set of DTO/interface drafts. Project paths and workspace roots were duplicated; game versions/loader values differed across prompt and pipeline requests; capability status was string-based; and provider events did not bind tool approval to immutable operation arguments. The team needs one vocabulary before independently implementing modules.

## Decision

Keep shared contracts in `Core/Contracts` for the current modular monolith. Use:

- optional workspace ID for draft projects, required binding for execution, with filesystem IO mediated by Workspace Manager;
- one exact `GameTarget` and explicit loader-selection states shared across modules;
- per-target, per-operation capability evidence;
- separate Build/Test/Install request/result types, with artifact ID/hash and explicit rollback evidence;
- immutable approved brief/context snapshots with revision and content hash;
- manager-assigned run/operation IDs, normalized typed provider events, and operation-bound approval grants.

These are contracts only. Providers, database, workspace execution, validation, approval enforcement, game discovery, build/test/install behavior and Windows isolation remain unimplemented.

## Consequences

The UI and adapters can develop against consistent DTOs. The shared contract assembly is currently the Avalonia app project; split projects only when a real dependency boundary is needed. API field changes require joint review. Runtime validation and security guarantees must be implemented and tested before contracts are presented as capabilities. Operation/event persistence, resume, first Minecraft target and detailed asset provenance are deferred to their assigned tasks.
