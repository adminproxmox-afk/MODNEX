# VOV-01 contract review

> **Repository status update (2026-12-15):** Daniil reports that Vova confirmed the proposed shared DTO direction. The contract merge is recorded in [FND-01 reconciliation](FND-01-reconciliation.md). This status note does not change the source report's unconfirmed human authorship.

**Status** — REVIEW. The MVP scope below incorporates feedback on DAN-01 and VOV-01. Daniil and Vova review the proposed C# shapes together at [FND-01](../INTEGRATION.md#parallel-contract-reviews). Human author unconfirmed.

**Baseline** — 2026-12-15, `1c1e9f0`, [GamesAndPipeline.cs](../../src/Modnex.Launcher/Core/Contracts/GamesAndPipeline.cs) and the supplied DAN-01 review. Sections 1–5 follow “Questions for Vova” in order.

## Fields for joint review

| Field | MVP requirement | Open at FND-01 · proposed representation |
|---|---|---|
| `WorkspaceId` | Optional on drafts, required for execution. Display the path separately. | Use `Guid?` on the project and create request, required `Guid` on execution requests. Confirm whether to wrap the ID in a dedicated type. |
| `GameTarget.Loader` | Distinguish undecided, inapplicable and selected. | Use a required typed state with conditional key and version. Confirm the wire representation and validation rules below. |
| `GameCapabilities` | Check each operation for the exact target. | Confirm the operation enum, per-operation support states and report version fields. |
| `PipelineResult` | Share only `OperationId`, `Status`, `Diagnostics` and `Artifacts`. | Confirm terminal statuses, hash encoding and composition of test and install results. |
| `AgentRunRequest` | Pin one reviewed brief and context revision. Authorize each action separately. | Confirm the snapshot reference and which fields its digest covers. |

## 1. Workspace selection and authority

**MVP.** Save draft metadata with `WorkspaceId = null`. Allow editing and brief preview. Block agent runs, Build, Test, Install and project file writes until Workspace Manager resolves a valid binding. Enforce this in application services as well as the UI. An unavailable or stale ID also blocks execution.

The user selects and confirms a folder. Workspace Manager retains its canonical root locally and returns an ID plus a display path for the UI. Store only the ID on `ModProject` and pass it to `CreateProjectRequest`. Use **Change folder** to repeat validation and invalidate the previous context and approvals. Moving existing files requires a separate action.

Workspace Manager validates and performs each file operation in one controlled boundary. The ID is a lookup key. Neither a displayed path, a caller-built context nor a previous `IsPathAllowedAsync` result authorizes access. The selected game installation and project workspace are distinct.

## 2. Game target and capability evidence

**MVP.** Share one `GameTarget` across project metadata, capability checks, `PromptContext`, approved context and pipeline requests. Use stable keys and exact version strings. Compatibility ranges belong to the adapter.

**Proposed C# shape for FND-01**

```csharp
public sealed record GameTarget(
    string GameKey,
    string? Edition,
    string? GameVersion,
    LoaderSelection Loader);

public enum LoaderState { Unspecified, NotApplicable, Selected }

public sealed record LoaderSelection(
    LoaderState State,
    string? Key = null,
    string? Version = null);
```

| State | Key and version | Meaning |
|---|---|---|
| `Unspecified` | Both absent | Decision pending. Allow a draft and show a blocking question before execution. |
| `NotApplicable` | Both absent | The adapter confirms that this target uses no loader. |
| `Selected` | Nonblank key, exact version when required by the adapter | Check the chosen combination for the requested operation. |

Reject inconsistent state and field combinations at the contract boundary. A missing loader in legacy draft data maps to `Unspecified`. Loader keys carry real identifiers only. An unknown or missing required edition, game version or loader version blocks execution.

**Proposed capability query.** Use `GetCapabilitiesAsync(GameTarget target, GameOperation operation, CancellationToken cancellationToken)`. For Build, Test and Install, return the target, operation, support state, limitations, diagnostics, `AdapterVersion`, `CapabilitySchemaVersion` and `CheckedAtUtc`. Require `Verified` for that exact pair in addition to action authorization. A verified Build gives no evidence for Test or Install. Recheck when any target field or adapter version changes. Pin the evidence with the reviewed context.

## 3. Build, test and install

**MVP.** Keep `IModBuilder`, `IModTester` and `IModInstaller` separate. Assign an operation ID before each attempt. Keep project, optional run, workspace, target, stage and timestamps in the operation record keyed by that ID.

| Operation | Inputs beyond the operation context | Result |
|---|---|---|
| Build | Source revision or manifest hash | `PipelineResult` |
| Test | Build artifact ID and SHA-256, test profile | `TestResult` with common result and test summary when tests ran |
| Install | Reviewed artifact ID and SHA-256, installation/profile ID, change plan digest and approval reference | `InstallResult` with common result, installation evidence and applicable rollback data |

**Proposed C# shape for FND-01**

```csharp
public sealed record PipelineResult(
    Guid OperationId,
    PipelineStatus Status,
    IReadOnlyList<Diagnostic> Diagnostics,
    IReadOnlyList<ArtifactRef> Artifacts);

public sealed record TestResult(PipelineResult Result, TestSummary? Summary);
public sealed record InstallResult(
    PipelineResult Result,
    InstallationEvidence? Installation,
    RollbackInfo? Rollback);
```

- `PipelineStatus` — Succeeded, Failed, Cancelled, Denied or Unsupported. Report Running and AwaitingApproval as progress. Warnings can accompany success.
- `Diagnostic` — stable code, severity, safe message and optional workspace-relative location.
- `ArtifactRef` — ID, kind, workspace-relative path and required SHA-256 (proposed lowercase hexadecimal). Use empty collections when there is no output. Verify the package hash before testing or installing it.
- `TestSummary` — passed, failed and skipped counts, optional report reference. A skipped suite gives no passing evidence.
- `InstallationEvidence` — destination ID, artifact ID and hash, change manifest reference and verification outcome. Only verified installation sets `Installed`.
- `RollbackInfo` — recovery state, backup or undo manifest reference and recovery diagnostics. Record recovery information before the first write. Preserve the operation outcome across recovery. For example, `Failed` with `Restored` means installation failed and previous files were restored. Report recovery failure explicitly, including after cancellation.

## 4. Read-only discovery

**MVP.** Inspect one explicitly selected folder per request, read-only. The UI passes the selection through the local access service. The adapter receives a scoped read-only root, an optional expected target and a cancellation token. Make detection an optional capability. The current discovery method accepts only a cancellation token.

Look only for known manifests and profile metadata within that root. No automatic drive or home-directory search, access through escaping links, launcher execution, network or writes. If a profile points elsewhere, ask for a separate selection. Cancelling the picker performs no discovery.

Return a typed outcome (`Found`, `NotFound`, `Unsupported`, `AccessDenied`, `InvalidLayout`, `Cancelled` or `Failed`), diagnostics and zero or more candidates. Each candidate includes a local installation/profile reference, display name, observed target fields, evidence source and detection time. Leave unknown fields unset. Show multiple profiles for selection. Compare observed and requested targets before changing project settings. Discovery grants no write or install permission.

## 5. AI Studio and TaskBrief

| Interaction | Fields |
|---|---|
| Edit in the draft | Original idea, `Title`, `Goal`, `Requirements[]`, user constraints, `AcceptanceCriteria[]`, user questions and answers |
| Select through controls | Project, target fields, provider and skills. Re-resolve context and show the resulting changes before approval. |
| Display read-only | Verified capabilities, adapter limitations, enforced constraints, blocking questions and resolution state, provider availability, resolved skill keys/versions/sources/hashes/trust, brief ID and revision, schema and prompt-engine versions |
| Review separately | Requested tools, scope, affected files, approval decisions and expiry. Explain what the provider will receive. |

Keep user constraints separate from enforced rules. Give a blocking question an ID and a source. Editing its text or typing an answer cannot satisfy a missing adapter check. Let users preview and export the structured draft, including unresolved questions and sanitized provenance. Omit secrets, absolute machine paths and reusable authorization data.

**MVP.** Freeze the brief and its resolved context as one approved revision. The agent receives that exact snapshot. Any edit to either part requires a new revision and review. This includes target, provider, skill pins and capability changes. Persist the snapshot with the run.

**Proposed binding for FND-01.** Resolve `BriefId`, `Revision` and `ContentHash` against the stored snapshot before dispatch. The hash covers both brief and context. Reject a stale revision or mismatched digest. Bind each action approval to the operation ID, kind, exact arguments, target, relevant hashes and expiry. A different destination or package requires fresh approval. Brief approval grants no folder-wide access.

## 6. Deferred decisions

- **VOV-03** — choose Minecraft edition, game version, loader and installation layout. The demo adapter provides no verified support.
- **VOV-06** — design asset provenance, including source, license, attribution and transformation history. Keep this out of the first contract. Pipeline artifact hashes identify build outputs independently of the asset manifest.

## FND-01 verification cases

Review the open fields together before editing shared contracts and consumers. Verify draft save without workspace, denied execution with a missing or stale ID, all three loader states, Build supported with Install unsupported, discovery limited to the selected root, package replacement, cancellation after an install write, failed recovery and approval invalidation after context edits.
