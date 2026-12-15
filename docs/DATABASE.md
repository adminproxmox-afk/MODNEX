# Local database

There is still no database in the application; demo state is in memory. [schema-draft.sql](data/schema-draft.sql) is an updated proposal aligned with the reviewed C# contract shapes. It is not a migration and the application does not execute it.

## Proposed entities

- **Games** — stable key, display name, catalog metadata/status.
- **Workspaces** — local canonical root and display path, availability, timestamps. Roots are private local data. Workspace IDs are lookup keys, not grants.
- **Game installations** — user-selected profile/root metadata and observed target/evidence. Detection does not authorize installation.
- **Projects** — stable id, `GameTarget` snapshot, description, nullable workspace ID, lifecycle status and timestamps. Drafts can exist without a workspace; execution requires a valid binding.
- **Capability reports** — target, operation, support state, adapter/schema versions, diagnostics and check time. Evidence is invalidated by a target or adapter change.
- **Brief snapshots** — immutable brief and resolved context by `(BriefId, Revision)`, schema/prompt-engine versions, a hash covering both, and approval ID/time.
- **Agent runs/events** — project/workspace/provider, pinned brief revision/hash, normalized sanitized events, terminal state. Production execution must persist these before claiming history/resume support.
- **Operations** — build/test/install/tool attempts keyed by OperationId, context, status, timestamps, result/diagnostics. A run may produce several operations.
- **Operation approvals/journal** — approval bound to operation ID, request digest, kind and expiry; typed actor/outcome records for audit.
- **Artifacts** — project/operation/run, kind, workspace-relative path, SHA-256 and size. Full source/license provenance is deferred to VOV-06.
- **Skills/preferences** — version/source/hash/trust metadata and nonsecret local preferences. Credentials require protected OS storage, not this table.

## Integrity and lifecycle

Use foreign keys, stable IDs, UTC timestamps, parameterized queries, explicit migrations and transactional updates. Persist only a `WorkspaceId` on projects; store the canonical root in the private workspace table. Never cascade-delete user files when deleting a database row. Keep immutable brief revisions and artifact hashes. Install approval records must expire and be consumed/revalidated; a fresh destination or package hash requires a new approval.

Before choosing SQLite libraries, decide migration ownership, transaction boundaries, backup/restore, schema downgrade policy, export/redaction, retention of logs and workspace path protection. The provider and migration library remain undecided. No secrets should be stored in plaintext preferences.
