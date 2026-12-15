# Project Manager

- Owner: Daniil.
- Current: dashboard `ObservableCollection<string>` samples and in-memory `CreateProject` command only; no persistent domain model or project folder creation.
- Approved contract direction: `ModProject` carries a `GameTarget` and nullable `WorkspaceId`. A draft without a valid workspace may be saved; execution requires a current binding.
- Types: `ModProject`, `ProjectStatus`, `CreateProjectRequest`, `UpdateProjectMetadataRequest`, `IProjectManager` in `Core/Contracts/Projects.cs`.
- Depends on: Workspace Manager binding lookup and data/migration decisions.
- Next: implement validation and allowed status transitions, persist lifecycle metadata, handle rename/archive/recovery without deleting user files.
- Acceptance: repository and use-case tests cover duplicate names, invalid inputs, storage failures and status transitions.
