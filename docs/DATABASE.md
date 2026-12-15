# Local database

The application uses `Microsoft.Data.Sqlite` 10.0.16 for its .NET 10 target. Project metadata now has an application-owned SQLite database and migration runner; the UI still displays sample project data until Vova wires it to the Project Manager. Other schema entities remain proposals. [schema-draft.sql](data/schema-draft.sql) is not executed by the app.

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

## Selected implementation policy (DAN-03)

- Use Microsoft.Data.Sqlite directly with parameterized SQL and explicit row mapping. Do not add EF Core or a third-party migration package for the current contract-oriented schema. Revisit if aggregate complexity or query needs justify an ORM.
- Own migrations as immutable, ordered embedded SQL resources. Use `PRAGMA user_version` as the monotonic integer schema version. Apply each migration and version update in one SQLite transaction; stop startup on a failed migration. Do not automatically downgrade. Recovery is from a pre-migration backup.
- Before each schema migration, create an SQLite online backup using the provider backup API, verify it opens and passes `PRAGMA integrity_check`, then retain the latest three successful migration snapshots. Never byte-copy a live DB/WAL pair. Keep backup and DB under the user's local application data directory.
- Keep DB and backups local to the current OS account. Store no credentials, access tokens or raw unsanitized provider output. Workspace canonical paths remain private local metadata. Database export is off by default and, if added, requires explicit user action plus redaction of absolute local paths and sensitive operational data.
- Provide an explicit user recovery path using retained migration backup; no silent database deletion/recreation and no downgrade migration. A failed migration preserves the backup and reports an actionable startup error.
- Keep the initial database in `%LOCALAPPDATA%/MODARA/modara.db` (same ApplicationData fallback policy as settings). Let OS profile ACLs protect it; do not claim encryption at rest. Revisit encryption if the threat model requires it.
- Local database contains app metadata and event history only. Generated files/artifacts stay in the workspace; deleting a database record never deletes workspace contents. Retention/cleanup of agent events and logs must be user-configurable before production agent history is enabled.

The selected migration runner and project repository are implemented. Migration rollback and backup integrity are covered by tests. Backup restore UI, retention rotation tests, export, retention settings and repositories for other entities remain unimplemented. No secrets should be stored in plaintext preferences or database rows.

The first application migration stores only projects. `workspace_id` is nullable but has no foreign key yet because workspace binding persistence is not implemented; non-null workspace IDs are rejected by the current Project Manager. Add the relationship with a forward migration when Workspace Manager storage is implemented.
