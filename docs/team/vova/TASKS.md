# Vova task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| VOV-01 | Review Game, pipeline, asset and UI-facing contracts | P0 | TODO | DAN-01 | Agree capability versioning, diagnostics and pipeline result shape |
| VOV-02 | Split shell into dedicated section views/view models | P0 | IN PROGRESS | UI architecture review | Every nav section has relevant content and interaction/empty states |
| VOV-03 | Decide Minecraft edition/version/loader target | P0 | BLOCKED | Product agreement | Written support matrix and chosen first target |
| VOV-04 | Define reproducible mod project fixture and build lifecycle | P1 | BLOCKED | VOV-03, contract review | Known fixture builds and produces inspectable artifact on supported target |
| VOV-05 | Design game registry and adapter capability reporting | P1 | BACKLOG | VOV-01, VOV-03 | Versioned capability metadata and unsupported case tests defined |
| VOV-06 | Define asset manifest/provenance model | P2 | BACKLOG | VOV-01 | Formats, license/provenance and storage rules reviewed |

VOV-02 progress covers [Projects and Games](../unassigned/entries/2026-12-15-projects-and-games.md) and [Dashboard and shared styles](../unassigned/entries/2026-12-15-dashboard-and-styles.md). Five sections still use inline shell content.
