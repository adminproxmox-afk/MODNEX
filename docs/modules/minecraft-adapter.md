# Minecraft Adapter

- Owner: Vova; Core/Workspace interfaces jointly reviewed.
- Current: `MinecraftAdapterSkeleton` returns a limitation and throws for installation detection. It performs no scan.
- Approved contract direction: `IGameAdapter` queries capability for a target plus operation and discovers installations only from an explicit `IReadOnlyDirectoryScope`.
- Blocker: choose Minecraft Java/Bedrock, initial versions, loader (e.g. one concrete loader), and supported installation layout.
- Next: read-only discovery after target decision, fixture project, version/operation capability matrix, and explicit unsupported cases. The skeleton still returns Planned/Unsupported and performs no scanning.
- Acceptance: tested on supported profiles, no writes during discovery, user approval for paths, documented version coverage.
