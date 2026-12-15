# Mod Pipeline

- Owner: Vova; permissions/install safety reviewed with Daniil.
- Current: no project generator, builder, tester or installer.
- Contracts: `IModBuilder`, `IModTester` and `IModInstaller` use distinct requests. See [Pipeline.cs](../../src/Modnex.Launcher/Core/Contracts/Pipeline.cs) for the shared result, test summary and installation recovery fields.
- Next: select loader target, define reproducible fixture and structured diagnostics/artifacts. Installation must be a separate explicit operation.
- Acceptance: build/test outputs tied to project/version; failure recovery tested; installer supports backup/rollback before being called ready.
