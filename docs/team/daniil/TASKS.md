# Daniil task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| DAN-01 | Review Core/Project/Workspace/AI/Security contract drafts | P0 | DONE | Parallel with VOV-01; joint sign-off | Both owners' approved direction applied to shared DTOs, integration/database drafts updated, solution build succeeds |
| DAN-02 | Decide startup, configuration and logging composition | P0 | DONE | DAN-01 | ADR states options, chosen implementation point and failure behavior |
| DAN-03 | Select SQLite package and migration strategy | P0 | DONE | DAN-02 | Package/version, schema migration, backup and privacy decision accepted |
| DAN-04 | Implement persistent Project Manager | P1 | DONE | DAN-03, workspace decisions | Use cases, repository and tests meet docs/TASKS acceptance criteria |
| DAN-05 | Threat-model workspace and agent permissions | P0 | REVIEW | DAN-01 | Threats, mitigations, residual risks and security review documented |
| DAN-06 | Define provider run/session and event contract | P1 | REVIEW | DAN-05, joint review | Provider lifecycle, cancellation, errors and redaction agreed |

DAN-01 is complete as a contract review/merge milestone. DAN-02 through DAN-04 are complete; DAN-05 threat model and DAN-06 run/session contract are prepared and pending joint review. Durable run/event persistence is still required before production provider execution. The shared PROJ-01 task is in review pending Vova's review of the Dashboard/Projects integration; workspace persistence is tracked separately.
