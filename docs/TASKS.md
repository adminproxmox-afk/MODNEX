# Shared task board

Statuses: BACKLOG, TODO, IN PROGRESS, REVIEW, DONE, BLOCKED. Priority: P0 launch-critical foundation, P1 first MVP, P2 full product, P3 future.

| ID | Name / description | Priority | Status | Owner | Depends on | Acceptance criteria |
|---|---|---|---|---|---|---|
| FND-01 | Agree and review shared contracts | P0 | DONE | Daniil + Vova | Owner reviews | Shared DTOs and integration/schema drafts updated; solution builds; implementation work split into follow-on tasks |
| FND-02 | Create team ownership, workflow and technical docs | P0 | DONE | Unassigned coordination | User team brief | Required docs, templates and truthful work records exist; solution build succeeds |
| FND-03 | Normalize internal Modnex identifiers to MODARA | P2 | TODO | Daniil + Vova | Review solution and tooling impact | Namespace, project path, assembly, solution, XAML and docs updated together; clean build and launch smoke check |
| CORE-01 | Choose configuration, logging and lifecycle composition approach | P0 | DONE | Daniil | FND-01 | ADR accepted; startup/shutdown/error ownership documented |
| DATA-01 | Choose SQLite provider, migrations and persistence model | P0 | DONE | Daniil | CORE-01, FND-01 | Schema and migration decision reviewed; backup/privacy defined |
| PROJ-01 | Implement persistent project lifecycle | P1 | DONE | Daniil + Vova | DATA-01, workspace contract | Core and Dashboard/Projects create/list/update, validation, migration tests and failure states reviewed; workspace binding remains separate |
| UI-01 | Split shell into page view models/views and polish responsive states | P0 | DONE | Vova | Contract review | Integrated pages reviewed; illustrative and unavailable integrations remain labeled |
| GAME-01 | Review selected Minecraft edition, version and mod loader | P0 | DONE | Vova + Daniil | Product decision | Java 1.20.1 / Forge 47.4.28 selected and jointly reviewed; adapter capability stays Planned |
| WORK-01 | Define workspace roots, path policy, and recovery | P1 | DONE | Daniil | SECURITY review | Safe path test matrix and user-controlled root behavior documented; joint design approval recorded |
| AI-01 | Select first provider protocol and permissions | P1 | BACKLOG | Daniil | SECURITY review, FND-01 | Availability, cancellation, events and secret handling decided |
| MOD-01 | Define build/test/install lifecycle against chosen loader | P1 | DONE | Vova | GAME-01 | Standalone Forge fixture builds and verifies package contents/hash; launcher operations remain future work |

The task board reflects planning, not proof of completion. Authorship of the earlier foundation shell remains unconfirmed; current task ownership is recorded in the team worklogs.
