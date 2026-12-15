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
    PM-->>UI: ModProject (identity, game key, status)
    UI->>WS: Prepare approved workspace
    WS-->>UI: WorkspaceContext (root + allowed relative paths)
    UI->>PE: User idea + verified game/skills context
    PE-->>UI: TaskBrief preview + open questions
    User->>UI: Approve brief and permissions
    UI->>AM: AgentRunRequest
    AM->>Agent: Provider-specific run (future)
    Agent-->>GA: Structured tool requests (future; policy checked)
    GA-->>Agent: Capability/action results
    Agent-->>AM: Events and artifact references
    AM-->>UI: Run events/status
    UI->>MP: Explicit build/test/install request
    MP-->>UI: PipelineResult + diagnostics/artifacts
```

This is the target sequence; current code does not execute it. Security/approval policy must mediate filesystem, process, network and install actions even when initiated by an agent.

## Shared payloads

The first C# draft lives under `Core.Contracts`: `ModProject`/`CreateProjectRequest`, `WorkspaceContext`, `PromptContext`/`TaskBrief`, `AgentRunRequest`/`AgentEvent`, `GameCapabilities`, `ModBuildRequest`/`PipelineResult`, `ApprovalRequest` and asset descriptors. `Guid` identifiers and `CancellationToken` on async APIs are used consistently. Workspace paths should be treated as sensitive and relative artifact paths should be preferred.

## Unresolved contract questions

- Should `IProjectManager.CreateAsync` accept a user-selected root or only a validated workspace id?
- Are provider events persisted by AI manager, event store, or Project Manager?
- How are structured tool requests represented and authorized before execution?
- Is `DetectInstallationAsync` a read-only optional capability with explicit user-selected roots?
- Should builder/tester/installer share a common pipeline interface or remain separate use cases?
- Which errors use typed result unions versus exceptions for infrastructure faults?
- How are skill source, trust, and version pins recorded with a run?
- What logging backend and secret-redaction policy will implement `IAppLogger`?

Do not implement provider execution based on this draft until the owners resolve the relevant questions and security boundary.
