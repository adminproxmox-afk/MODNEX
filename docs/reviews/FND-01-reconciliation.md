# FND-01 contract reconciliation

- Status: **Contract direction and DTO shape implemented; review task complete.**
- Date: 2026-12-15.
- Inputs: [DAN-01 review](DAN-01-contract-review.md) and the latest [VOV-01 review](VOV-01-contract-review.md).
- Decision record: Daniil confirmed the proposals and reported that Vova also confirmed them. The attached VOV review says its original author is unconfirmed; this note records the sign-off as relayed by Daniil, without attributing the attachment's authorship.

## Agreed contract choices

| Area | Agreed shape | Code/docs |
|---|---|---|
| Project/workspace | Optional `Guid? WorkspaceId` for drafts; require a live binding for execution. Canonical root stays local; ID is lookup only. | `Projects.cs`, `Workspace.cs`, schema draft |
| Game target | One `GameTarget`; loader is `Unspecified`, adapter-confirmed `NotApplicable`, or `Selected`. No sentinel `none` key. | `Projects.cs` |
| Capability evidence | One `GameCapabilities` per exact target and `GameOperation`; include support state, adapter/schema version, check time, limitations and diagnostics. | `GamesAndPipeline.cs` |
| Discovery | Optional `IGameInstallationDiscovery` accepts one scoped read-only selected folder. Discovery never grants write/install rights. | `GamesAndPipeline.cs` |
| Pipeline | Separate Build/Test/Install requests. Common `PipelineResult`; test/install have stage-specific results. Artifacts carry ID, relative path and SHA-256. Install binds artifact, destination, plan digest and approval ID; rollback is explicit. | `GamesAndPipeline.cs` |
| Brief and skills | `TaskBrief` separates user constraints from enforced constraints. `ApprovedBriefSnapshot` pins brief and resolved context by ID/revision/hash and approval metadata. Skills resolve against full `GameTarget` and are pinned by source/version/hash/trust. | `PromptAndSkills.cs` |
| Agent run | Request contains project/workspace/provider and the approved snapshot. Manager creates run ID and returns a one-shot event stream plus terminal result. Resume is deferred. | `Agents.cs` |
| Tool approval | Typed operation request, canonical digest, operation-bound expiring grant, controlled executor, typed audit fields. | `SecurityAndLogging.cs`, `Workspace.cs` |

## Deferred implementation decisions

These no longer block the contract-review task; they are assigned to later work:

- **DAN-05 / WORK-01:** [threat model](../SECURITY_THREAT_MODEL.md) and [workspace path/recovery policy](../WORKSPACE_PATH_POLICY.md) were jointly approved as design by Daniil (approval relayed in chat on 2026-12-15). Windows reparse-point/path enforcement, approval defaults and digest verification remain future implementation gates; current interfaces do not enforce security.
- **DAN-06:** run/event persistence, retention implementation and any future resume behavior remain deferred; the session contract is approved, but the SQL is still a schema draft only.
- **VOV-03:** first Minecraft edition/version/loader/installation layout. No target is assumed by these contracts.
- **VOV-04 / VOV-05:** real adapter, reproducible project fixture, and integration of exact capability evidence into build/test/install.
- **VOV-06:** full asset source/license/transformation provenance.
- **DAN-02:** application composition, configuration, logging and lifecycle implementation.

## Verification and limits

- `dotnet build Modnex.slnx --no-restore` succeeds with 0 warnings and 0 errors.
- `docs/data/schema-draft.sql` was executed against an in-memory SQLite database and parsed successfully; it is not used by the application.
- No runtime provider, filesystem, SQLite service, game discovery, build, test or install implementation was added. The verification scenarios in the owner review remain acceptance tests for those later implementations.
- No automated C# test project exists yet.
