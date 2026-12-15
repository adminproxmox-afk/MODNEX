# Mod Pipeline

- Owner: Vova; permissions/install safety reviewed with Daniil.
- Current: no project generator, builder, tester or installer.
- Approved contract direction: separate Build/Test/Install requests; common `PipelineResult` contains operation ID, terminal status, diagnostics and hashed artifact refs. Test and Install add stage-specific summaries/evidence/rollback.
- Types: `BuildRequest`, `TestRequest`, `InstallRequest`, `PipelineResult`, `TestResult`, `InstallResult` and operation interfaces.
- `BuildInput` accepts a source revision or manifest SHA-256; validation must reject missing/ambiguous input. Test/install must verify the referenced artifact hash before using it.
- Next: select loader target, define reproducible fixture and map outcomes to structured diagnostics/artifacts. Installation remains a separate explicit approved operation.
- Acceptance: build/test outputs tied to project/version; failure recovery tested; installer supports backup/rollback before being called ready.
