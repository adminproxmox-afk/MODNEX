# Workspace Manager

- Owner: Daniil.
- Current: no filesystem operations; demo project names are in memory.
- Contracts: `WorkspaceBinding`, `OperationScope`, `IWorkspaceManager`. The manager binds the selection, resolves the current binding and controls each read/write.
- Security boundary: canonicalized project-root access, relative artifact paths, traversal/reparse-point defense, explicit approvals for overwrites and outside-root access.
- Open: root selection UX, junction/symlink policy, cleanup, backups and process isolation.
- Acceptance: path policy tests include traversal, absolute paths, links, races and denied access on Windows.
