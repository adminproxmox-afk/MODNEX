# ADR 0007: SQLite provider, migrations, backup and privacy

- Status: selected for the first local persistence implementation
- Date: 2026-12-15
- Owner: Daniil (human task owner confirmed; decision prepared in assistant session)

## Context

The app targets .NET 10 and has an approved SQLite schema proposal, but no repository or database runtime. The first persistence work is project metadata and local operational history. The app is a local desktop program; generated artifacts remain in workspace folders.

## Options considered

1. EF Core SQLite with model-driven migrations. It offers LINQ, change tracking and familiar migration tooling, but introduces several packages and model/database synchronization work. SQLite also requires table rebuilds for several schema changes, and provider migration limitations need careful handling.
2. `Microsoft.Data.Sqlite` ADO.NET with app-owned SQL migrations. This keeps SQL and schema changes explicit and adds only the provider. Repositories must own mapping and parameterized query code.
3. A third-party migration framework over ADO.NET. It standardizes migration tracking but adds another runtime dependency and abstraction for a small, fixed local schema.

## Decision

- Add `Microsoft.Data.Sqlite` **10.0.16**, the latest .NET 10 servicing version verified on 2026-12-15. Pin the patch version and review on routine dependency updates. Do not select the .NET 11 package line while the app targets .NET 10.
- Use direct parameterized SQL, explicit row mapping and app-owned immutable ordered SQL resources. Avoid EF Core and a separate migration framework until model/query complexity justifies them.
- Use `PRAGMA user_version` as a monotonic integer schema version. Each migration and version update runs in one transaction. A failed migration blocks startup and does not trigger automatic recreation or downgrade.
- Before a migration, use `SqliteConnection.BackupDatabase` to make a consistent backup, verify the backup with SQLite `integrity_check`, and keep the three most recent successful migration backups. Restore is explicit; artifacts/workspace files are never removed as part of database recovery.
- Place the database and backups under `%LOCALAPPDATA%/MODARA` (fall back to ApplicationData only where LocalApplicationData is absent). Rely on current OS account profile ACLs; do not claim encryption at rest. No secret credentials or unsanitized provider payloads in the database. Workspace roots remain local metadata. Export is opt-in and must redact absolute paths and sensitive operational data.
- Keep logs/history retention configurable before production agent history is enabled. Database row deletion never deletes files from workspace folders.

## Consequences / implementation status

- The selected provider package is now referenced by the application, but the database, repository and migration runner are not implemented in DAN-03.
- The schema proposal uses `PRAGMA user_version` as the future version source of truth and is still not itself a migration.
- `Microsoft.Data.Sqlite` ADO.NET async methods execute synchronously because SQLite does not support asynchronous I/O; repository code must not imply background I/O. Run potentially blocking work off the UI thread when needed and keep transactions short.
- Online backup avoids unsafe raw copying of an active database/WAL pair, but backup/restore workflows and recovery UI still need implementation and tests.
- SQLite is not encrypted by this decision. If the threat model requires protection beyond OS account ACLs, select and review an encryption solution before storing that data.

## Verification

- Package version verified from NuGet on 2026-12-15: [Microsoft.Data.Sqlite 10.0.16](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16). A newer 11.x line exists, but is not the selected target-major.
- Microsoft documents this as a lightweight ADO.NET provider and documents SQLite online backups via `BackupDatabase`: [provider package](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16), [online backup](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup).
- Microsoft documents synchronous behavior for async ADO.NET methods: [async limitations](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/async).
- Microsoft documents SQLite EF migration limitations and rebuild requirements: [EF Core SQLite limitations](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations).
- Restore/build results are recorded in Daniil's DAN-03 entry.
