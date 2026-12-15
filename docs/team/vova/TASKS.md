# Vova task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| VOV-01 | [Review Game, pipeline, asset and UI-facing contracts](../../reviews/VOV-01-contract-review.md) | P0 | REVIEW | Shared contract draft | Agree capability versioning, diagnostics and pipeline result shape at FND-01 |
| VOV-02 | Split shell into dedicated section views/view models | P0 | IN PROGRESS | UI architecture review | Every nav section has relevant content and interaction/empty states |
| VOV-03 | [Java Edition 1.20.1 with Forge](../../reviews/VOV-03-minecraft-target.md) | P0 | REVIEW | GAME-01 joint review | Confirm Forge 47.4.28 and the first client layout against the matrix |
| VOV-04 | Define reproducible mod project fixture and build lifecycle | P1 | BLOCKED | VOV-03, contract review | Known fixture builds and produces inspectable artifact on supported target |
| VOV-05 | Design game registry and adapter capability reporting | P1 | BACKLOG | VOV-01, VOV-03 | Versioned capability metadata and unsupported case tests defined |
| VOV-06 | Define asset manifest/provenance model | P2 | BACKLOG | VOV-01 | Formats, license/provenance and storage rules reviewed |

The [FND-01 revision](../../reviews/FND-01-reconciliation.md) implements the VOV-01 contract proposal and updates the Minecraft skeleton. Exact signatures await joint review. VOV-03 records the chosen Minecraft target and VOV-06 owns asset provenance.

VOV-02 progress covers [Projects and Games](../unassigned/entries/2026-12-15-projects-and-games.md) and [Dashboard and shared styles](../unassigned/entries/2026-12-15-dashboard-and-styles.md). Five sections still use inline shell content.
