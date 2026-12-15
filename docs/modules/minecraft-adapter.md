# Minecraft Adapter

- Owner: Vova; Core/Workspace interfaces jointly reviewed.
- Current: `MinecraftAdapterSkeleton` reports Planned for Build, Test and Install on [the exact target](../reviews/VOV-03-minecraft-target.md). Other targets and discovery return Unsupported. It honors cancellation and performs no scan.
- Draft: `IGameAdapter` shared interface.
- Target: Java Edition 1.20.1 with Forge 47.4.28. The exact loader pin and client layout await joint review.
- Next: disposable ForgeGradle fixture and scoped read-only discovery after workspace policy review.
- Acceptance: tested on supported profiles, no writes during discovery, user approval for paths, documented version coverage.
