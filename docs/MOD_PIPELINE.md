# Mod creation pipeline

Intended lifecycle: Idea → select game/version → inspect capabilities → prepare project/workspace → generate and review brief → select available provider/skills → approve permissions → execute → inspect file changes → build → test → review package → install with confirmation → verify/rollback.

Current implementation reaches only a local illustrative brief in the shell. It does not inspect Minecraft, invoke an agent, create source/assets, build, test or install. The demonstration must retain that distinction in all status and copy.

Each future transition should persist input, actor, timestamp, result and evidence. A failed stage should leave a recoverable project state and allow retry without duplicating destructive operations. Installation needs game-specific compatibility checks, backup/rollback and a clear target path.
