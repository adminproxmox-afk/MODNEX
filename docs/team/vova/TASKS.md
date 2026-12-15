# Vova task board

| ID | Task | Priority | Status | Dependencies | Ready criteria |
|---|---|---|---|---|---|
| VOV-01 | [Review Game, pipeline, asset and UI-facing contracts](../../reviews/VOV-01-contract-review.md) | P0 | REVIEW | Shared contract draft | Agree capability versioning, diagnostics and pipeline result shape at FND-01 |
| VOV-02 | [Split shell into dedicated section views/view models](../../modules/ui.md) | P0 | DONE | UI architecture review | Every nav section has relevant content and interaction/empty states |
| VOV-03 | [Java Edition 1.20.1 with Forge](../../reviews/VOV-03-minecraft-target.md) | P0 | REVIEW | GAME-01 joint review | Confirm Forge 47.4.28 and the first client layout against the matrix |
| VOV-04 | [Forge project fixture and reproducible build](../../../fixtures/forge-1.20.1/README.md) | P1 | REVIEW | VOV-03, contract review | Compare clean builds and inspect the remapped JAR. Client validation remains open |
| VOV-05 | [Game registry and adapter capability reporting](../../modules/game-registry.md) | P1 | REVIEW | VOV-01, VOV-03 | Versioned catalog, per-operation reports, UI comparison and [unsupported case checks](../../TESTING.md) |
| VOV-06 | [Asset manifest and provenance](../../modules/asset-pipeline.md) | P2 | REVIEW | VOV-01 | Review the v1 format, credits, declared licenses, processing history and session storage limits |

The [FND-01 revision](../../reviews/FND-01-reconciliation.md) implements the VOV-01 contract proposal and updates the Minecraft skeleton. Exact signatures await joint review. VOV-03 records the chosen Minecraft target and VOV-06 owns asset provenance.

The [five-task review](../../reviews/VOV-five-task-review.md) records additional validation cases for VOV-01, VOV-04, VOV-05 and VOV-06. VOV-03 matches the installer metadata and awaits joint review.

VOV-02 covers [Projects and Games](../unassigned/entries/2026-12-15-projects-and-games.md), [Dashboard and shared styles](../unassigned/entries/2026-12-15-dashboard-and-styles.md) and [the remaining five sections and UI checks](../unassigned/entries/2026-12-15-vov-02-sections.md).
