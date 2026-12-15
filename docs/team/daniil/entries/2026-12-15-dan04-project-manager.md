# DAN-04 — Persistent Project Manager

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Human authorship: code and this record prepared in assistant session at Daniil's request; no human code authorship is claimed.
- Status: Daniil-owned Core/Data acceptance complete. Shared PROJ-01 remains in progress for Vova-owned UI integration and workspace binding persistence.

## Implemented

- Added an app-owned SQLite migration runner using embedded ordered SQL and `PRAGMA user_version`; each migration and version update execute in one transaction. Newer unknown schemas fail closed.
- Added online backup before upgrades of an existing database, `integrity_check` validation, backup retention pruning after successful migrations, and actionable startup recovery errors. Failed migrations roll back and keep the verified pre-migration backup.
- Added `IProjectRepository`, `SqliteProjectRepository`, and `ProjectManager`; startup constructs them through the composition root and initializes `%LOCALAPPDATA%/MODARA/modara.db`.
- Create/list/get/update operations persist `ModProject`, `GameTarget`, optional workspace ID, status and UTC timestamps. Names are trimmed and Unicode-normalized for unique comparison. Metadata limits: name 1–120 characters, description up to 4,000; game keys are stable ASCII keys.
- Draft targets may be incomplete. Planning requires complete target and loader selection. InProgress, ReadyForReview and Installed additionally require a non-null workspace with an available binding. Archived projects are immutable; status transitions are explicitly constrained.
- No project directory is created or deleted. Workspace table/binding persistence and database foreign key are deferred. Current app composition has no workspace manager, so non-null workspace associations are rejected. UI is not connected and remains demo-only.

## Verification

- `dotnet build Modnex.slnx` — succeeded, 0 warnings and 0 errors.
- `dotnet test --solution Modnex.slnx --no-restore` — passed 11, failed 0.
- Tests cover configuration (4), persistent create/list/get, Unicode duplicate names, validation/workspace requirements, metadata updates, status transitions, storage error mapping, stale-write rejection, migration rollback and verified backup preservation.
- Total: 11 tests passed.
- `git diff --check` — succeeded; Git emitted only expected LF-to-CRLF working-copy notices.

## Follow-up

- Vova-owned UI integration must load persisted rows and expose create/update/error/empty states.
- Implement workspace binding persistence before allowing non-null workspace IDs, then add the FK through a forward migration.
- Add backup restore workflow and retention rotation tests; threat-model local database contents and error recovery.
