# Minecraft Adapter

- Owner: Vova; Core/Workspace interfaces jointly reviewed.
- Current: `MinecraftAdapterSkeleton` reports Unsupported for every stage and discovery. It honors cancellation and performs no scan.
- Draft: `IGameAdapter` shared interface.
- Blocker: choose Minecraft Java/Bedrock, initial versions, loader (e.g. one concrete loader), and supported installation layout.
- Next: read-only discovery after target decision, fixture project, version capability matrix, and explicit unsupported cases.
- Acceptance: tested on supported profiles, no writes during discovery, user approval for paths, documented version coverage.
