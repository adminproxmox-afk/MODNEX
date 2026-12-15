# Mod creation pipeline

Intended lifecycle: Idea → select game/version → inspect capabilities → prepare project/workspace → generate and review brief → select available provider/skills → approve permissions → execute → inspect file changes → build → test → review package → install with confirmation → verify/rollback.

Current implementation reaches only a local illustrative brief in the shell. It does not inspect Minecraft, invoke an agent, create source/assets, build, test or install. The demonstration must retain that distinction in all status and copy.

The approved contracts keep `BuildRequest`, `TestRequest` and `InstallRequest` separate. The common `PipelineResult` has operation ID, terminal status, diagnostics and artifact references with SHA-256. `TestResult` adds test summary; `InstallResult` adds installation evidence and rollback state. Test/install requests consume an exact artifact ID/hash. Install also carries destination/profile, change-plan digest and approval reference.

These types do not execute any stage. A future implementation must persist operation input, actor, timestamp, result and evidence. Failure recovery must preserve operation outcome separately from rollback outcome. Installation requires target-specific capability evidence, fresh destination-bound approval and rollback before the first write.
