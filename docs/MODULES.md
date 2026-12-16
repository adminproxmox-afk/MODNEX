# Module ownership and state

| Module | Owner | Current repository state | Contract / module note |
|---|---|---|---|
| Core, configuration, lifecycle, logging | Daniil | Avalonia composition only; no app services/logging backend | [core](modules/core.md) |
| Project Manager | Daniil | SQLite metadata persistence; Projects page supports create/list/edit; drafts may have incomplete targets and no workspace | [project manager](modules/project-manager.md) |
| Workspace | Daniil | No filesystem workspace service | [workspace](modules/workspace.md) |
| AI Agent Manager / providers | Daniil | No provider integration | [AI manager](modules/ai-agent-manager.md) |
| Prompt Engine | Daniil | Demonstration string generation in MainViewModel only | [prompt engine](modules/prompt-engine.md) |
| Skills Manager | Daniil | Static category copy only | [skills](modules/skills-manager.md) |
| Security | Daniil | No execution; policy design only | [security](modules/security.md) |
| Data / SQLite | Daniil | No persistence | [database design](DATABASE.md) |
| Game Registry | Vova | Local catalog and versioned capability queries; Minecraft support is planned only | [game registry](modules/game-registry.md) |
| Minecraft adapter | Vova | Planned Java 1.20.1 / Forge 47.4.28 target; discovery and launcher operations are not implemented | [Minecraft](modules/minecraft-adapter.md) |
| Mod pipeline | Vova | Forge sample fixture and archive verification task; launcher build/test/install service is absent | [pipeline](modules/mod-pipeline.md) |
| UI | Vova | Dedicated section views and view models; most pages are illustrative, while Projects uses local persistence | [UI](modules/ui.md) |
| Asset pipeline | Vova | Bounded JSON manifest and session inventory/editor; no import, conversion, generation, or Blender integration | [assets](modules/asset-pipeline.md) |

All cross-module contracts are in `src/Modnex.Launcher/Core/Contracts/`. Owners are from the user-provided team assignment, not authorship records.
