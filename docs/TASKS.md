# Shared task board

Statuses: BACKLOG, TODO, IN PROGRESS, REVIEW, DONE, BLOCKED. Priority: P0 launch-critical foundation, P1 first MVP, P2 full product, P3 future.

| ID | Name / description | Priority | Status | Owner | Depends on | Acceptance criteria |
|---|---|---|---|---|---|---|
| FND-01 | [Review the shared MVP contract revision](reviews/FND-01-reconciliation.md) | P0 | REVIEW | Daniil + Vova | DAN-01 and VOV-01 inputs | Both owners review the C# shapes and cancellation/error semantics, integration doc updated |
| FND-02 | Create team ownership, workflow and technical docs | P0 | DONE | Unassigned coordination | User team brief | Required docs, templates and truthful work records exist; solution build succeeds |
| FND-03 | Normalize internal Modnex identifiers to MODARA | P2 | TODO | Daniil + Vova | Review solution and tooling impact | Namespace, project path, assembly, solution, XAML and docs updated together; clean build and launch smoke check |
| CORE-01 | Choose configuration, logging and lifecycle composition approach | P0 | TODO | Daniil | FND-01 | ADR accepted; startup/shutdown/error ownership documented |
| DATA-01 | Choose SQLite provider, migrations and persistence model | P0 | TODO | Daniil | CORE-01, FND-01 | Schema and migration decision reviewed; backup/privacy defined |
| PROJ-01 | Implement persistent project lifecycle | P1 | BACKLOG | Daniil | DATA-01, workspace contract | Create/list/update, validation, migration tests and failure states |
| UI-01 | [Split shell into page view models/views and polish responsive states](modules/ui.md) | P0 | DONE | Vova | Contract review | Each requested page has owned view/model and empty/error states |
| GAME-01 | [Review Minecraft Java 1.20.1 and Forge target](reviews/VOV-03-minecraft-target.md) | P0 | REVIEW | Vova + Daniil | Selected product target | Agree on pinned Forge build, client layout and compatibility evidence |
| WORK-01 | Define workspace roots, path policy, and recovery | P1 | BACKLOG | Daniil | SECURITY review | Safe path tests and user-controlled root behavior documented |
| AI-01 | Select first provider protocol and permissions | P1 | BACKLOG | Daniil | SECURITY review, FND-01 | Availability, cancellation, events and secret handling decided |
| MOD-01 | [Define Forge build/test/install lifecycle](MOD_PIPELINE.md#mod-01--forge-fixture) | P1 | REVIEW | Vova | GAME-01 | Reproducible project fixture and acceptance criteria documented |

The task board reflects planning, not proof of completion. Prior work is unassigned pending human confirmation.
