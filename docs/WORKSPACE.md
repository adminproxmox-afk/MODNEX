# Workspace management

Project metadata is persisted locally; the Dashboard/Projects UI creates drafts without a workspace. No project folders or workspace bindings are created yet. The approved contract direction uses optional `WorkspaceId` on draft projects and requires a valid available binding for execution. `IWorkspaceManager.BindAsync` accepts a user-selected folder, keeps the canonical root locally, and returns a stable ID plus display-only path. `GetBindingAsync` reports if the root has become unavailable.

File operations use `WorkspaceFileOperationRequest`, carrying operation/project/workspace/run IDs, an operation kind, and a relative path. The Workspace Manager must resolve and validate the binding while performing the requested IO. A separate path-allowed check is not authorization. Write/delete operations use an operation-bound `ApprovalGrant` verified against exact arguments and expiry. The current contract defines no concrete file service or policy implementation.

The agent receives a workspace ID, never the machine's absolute path in its brief. The manager validates the approved snapshot and workspace binding before a run. Game installation selection is separate and passed to adapters only as a scoped read-only directory object. Define storage limits, cleanup/retention, export, and crash recovery before real execution.
