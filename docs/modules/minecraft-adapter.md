# Minecraft Adapter

- Owner: Vova; Core/Workspace interfaces jointly reviewed.
- Current: `MinecraftAdapterSkeleton` reports Java Edition 1.20.1 / Forge 47.4.28 as Planned and returns Unsupported for other targets. It performs no scan; discovery returns an explicit not-implemented result.
- Approved contract direction: `IGameAdapter` queries capability for a target plus operation and discovers installations only from an explicit `IReadOnlyDirectoryScope`.
- Blocker: Vova must review the proposed first target and shared adapter-version contract. A supported installation layout is not selected.
- Next: read-only discovery after target review, fixture project, version/operation capability matrix, and explicit unsupported cases. The skeleton still returns Planned/Unsupported and performs no scanning.
- Acceptance: tested on supported profiles, no writes during discovery, user approval for paths, documented version coverage.
