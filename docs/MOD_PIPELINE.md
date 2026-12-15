# Mod creation pipeline

Intended lifecycle: Idea → select game/version → inspect capabilities → prepare project/workspace → generate and review brief → select available provider/skills → approve permissions → execute → inspect file changes → build → test → review package → install with confirmation → verify/rollback.

Current implementation reaches only a local illustrative brief in the shell. It does not inspect Minecraft, invoke an agent, create source/assets, build, test or install. The demonstration must retain that distinction in all status and copy.

Each future transition should persist input, actor, timestamp, result and evidence. A failed stage should leave a recoverable project state and allow retry without duplicating destructive operations. Installation needs game-specific compatibility checks, backup/rollback and a clear target path.

## MOD-01 · Forge fixture

The [standalone sample](../fixtures/forge-1.20.1/README.md) exercises packaging outside the launcher for Java Edition 1.20.1 and Forge 47.4.28. It uses Gradle only in the development directory. The [adapter matrix](reviews/VOV-03-minecraft-target.md) and [shared operation gates](INTEGRATION.md#target-and-pipeline) still apply to the launcher.

| Stage | Acceptance criteria |
|---|---|
| Build | Record the source revision and target. Require a successful clean build and archive check. Compare the final SHA-256 across clean copies with the same toolchain. The future builder must verify the bytes under Workspace Manager control before assigning an artifact ID. |
| Test | Recheck the artifact hash. In a disposable matching client, confirm that Forge lists the mod and joining a test world displays the sample message. Record the profile and results against that hash. A development launch alone cannot verify the packaged artifact. |
| Install | Require the reviewed package, verified destination and specific approved change plan. Save an undo manifest and backups before writing. Verify installed bytes and test recovery after a partial write or cancellation. Report recovery independently of the original outcome. |

The sample produces local build evidence only. Its JSON report is untrusted input to any future integration. An unsuccessful build must never reuse an earlier package or report. Each stage requires its own operation and diagnostics.
