# Contract skeletons

The types here establish a single vocabulary for future modules. They are not wired into the current UI and have no concrete project store, provider, workspace, security, adapter, logging, or pipeline services. `MinecraftAdapterSkeleton` reports a clear limitation and deliberately does not attempt detection. Contract changes that affect another owner's module require review and an update to `docs/INTEGRATION.md`.

Initial contract owners: Daniil for Core/Project/Workspace/AI/Skills/Security/Data; Vova for Game/Mod Pipeline/Asset/UI integration. Both owners review cross-boundary changes. Work authorship remains unassigned until explicitly confirmed.
