# Module ownership and state

| Module | Owner | Current repository state | Contract / module note |
|---|---|---|---|
| Core, configuration, lifecycle, logging | Daniil | Avalonia composition only; no app services/logging backend | [core](modules/core.md) |
| Project Manager | Daniil | UI sample names only, in-memory | [project manager](modules/project-manager.md) |
| Workspace | Daniil | No filesystem workspace service | [workspace](modules/workspace.md) |
| AI Agent Manager / providers | Daniil | No provider integration | [AI manager](modules/ai-agent-manager.md) |
| Prompt Engine | Daniil | UI-only demonstration preview in AiStudioViewModel | [prompt engine](modules/prompt-engine.md) |
| Skills Manager | Daniil | Searchable sample topics only | [skills](modules/skills-manager.md) |
| Security | Daniil | No execution; policy design only | [security](modules/security.md) |
| Data / SQLite | Daniil | No persistence | [database design](DATABASE.md) |
| Game Registry | Vova | Local catalog, version comparison and per-operation reports | [game registry](modules/game-registry.md) |
| Minecraft adapter | Vova | Demo capability reports only, discovery unavailable | [Minecraft](modules/minecraft-adapter.md) |
| Mod pipeline | Vova | No build/test/install operations | [pipeline](modules/mod-pipeline.md) |
| UI | Vova | Eight dedicated views and session view models | [UI](modules/ui.md) |
| Asset pipeline | Vova | In-memory manifest, provenance editor and inventory projection | [assets](modules/asset-pipeline.md) |

All cross-module contracts are in `src/Modnex.Launcher/Core/Contracts/`. Owners are from the user-provided team assignment, not authorship records.
