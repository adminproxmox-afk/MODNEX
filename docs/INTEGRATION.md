# Integration and shared contracts

## Data flow

```mermaid
sequenceDiagram
    actor User
    participant UI
    participant PM as Project Manager
    participant WS as Workspace Manager
    participant PE as Prompt Engine
    participant AM as AI Agent Manager
    participant Agent
    participant GA as Game Adapter / Tools
    participant MP as Mod Pipeline
    User->>UI: Select project, game, idea, provider
    UI->>PM: Create/load project
    PM-->>UI: ModProject (identity, GameTarget, optional WorkspaceId, status)
    opt User selects a workspace
        UI->>WS: Validate selected folder
        WS-->>UI: WorkspaceId and local display path
        UI->>PM: Attach WorkspaceId
    end
    UI->>PE: User idea + verified game/skills context
    PE-->>UI: TaskBrief preview + open questions
    User->>UI: Approve one brief and context revision
    UI->>AM: StartAsync(BriefReference)
    AM->>WS: Resolve current project binding
    AM-->>UI: AgentRunHandle before streaming
    AM->>Agent: AgentRunRequest with resolved BriefSnapshot
    Agent-->>AM: Request specific action
    AM->>UI: Request approval for exact action and expiry
    UI-->>AM: Approval decision
    AM->>GA: Dispatch only after policy, approval and capability checks
    GA->>WS: Perform scoped file operation under policy when needed
    GA-->>AM: Action result
    AM-->>Agent: Sanitized outcome
    Agent-->>AM: Events and artifact references
    AM-->>UI: Run events/status
    UI->>MP: Explicit build/test/install request
    MP-->>UI: Common result with stage-specific test or install evidence
```

This is the target sequence; current code does not execute it. Security/approval policy must mediate filesystem, process, network and install actions even when initiated by an agent.

## Parallel contract reviews

[FND-01](reviews/FND-01-reconciliation.md) reconciles the supplied DAN-01 review and [VOV-01](reviews/VOV-01-contract-review.md). The following describes the C# contracts prepared for joint review. Service obligations below apply to future implementations. The launcher still uses its in-memory demo.

## Project, workspace and discovery

- [Projects](../src/Modnex.Launcher/Core/Contracts/Projects.cs) carry `GameTarget` and optional `Guid? WorkspaceId`. Save and preview draft metadata without a workspace. Block agent runs, pipeline execution and file writes until a current binding exists.
- [Workspace Manager](../src/Modnex.Launcher/Core/Contracts/Workspace.cs) accepts a root from the local picker via `BindAsync`. Show `WorkspaceBinding.DisplayPath` locally and attach its ID through `BindWorkspaceAsync`. Rebinding creates a fresh binding and invalidates prior approvals. Moving files is a separate action.
- `OperationScope` correlates operation, project, workspace and optional run IDs. Resolve the binding against the project and trusted operation record at use time. Each read/write must check access, operation kind, arguments, expiry, relative path and content under one controlled boundary. Caller-supplied IDs and checks made before access confer no rights.
- [Discovery](../src/Modnex.Launcher/Core/Contracts/GamesAndPipeline.cs) receives an `IReadOnlyGameFolder` scoped by the local access layer to one explicit selection. Only known metadata under that root is readable. The handle expires after the request. Results carry observed targets, evidence and diagnostics. Discovery grants no write or install permission. The Minecraft skeleton reports Unsupported without reading the folder.

## Target and pipeline

Share the exact `GameTarget` across project, prompt, capability evidence and pipeline operation. An omitted loader means `Unspecified`. Only `Selected` accepts a nonblank stable key and optional version. `NotApplicable` requires adapter confirmation. The adapter validates applicable edition and loader version. Execution requires a game version. Before each stage, compare trusted evidence with the current project target, requested operation, adapter version and capability schema v1 using `IsVerifiedFor`. Only Verified qualifies. Refresh evidence on changes.

| [Pipeline](../src/Modnex.Launcher/Core/Contracts/Pipeline.cs) | Input in addition to PipelineOperation | Output |
|---|---|---|
| Build | Source revision | PipelineResult |
| Test | Exact package and test profile | TestResult with counts and report reference when available |
| Install | Exact package, installation ID, change plan hash and approval ID | InstallResult with installation evidence and rollback outcome when applicable |

`PipelineOperation` keeps the scope, capability snapshot (including stage and target) and timestamps. The shared `PipelineResult` carries only operation ID, terminal status, diagnostics and artifacts. Use empty arrays for missing output. `ArtifactRef` binds an immutable ID to kind, workspace-relative path and lowercase hexadecimal SHA-256. Recheck bytes against the reviewed hash before test or install.

Record the request and its outcome by operation ID. Retry with the same ID and identical inputs returns the recorded outcome or recovery state. Reject changed inputs under an existing ID. Capture an undo manifest before the first install write. After partial failure or cancellation, preserve both the original status and the independent recovery outcome. Only verified installation establishes Installed. A successful build and required tests must identify the same artifact before ReadyForReview.

## Brief, run and approval

[BriefSnapshot](../src/Modnex.Launcher/Core/Contracts/PromptAndSkills.cs) freezes the brief and resolved context, including provider, target, skill pins, enforced constraints and capability evidence. Persist this payload with the run. The v1 SHA-256 input is the UTF-8 System.Text.Json default serialization of the ordered fields `SchemaVersion`, `briefId`, `revision`, `Brief`, `Context`. Preserve array order and use UTC. Changing the serialization requires versioning. Any brief or context change requires a new revision and review.

[Agent Manager](../src/Modnex.Launcher/Core/Contracts/Agents.cs) accepts a `BriefReference`, checks the approved revision and hash against trusted storage, resolves the current binding and passes the exact snapshot with a manager-created run ID to the provider. Watch typed events via `WatchAsync`, request cancellation via `CancelAsync` and obtain the terminal result via `WaitForResultAsync`. Cancelling a watcher only stops that subscription. The manager owns normalized events and terminal state. MVP has no restart resume.

Treat provider tool requests as untrusted input. [ApprovalRequest](../src/Modnex.Launcher/Core/Contracts/SecurityAndLogging.cs) hashes schema v1, action and expiry, including operation scope, kind, target and ordered arguments. Include content, package and plan hashes where applicable. `ApprovalDecision.Matches` compares the digest, decision and expiry. The executor must also validate the trusted record, live policy, scope and replay state. Deny process, network and write operations by default. Provider access requires the separate DAN-05 security review.

Use typed outcomes for expected errors, sanitized diagnostics for failures and cancellation tokens on asynchronous calls. Record terminal cancellation even when execution is interrupted. Translate unexpected provider and infrastructure exceptions at the application boundary.
