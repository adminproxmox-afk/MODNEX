# Changelog

## Unreleased — Foundation

- Created Avalonia 12.2.1 / .NET 10 desktop shell with MVVM navigation and dark presentation.
- Added clearly labeled in-memory project samples and a local illustrative Minecraft task brief.
- Added team ownership, task/work logs, module guides, reviewed shared contracts, integration flow and SQLite schema draft.
- Added DAN-02 startup composition, validated local JSON settings, trace logging with secret-key redaction, a startup error screen, and initial configuration tests.
- Selected Microsoft.Data.Sqlite 10.0.16 and documented the migration, backup, and privacy policy for DAN-03; DAN-04 then implemented project metadata persistence.
- Added the SQLite migration runner and persistent Core Project Manager for DAN-04.
- Connected the Dashboard and Projects page to saved project data with create, list, edit and refresh actions; shared PROJ-01 is awaiting Vova review.
- Integrated the incoming MODNEX-Vova UI sections, local game catalog, capability checks, bounded asset manifest/editor, and Forge sample fixture into the root solution. Added pipeline request/result preflight validation. The Forge fixture now builds and verifies with Java 17; both owners reviewed the foundation per Daniil's report. Minecraft launcher support remains Planned, not build or install support.
- Added initial product, architecture, security and delivery documentation plus ADRs.
- No AI provider, game adapter, workspace binding/storage, real mod generation, or install capability is included. Other shell sections remain illustrative. Tests cover settings and project persistence/migrations plus view-model operations.
