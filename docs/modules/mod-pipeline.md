# Mod Pipeline

- Owner: Vova; permissions/install safety reviewed with Daniil.
- Current: no project generator, builder, tester or installer.
- Draft: `IModBuilder`, `IModTester`, `IModInstaller`, `ModBuildRequest`, `PipelineResult`.
- Next: select loader target, define reproducible fixture and structured diagnostics/artifacts. Installation must be a separate explicit operation.
- Acceptance: build/test outputs tied to project/version; failure recovery tested; installer supports backup/rollback before being called ready.
