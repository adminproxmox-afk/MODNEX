# Mod Pipeline

- Owner: Vova; permissions/install safety reviewed with Daniil.
- Current: the standalone [Forge sample](../../fixtures/forge-1.20.1/README.md) builds a remapped JAR and reports its SHA-256. The launcher has no project generator, builder, tester or installer.
- Contracts: `IModBuilder`, `IModTester` and `IModInstaller` use distinct requests. See [Pipeline.cs](../../src/Modnex.Launcher/Core/Contracts/Pipeline.cs) for the shared result, test summary and installation recovery fields.
- Next: validate the package in a disposable client and review [stage criteria](../MOD_PIPELINE.md) before integrating the launcher. Installation requires a separate explicit operation.
- Acceptance: build/test outputs tied to project/version; failure recovery tested; installer supports backup/rollback before being called ready.
