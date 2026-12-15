# Workspace Manager

- Owner: Daniil.
- Current: no filesystem operations; demo project names are in memory.
- Approved contract direction: `WorkspaceId` resolves to a local canonical root; display path is informational. Workspace Manager validates the user-selected folder and mediates each file operation in the same controlled boundary.
- Types: `WorkspaceBinding`, `BindWorkspaceRequest`, `WorkspaceFileOperationRequest`, `IWorkspaceManager`.
- Security boundary: operation-bound approval grant, project/run scope, relative paths, traversal/reparse-point defense. The old boolean check-then-write API is removed.
- Open for implementation: whether the Workspace Manager owns file IO or delegates internally; junction/symlink policy, cleanup, backups and process isolation. See the [DAN-05 threat model](../SECURITY_THREAT_MODEL.md), pending joint review.
- Acceptance: path policy tests include traversal, absolute paths, links, races and denied access on Windows.
