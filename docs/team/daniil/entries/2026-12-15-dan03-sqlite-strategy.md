# DAN-03 — SQLite provider, migrations and data policy

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Human authorship: decision and repository edits prepared in assistant session at Daniil's request; no human authorship is claimed.
- Status: decision complete; database implementation remains future work.

## Decision

- Selected Microsoft.Data.Sqlite 10.0.16 for the .NET 10 app and added the package reference.
- Selected direct parameterized SQL and explicit mappings, with ordered immutable SQL migrations embedded by the app. `PRAGMA user_version` tracks the monotonic schema version; each script and version update execute transactionally. Migration failure stops startup; no auto-reset or downgrade.
- Selected SQLite online `BackupDatabase` before schema migrations, integrity check of the backup, and retention of the three latest successful migration backups.
- Selected local database/backups under `%LOCALAPPDATA%/MODARA`, protected by OS profile ACLs. No credentials or unsanitized provider output are persisted. Exports are off by default and must redact local paths. Database cleanup must never delete workspace files. Do not claim encryption at rest.
- Chose not to add EF Core or a third-party migration framework at this stage. ADR 0007 lists tradeoffs and follow-up criteria.

## Checks

- NuGet version checked on 2026-12-15; latest 10.x service patch was 10.0.16. Newer 11.x package line is not chosen because the app targets .NET 10.
- `dotnet restore Modnex.slnx` — succeeded.
- `dotnet build Modnex.slnx --no-restore` — succeeded, 0 warnings and 0 errors.
- `dotnet test --solution Modnex.slnx --no-restore` — passed 4, failed 0 (the existing DAN-02 settings tests; no migration runtime exists to test yet).
- `dotnet list src/Modnex.Launcher/Modnex.Launcher.csproj package` — confirmed Microsoft.Data.Sqlite requested/resolved at 10.0.16.
- `git diff --check` — succeeded; only expected LF-to-CRLF working-copy notices were emitted.

## Not implemented

No connection factory, database, migration runner, backup or repository is part of DAN-03. These are implementation work for DAN-04 and later. The SQL schema remains a design proposal.
