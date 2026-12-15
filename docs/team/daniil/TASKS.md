# Daniil task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| DAN-01 | Review Core/Project/Workspace/AI/Security contract drafts | P0 | IN PROGRESS | Shared contract draft | Review comments resolved jointly at FND-01, INTEGRATION.md and contracts updated |
| DAN-02 | Decide startup, configuration and logging composition | P0 | TODO | DAN-01 | ADR states options, chosen implementation point and failure behavior |
| DAN-03 | Select SQLite package and migration strategy | P0 | TODO | DAN-02 | Package/version, schema migration, backup and privacy decision accepted |
| DAN-04 | Implement persistent Project Manager | P1 | BACKLOG | DAN-03, workspace decisions | Use cases, repository and tests meet docs/TASKS acceptance criteria |
| DAN-05 | Threat-model workspace and agent permissions | P0 | TODO | DAN-01 | Threats, mitigations, residual risks and security review documented |
| DAN-06 | Define provider run/session and event contract | P1 | BACKLOG | DAN-05, joint review | Provider lifecycle, cancellation, errors and redaction agreed |

DAN-01 feeds into the [FND-01 C# revision](../../reviews/FND-01-reconciliation.md). Workspace, snapshot and operation approval types are ready for joint review. Enforcement and persistence remain implementation tasks.
