# DAN-01 contract merge

- Task owner: Daniil.
- Human author of code edits: unconfirmed; changes prepared by assistant session at Daniil's request.
- Date: 2026-12-15.
- Task ID: DAN-01 / shared FND-01.
- Goal: apply the approved cross-owner contract direction to shared types and documentation.
- Work completed: replaced path-in-project DTO with optional WorkspaceId; introduced shared GameTarget/LoaderSelection; scoped capability evidence to target+operation; added read-only discovery scope; defined operation-specific pipeline requests/results, brief snapshot/context, typed skill refs, run session/events, tool request digest and expiring approval grant. Updated the Minecraft skeleton to report planned/unsupported without scanning. Updated integration sequence and SQLite schema draft.
- Files changed: `src/Modnex.Launcher/Core/Contracts/{Projects.cs,Workspace.cs,GamesAndPipeline.cs,PromptAndSkills.cs,Agents.cs,SecurityAndLogging.cs}`, `src/Modnex.Launcher/GameSystems/MinecraftAdapterSkeleton.cs`; `README.md`; `docs/{AI_AGENTS.md,ARCHITECTURE.md,CHANGELOG.md,DATABASE.md,GAME_ADAPTERS.md,INTEGRATION.md,MOD_PIPELINE.md,README.md,ROADMAP.md,SECURITY.md,SKILLS_SYSTEM.md,TASKS.md,TESTING.md,WORKSPACE.md}`; `docs/data/schema-draft.sql`; `docs/decisions/0005-shared-module-contracts.md`; `docs/modules/{ai-agent-manager.md,game-registry.md,minecraft-adapter.md,mod-pipeline.md,project-manager.md,prompt-engine.md,security.md,skills-manager.md,workspace.md}`; `docs/reviews/{DAN-01-contract-review.md,FND-01-reconciliation.md,VOV-01-contract-review.md}`; `docs/team/daniil/{TASKS.md,WORKLOG.md,entries/2026-12-15-dan01-contract-merge.md}`; `docs/team/vova/{TASKS.md,WORKLOG.md,entries/2026-12-15-vov-01-contract-signoff.md}`.
- Technical decisions: exact choices are recorded in `docs/reviews/FND-01-reconciliation.md`. These are contracts only; there are no workspace, provider, approval, SQLite or pipeline implementations. One-shot run events are the foundation shape; persistence/resume are deferred.
- Checks: `dotnet build Modnex.slnx --no-restore` succeeded with 0 warnings and 0 errors. `schema-draft.sql` executed successfully against in-memory SQLite. No automated C# test project exists; no runtime workflow tests were run.
- Result: DAN-01/FND-01 contract review complete. Follow-on implementation remains assigned to DAN-02/03/05/06 and VOV-03/04/05/06.
- Problems: no implementation enforces validation, approval digest, workspace access or capability freshness yet.
- Next steps: Daniil takes DAN-02 and DAN-05; choose first SQLite approach in DAN-03. Vova owns the game-specific follow-ups.
