# Development roadmap

Priorities: **P0** launch-critical foundation, **P1** first MVP, **P2** fuller product, **P3** future. Statuses use BACKLOG/TODO/IN PROGRESS/REVIEW/DONE/BLOCKED. Phases are gates, not dated promises. A placeholder is never a completion criterion.

## Phase 0 — Foundation (contract milestone complete)

**Joint:** inspect existing repo/UI/stack, agree ownership, document modules and workflow, review and approve the cross-module contract direction. The reviewed DTOs and integration/schema drafts now build. The first game target remains open under VOV-03 and is a blocker for game-specific work, not for Core composition work.

**Exit:** contract review is complete; deferred work has owners/milestones; clean build. Real integrations and automated behavior tests are not part of this contract milestone.

## Phase 1 — Launcher Foundation

**Daniil:** Core composition/lifecycle, configuration/logging and SQLite provider/migration/backup/privacy decisions are complete. Project metadata use cases, SQLite persistence and migration tests are implemented.

**Vova:** Review Dashboard/Projects integration with persisted project data; continue design system, distinct Dashboard/Games/Projects views, search/add-game UX and project creation UI. Workspace binding is tracked separately.

**Exit:** persisted create/list/update project flow; migration and use-case tests; UI loads real repository data and handles empty/error states; no hard-coded demo counts presented as live state.

## Phase 2 — Workspace & AI

**Daniil:** Workspace Manager and path policy; provider abstraction/availability; Agent Manager sessions/events/cancellation; Prompt Engine and context building; skills catalog.

**Vova:** AI Studio, provider status/configuration UI, task history and streamed event/log presentation.

**Exit:** one reviewed provider can run only after explicit approval in a user-selected workspace; logs and cancellation work; generated brief previews verified context and open questions; security review passed.

## Phase 3 — Minecraft Integration

**Joint decision:** edition, version range and mod loader must be selected first.

**Daniil:** project context transfer, tool request contracts, permission/approval and audit enforcement.

**Vova:** Minecraft adapter, read-only installation/profile discovery, version/loader checks, project structure and reproducible build integration.

**Exit:** supported matrix and real disposable fixture; discovery is read-only; unsupported configurations are explicit; build artifact and diagnostics are reproducible.

## Phase 4 — Mod Creation

**Daniil:** real provider run lifecycle, controlled tool execution, least-privilege access, session recovery and error handling.

**Vova:** generate a real mod through selected adapter; build, validation, tests, install and result reporting.

**Exit:** user can review diffs, recover failures, validate output, and explicitly install with backup/rollback evidence. Threat model and security review must pass.

## Phase 5 — MVP

**Joint:** end-to-end workflow, integration/UI tests, bug fixes, security/privacy review, support docs, packaging and release checklist.

**Exit:** clean install; one documented game/version/loader flow works end to end in a disposable environment; user-visible states match evidence; known limits and recovery steps published.

## Later (P2/P3)

More games, broader skills and asset tooling are considered only after the baseline scenario is reliable. 3D editor, marketplace and broad game coverage are out of initial scope.
