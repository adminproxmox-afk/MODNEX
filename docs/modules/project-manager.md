# Project Manager

- Owner: Daniil.
- Current: dashboard `ObservableCollection<string>` samples and in-memory `CreateProject` command only; no persistent domain model or project folder creation.
- Draft: `ModProject`, `ProjectStatus`, `CreateProjectRequest`, `IProjectManager` in `Core/Contracts/Projects.cs`.
- Depends on: agreed workspace root policy and data/migration decisions.
- Next: validate game/name/path, persist lifecycle metadata, handle rename/archive/recovery without deleting user files.
- Acceptance: repository and use-case tests cover duplicate names, invalid inputs, storage failures and status transitions.
