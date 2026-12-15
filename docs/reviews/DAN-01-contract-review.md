# DAN-01 contract review

> **Repository status update (2026-12-15):** Daniil confirmed the recommendations, and reports that Vova confirmed the shared contract direction. The contract DTOs and integration docs have been updated; see [FND-01 reconciliation](FND-01-reconciliation.md). The attached VOV review's author remains unconfirmed.

- Status: **Review started; no shared contract decisions are approved by this note.**
- Task owner: Daniil.
- Human author: unconfirmed; draft prepared in assistant session at Daniil's request.
- Review date: 2026-12-15.
- Scope: Core, Project, Workspace, AI, Prompt/Skills and Security contract draft. Game/pipeline boundary points are listed for Vova's joint review.

## What is already consistent

- Async operations accept `CancellationToken`.
- Project and run identity use `Guid` consistently.
- UI-facing providers expose availability as data; the app does not claim provider connectivity.
- Game capabilities and pipeline diagnostics have shared DTOs rather than UI-specific duplicate models.
- Interfaces are draft-only and no services are wired into the app.

## Issues to resolve before implementing

### 1. Project path vs workspace authority

`ModProject.WorkspacePath` and `WorkspaceContext.RootPath` both represent a path, while `IProjectManager.CreateAsync` receives an unvalidated string. That leaves unclear which component validates/owns the root and when the user has granted access.

**Daniil proposal:** project metadata may persist the selected canonical workspace path (or a stable workspace id if the storage model adopts one); only `IWorkspaceManager` validates and creates an execution context. Treat `WorkspaceContext` as a short-lived authorization snapshot, not proof of permission for arbitrary future operations. Never let a caller construct an authoritative grant by filling `AllowedRelativePaths`.

**VOV-01 proposal received:** persist an optional `WorkspaceId` for a draft, require a valid binding for execution, and keep the canonical root in a local workspace store. Daniil still needs to accept this, choose `Guid` vs a dedicated ID type, and agree how rebinding invalidates scopes/approvals.

### 2. Path authorization is vulnerable to stale checks

`IsPathAllowedAsync(context, path)` returns a boolean. A check followed by a separate file operation can race with path replacement/reparse points; a plain `string` also does not express read/write/delete intent.

**Daniil proposal:** do not expose a check-then-use boolean as the future enforcement API. Route actual file operations through a workspace/tool service that canonicalizes the target and performs the operation under the policy, with an operation kind and run scope. Keep lexical path checks as defense in depth, not authorization by themselves.

**Decision needed:** whether approved operations are executed by a dedicated `IToolExecutor` or Workspace Manager. This is a security/architecture decision and must be resolved before any agent can write files.

### 3. Provider run contract has no clear owner for run identity or terminal result

`AgentRunHandle` exists but neither `IAgentProvider.RunAsync` nor `IAgentManager.RunAsync` returns it. Events require a `RunId`, yet the caller cannot supply or learn it before streaming. The stream also has no typed terminal outcome, persistence/resume semantics, or contract for a provider exception.

**Daniil proposal:** make AI Agent Manager create and return the run/session id before streaming, own the state machine and persist normalized events. Define typed event kinds plus a terminal run result (success, failure, cancellation); providers should map their protocol into this application contract. Keep provider-specific raw payloads out of the shared model and redact secrets before persistence.

**Decision needed:** whether first version needs resume after app restart. If not, explicitly choose in-memory stream plus persisted terminal record/log; do not imply resumability.

### 4. Tool requests and approval are not connected

`AgentRunState.AwaitingApproval` and `IOperationApproval` exist, but no `AgentToolRequest`/execution request links an agent action to approval, operation execution, and audit entry. `ApprovalRequest.Target` and `Rationale` are arbitrary strings and `RunId` alone does not bind an approval to a specific immutable request.

**Daniil proposal:** no provider executes tools directly. Define a typed tool request with an operation id, kind, bounded arguments and run/workspace scope; security validates it, asks approval where policy requires, executes it through a controlled executor, then records the outcome. Approval applies only to the exact request digest/arguments and has a limited lifetime. This proposal needs a threat-model review before implementation.

**Decision needed:** which operations may be preapproved, if any, and whether every process/network action is denied by default for the first provider.

### 5. Prompt/context trust and provenance are under-specified

`PromptContext.Capabilities` and `SkillIds` are caller-supplied string lists. A caller could present unverified capabilities, and the resulting `TaskBrief` carries no schema/prompt version or source references.

**Daniil proposal:** context is assembled by application services from the selected game's adapter report and resolved, version-pinned skills. The brief should retain game/version/loader and skill/version references plus a brief schema/prompt-engine version. User idea remains untrusted data and cannot add permissions or capabilities.

**Decision needed:** agree the brief fields with Vova because AI Studio needs to display and export them; decide what provenance is persisted with a task.

### 6. Project lifecycle operations are incomplete

`IProjectManager` only creates, gets and lists projects. It cannot edit metadata, transition status, archive, or associate a task/run. The free-form `Description` and `ProjectStatus` transitions have no validation rules.

**Daniil proposal:** define explicit use cases for updating metadata and allowed status transitions rather than exposing a generic `Update` that can set any state. Keep filesystem deletion separate from project archive/delete. Add task/run associations when the first persistence model is agreed.

**Decision needed:** minimum first-stage lifecycle and which status is driven by builder/tester evidence. Coordinate visible states with Vova.

### 7. Skills trust state and operation log are weakly typed

`SkillDescriptor.TrustState`, `AgentEvent.Kind`, `LauncherEvent.Name`, and journal `actor/operation/outcome` are strings. Free-form values drift and make auditing/filtering fragile.

**Daniil proposal:** type stable categories/enums where the vocabulary is application-owned; preserve a versioned provider-specific event name only inside a provider adapter. Skill source, version, content hash and trust decision should be recorded distinctly. Keep safe display text separate from structured audit fields.

**Decision needed:** which event taxonomy is truly shared vs owned by each module. Avoid prematurely creating a generic event bus; a persisted agent-run event feed may be sufficient.

## VOV-01 response received (shared boundary)

The latest proposal answers the initial questions with a workspace ID and locally displayed path, a shared exact `GameTarget`, a minimal common pipeline result with stage-specific test/install details, explicit read-only discovery, and an editable brief whose approved revision includes resolved context. The complete proposal is in [VOV-01 contract review](VOV-01-contract-review.md); open decision points are summarized in [FND-01 reconciliation](FND-01-reconciliation.md). Its author is unconfirmed and its own status is pending joint decisions, so these remain proposals.

## Proposed decisions and owners

| Area | Proposal | Owner | State |
|---|---|---|---|
| Workspace authority/path operations | Opaque or validated workspace scope; avoid check-then-use bool for actual authorization | Daniil + Vova for UX boundary | OPEN |
| Run/session/events/result | Manager-created run id; normalized typed events; explicit terminal result | Daniil | OPEN |
| Tool calls/approval | Typed immutable requests; security policy before execution; no provider direct file/process access | Daniil, joint security review | OPEN |
| Game/context/pipeline payloads | Confirm fields and UI states for target Minecraft loader | Vova + Daniil | OPEN |
| Error model and event taxonomy | Typed application errors for expected failures; infrastructure exceptions translated at module boundaries | Daniil + Vova | OPEN |
| Persistence/resume | Decide before SQLite schema is frozen | Daniil | OPEN |

## Completion gate for DAN-01

- Daniil resolves Core/Project/Workspace/AI/Security proposals.
- Vova reviews the UI/Game/Pipeline questions and shared DTOs.
- Open decisions are either resolved or explicitly marked deferred with an owner and blocking milestone.
- One set of C# contracts and `docs/INTEGRATION.md` reflect the agreed shapes.
- The solution builds, with any test impact recorded.

The initial note below recorded review questions before receiving the VOV-01 response. They were reconciled into the DTOs and deferred tasks listed above.

The VOV-01 response and cross-review synthesis are recorded in [VOV-01 review](VOV-01-contract-review.md) and [FND-01 reconciliation](FND-01-reconciliation.md). The attachment itself marks decisions as pending joint review.

## Coordination note

DAN-01 and VOV-01 were parallel reviews of their respective contract areas, followed by the joint sign-off reported by Daniil. They must not depend on each other in sequence; that would create a circular dependency.
