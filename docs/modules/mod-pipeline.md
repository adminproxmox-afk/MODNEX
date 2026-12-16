# Mod Pipeline

- Owner: Vova; permissions/install safety reviewed with Daniil.
- Current: a standalone Forge sample fixture verifies archive contents and records artifact hash when built. No in-launcher project generator, builder, tester, or installer exists.
- Approved contract direction: separate Build/Test/Install requests; common `PipelineResult` contains operation ID, terminal status, diagnostics and hashed artifact refs. Test and Install add stage-specific summaries/evidence/rollback.
- Types: `BuildRequest`, `TestRequest`, `InstallRequest`, `PipelineResult`, `TestResult`, `InstallResult` and operation interfaces.
- `PipelineRequestValidator` rejects missing/ambiguous build sources, mismatched or stale capability evidence, incomplete install references, invalid digests/artifact paths and contradictory results. Pipeline services must call it; it does not itself resolve approval grants, verify workspace bindings or hash artifact bytes.
- The Forge sample fixture builds and verifies with Java 17. Owner review and client-profile testing remain open. Installation remains a separate explicit approved operation.
- Acceptance: build/test outputs tied to project/version; failure recovery tested; installer supports backup/rollback before being called ready.
