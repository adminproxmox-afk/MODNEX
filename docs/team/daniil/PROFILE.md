# Daniil — Core, Architecture & AI Integration

**Role source:** supplied in the project brief. **Human identity:** confirmed by Daniil in chat on 2026-12-15. This does not retroactively confirm authorship of earlier repository changes.

## Ownership

Core lifecycle/configuration/logging/events; Project Manager and metadata/storage; Workspace Manager and file access; AI provider abstraction, Agent Manager/session lifecycle and Prompt Engine; Skills Manager; security/approval/audit; SQLite/data models/repositories/migrations; architecture documentation.

## Working boundaries

Own internal implementation of those modules. Coordinate public contracts with Vova when UI/game/pipeline modules consume them. Prioritize least privilege, explicit state transitions, cancellation, persistence migrations, and clear diagnostics. Do not assume external provider APIs or game capabilities without evidence.

## Current repository context

The app has startup/configuration composition; no runtime database, provider, project repository, workspace service, skill loader, or security enforcement yet. Draft types are in `src/Modnex.Launcher/Core/Contracts/` and require joint review before cross-owner implementation.
