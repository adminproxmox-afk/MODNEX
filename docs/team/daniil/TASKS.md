# Daniil task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| DAN-01 | Review Core/Project/Workspace/AI/Security contract drafts | P0 | DONE | Parallel with VOV-01; joint sign-off | Both owners' approved direction applied to shared DTOs, integration/database drafts updated, solution build succeeds |
| DAN-02 | Decide startup, configuration and logging composition | P0 | DONE | DAN-01 | ADR states options, chosen implementation point and failure behavior |
| DAN-03 | Select SQLite package and migration strategy | P0 | DONE | DAN-02 | Package/version, schema migration, backup and privacy decision accepted |
| DAN-04 | Implement persistent Project Manager | P1 | DONE | DAN-03, workspace decisions | Use cases, repository and tests meet docs/TASKS acceptance criteria |
| DAN-05 | Threat-model workspace and agent permissions | P0 | DONE | DAN-01 | Threats, mitigations, residual risks and security review documented |
| DAN-06 | Define provider run/session and event contract | P1 | DONE | DAN-05, joint review | Provider lifecycle, cancellation, errors and redaction agreed |
| WORK-01 | Define workspace roots, path policy, and recovery | P1 | DONE | SECURITY review (DAN-05) | Safe path test matrix and user-controlled root behavior documented |
| INT-01 | Integrate supplied MODNEX-Vova project into the root launcher | P1 | DONE | Vova-owned UI/game/pipeline and shared-contract review | Functional sections integrated, pipeline preflight validation added, fixture verified with Java 17; both owners reviewed per Daniil's report |

DAN-01 through DAN-06 and WORK-01 design tasks are complete. Daniil confirmed in chat on 2026-12-15 that he and Vova approve the DAN-05/DAN-06/WORK-01 design direction. Runtime security controls, workspace service, provider persistence and Windows integration tests remain follow-on implementation gates. PROJ-01 and INT-01 were reviewed as integrated on 2026-12-16 per Daniil's report.

Code readability pass requested by Daniil on 2026-12-15: DONE. Applied repository C# formatting to existing source/tests; no new product task or behavior change was introduced.
