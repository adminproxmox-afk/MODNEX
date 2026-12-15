# Local database

There is no database in the current build; all sample state is in memory and is lost at exit. The schema below is a proposal, not a migration.

## Candidate entities

- `Games`: id, stable key, display name, registry source, created/updated timestamps.
- `GameInstallations`: game id, user-selected path, edition/version, detected-at, detection confidence; paths are local and sensitive.
- `Projects`: id, name, game target, description, optional workspace ID, status, timestamps. Store the selected root in a local workspace record. The earlier SQL proposal requires reconciliation at DAN-03.
- `Tasks`: id, project id, user prompt, structured brief, provider key, status, timestamps.
- `AgentRuns`: task id, provider/version, start/end, outcome, consent record reference.
- `Artifacts`: run id, relative path, kind, hash, size, provenance.
- `Skills`: stable id, version, source, trust state, enabled state.
- `Preferences`: key/value with schema version; secrets should not be stored as plain values.

Use foreign keys, stable identifiers, UTC timestamps, parameterized queries, explicit migrations and transactional updates. Store only relative paths for artifacts inside a managed workspace. Never cascade-delete user files through a database delete. Define backup/export/retention and migration recovery before shipping persistence. SQLite provider and migration library are undecided.
