# Project Manager

- Owner: Daniil.
- Current: `Core/Projects/ProjectManager` validates project metadata and status transitions; `Infrastructure/Data/SqliteProjectRepository` persists project records. The dashboard and Projects page still use demo `ObservableCollection<string>` data; UI integration is a separate Vova-owned follow-up. No project folders are created.
- Approved contract direction: `ModProject` carries a `GameTarget` and nullable `WorkspaceId`. A draft without a valid workspace may be saved; execution requires a current binding.
- Types: `ModProject`, `ProjectStatus`, `CreateProjectRequest`, `UpdateProjectMetadataRequest`, `IProjectManager` in `Core/Contracts/Projects.cs`.
- Depends on: Workspace Manager binding lookup and data/migration decisions.
- Validation: trimmed name is 1–120 chars, Unicode-normalized names are unique without case sensitivity, game keys use ASCII letters/digits plus `.`, `_`, or `-`, and description is capped at 4,000 chars. Draft targets may be incomplete; moving into planning/execution requires a complete target. Execution/review/install states also require an available workspace binding. Workspace selection is not wired yet, so current UI-created projects must remain drafts without a workspace.
- Transitions: Draft → Planning/Archived; Planning → InProgress/Archived; InProgress → BuildFailed/ReadyForReview/Archived; BuildFailed → InProgress/Archived; ReadyForReview → InProgress/Installed/Archived; Installed → InProgress/Archived; Archived is terminal. Projects after Draft keep a complete target, and execution cannot change its workspace binding.
- Storage: immutable migrations in `Infrastructure/Data/Migrations`, `PRAGMA user_version`, transactional update, pre-upgrade SQLite backup and failure rollback; see ADR 0007. Projects only store workspace IDs; records never create or delete workspace files.
- Next: connect the Vova-owned UI to the manager, then implement workspace binding persistence and current-binding validation before enabling execution states.
- Acceptance: repository and use-case tests cover duplicate names, invalid inputs, storage failures and status transitions.
