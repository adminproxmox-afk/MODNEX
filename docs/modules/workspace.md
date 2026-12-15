# Workspace Manager

- Owner: Daniil.
- Current: no filesystem operations; demo project names are in memory.
- Approved contract direction: `WorkspaceId` resolves to a local canonical root; display path is informational. Workspace Manager validates the user-selected folder and mediates each file operation in the same controlled boundary.
- Types: `WorkspaceBinding`, `BindWorkspaceRequest`, `WorkspaceFileOperationRequest`, `IWorkspaceManager`.
- Security boundary: operation-bound approval grant, project/run scope, relative paths, traversal/reparse-point defense. The old boolean check-then-write API is removed.
- Approved design: Workspace Manager owns mediated IO; local user-selected roots only; deny reparse-point traversal; identity-bound root validation; staged writes/quarantined deletes; no silent recovery purge. See the [DAN-05 threat model](../SECURITY_THREAT_MODEL.md) and [WORK-01 path policy](../WORKSPACE_PATH_POLICY.md). Implementation, Windows race tests, cleanup/recovery UI and process isolation remain open.
- Acceptance: path policy tests include traversal, absolute paths, links, races and denied access on Windows.
