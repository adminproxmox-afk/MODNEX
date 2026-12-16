# Integration and shared contracts

## Current implementation status

The contracts below are the reviewed foundation shape, based on the two owner reviews and Daniil's report that Vova confirmed them. The Vova project files are integrated and both owners reviewed the resulting shared contract and UI/game/pipeline foundation per Daniil's report. The repository contains local SQLite persistence for project metadata, and the Dashboard/Projects UI calls the Project Manager for create/list/update. It does **not** contain workspace storage/execution, provider execution, approval enforcement, game discovery or launcher mod build/install behavior.

## Target flow

```mermaid
sequenceDiagram
    actor User
    participant UI
    participant PM as Project Manager
    participant WS as Workspace Manager
    participant PE as Prompt Engine
    participant AM as AI Agent Manager
    participant Agent as Provider
    participant Sec as Security / Tool Executor
    participant GA as Game Adapter
    participant MP as Mod Pipeline
    User->>UI: Create/edit project, choose target
    UI->>WS: Bind explicitly selected workspace folder (optional for draft)
    WS-->>UI: WorkspaceId + local display path
    UI->>PM: Create/update project metadata
    PM-->>UI: ModProject with GameTarget and optional WorkspaceId
    UI->>GA: Query capability for exact GameTarget + operation
    GA-->>UI: Versioned GameCapabilities evidence
    UI->>PE: Idea + target + verified capability evidence + resolved skills
    PE-->>UI: Editable TaskBrief draft + blocking questions
    User->>UI: Approve immutable brief/context revision
    UI->>AM: AgentRunRequest with WorkspaceId + snapshot
    AM->>Agent: Create run id and execute approved snapshot
    Agent-->>AM: Untrusted typed events and optional ProviderToolCall
    AM->>Sec: Validate tool schema, assign operation ID/scope and calculate digest
    Sec->>User: Request operation-specific approval where policy requires
    User-->>Sec: Approve/deny exact request
    Sec->>WS: Mediate workspace file action within operation boundary
    Sec-->>AM: Tool outcome; journal operation
    UI->>MP: Explicit Build, Test or Install operation
    MP-->>UI: PipelineResult and stage-specific evidence
```

The user-selected project workspace and discovered game installation are separate. Discovery is limited to a scoped, read-only folder selected by the user; its result never authorizes an install. Build/Test/Install require a current capability report for the exact target and operation.

## Shared payloads

All types are in `src/Modnex.Launcher/Core/Contracts/`:

- **Project/target:** `ModProject`, `CreateProjectRequest`, `GameTarget`, `LoaderSelection`. Drafts may omit `WorkspaceId`; execution may not.
- **Workspace:** `WorkspaceBinding` exposes an ID and display-only path. `WorkspaceFileOperationRequest` binds file work to project/workspace/operation/run IDs and a relative path; there is no boolean check-then-write authorization API.
- **Capabilities/discovery:** `GameCapabilities` is evidence for one exact target/operation and carries adapter/schema versions, timestamp, limitations and structured diagnostics. Only complete targets, matching adapter/schema versions and reports without Error diagnostics can be Verified. Optional `IGameInstallationDiscovery` accepts only a `GameDiscoveryRequest` with `IReadOnlyDirectoryScope`. Both owners reviewed the adapter-version contract addition per Daniil's report.
- **Brief/skills:** `TaskBrief` separates user-editable constraints from enforced constraints. `ApprovedBriefSnapshot` pins brief plus resolved context by ID/revision/hash. Skill references include source, version, content hash and trust state.
- **Agent/security:** `AgentRunRequest` carries the approved snapshot and workspace ID. The manager creates a run ID and returns an `AgentRunSession`. Raw provider tool calls are untrusted; the manager validates them and creates scoped `AgentToolRequest`s with operation IDs/digests. An `ApprovalGrant` binds approval to the exact operation/digest/expiry.
- **Agent lifecycle (DAN-06):** the one-shot session stream is single-consumer, ordered by manager-assigned per-run sequence, and ends with exactly one terminal event; `Completion` is authoritative and resolves after stream end. `CancelAsync` is idempotent and cooperative. Typed `AgentFailureCode` plus sanitized host-authored text represents expected failures. Resume is deferred; durable redacted run/event storage is a prerequisite for production providers.
- **Pipeline:** `BuildRequest`, `TestRequest` and `InstallRequest` are separate. `PipelineResult` contains operation ID, terminal status, diagnostics and artifact references. `PipelineRequestValidator` checks stage-specific capability evidence, source/profile/approval identifiers, digests, artifact paths, and result consistency before scheduling. An eventual service must call it and separately verify artifact bytes, workspace binding, capability freshness, and that the approval reference resolves to the exact authorized plan; an ID alone grants no authority.

## Contract rules

- IDs and hashes are identifiers, not permissions. Workspace Manager resolves IDs and mediates filesystem operations.
- Hash strings use lowercase hexadecimal SHA-256. Brief content hash covers a versioned canonical serialization of both editable brief and resolved context. An operation request digest covers the operation kind, tool key, project/workspace/run scope, target and canonical arguments; workspace file digests also include relative path and content hash. Digest calculation/verification is not implemented yet.
- Absolute local paths are display/storage details; they are not sent to a provider in a brief or exported snapshot.
- A capability report is stale when target, requested operation, adapter version or schema changes.
- `LoaderSelection.Unspecified` means a draft needs a decision; `NotApplicable` must come from adapter rules; `Selected` requires a stable loader key. No sentinel key is used for “none”.
- `PipelineStatus` is terminal: Succeeded, Failed, Cancelled, Denied or Unsupported. Running/AwaitingApproval are progress states, not terminal results.
- Artifact identity includes SHA-256. Test/install consume the reviewed artifact ID and matching hash, not a mutable path alone.
- Installation consent binds to exact artifact, destination and change-plan digest. Rollback state is recorded separately from operation outcome.
- The first run stream is one-shot and not resumable. Run/event persistence is required before production provider execution; no provider, persistence or resume implementation exists.
- Skills and provider output never add permissions. Tool requests are validated and authorized independently.

## Open items left for follow-up

- VOV-03/GAME-01: the user-selected Java Edition 1.20.1 / Forge 47.4.28 baseline is recorded. Joint review of the client layout and support matrix remains open; the adapter stays Planned.
- DAN-02/DAN-03: startup/configuration/logging and SQLite decisions are recorded. DAN-04 implements project metadata persistence. Dashboard/Projects integration is in joint review; workspace persistence remains future work.
- DAN-05: [threat model reviewed and jointly approved as design](SECURITY_THREAT_MODEL.md); runtime approval, path, isolation and recovery controls remain release gates. No enforcement exists yet.
- DAN-06: [run/session contract](AI_AGENTS.md) jointly approved; durable redacted run/event persistence, retention and tests remain implementation work. Resume is deferred.
- VOV-04/VOV-05: the sample fixture and registry checks are integrated and the fixture passes with Java 17. Owner review and client testing remain; implement actual adapter and launcher pipeline services separately.
- VOV-06: define full asset license/provenance model; intentionally excluded from this contract slice.

Owner review records: [DAN-01](reviews/DAN-01-contract-review.md), [VOV-01](reviews/VOV-01-contract-review.md), [FND-01 reconciliation](reviews/FND-01-reconciliation.md). Startup composition is in [ADR 0006](decisions/0006-startup-configuration-logging.md); SQLite policy is in [ADR 0007](decisions/0007-sqlite-provider-migrations-backups.md).
