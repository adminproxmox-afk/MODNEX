# Review of VOV-01 and VOV-03 through VOV-06

2026-12-15 · Branch Vova · Revision `1bf6869` · Human author unconfirmed

This review covered the five items marked REVIEW on the [Vova board](../team/vova/TASKS.md). The checks ran against the committed code. No production code, shared contract, capability state or personal game installation changed.

## Findings

| Task | Reproduced behavior | Retest criterion |
|---|---|---|
| VOV-01 | The supplied standalone Pipeline DTO proposal used a separate API and accepted empty installation and approval IDs, a successful result with an empty operation ID, an empty build revision and a whitespace-only test profile. | The conflicting DTO set was not copied into the root contracts. Root [GamesAndPipeline.cs](../../src/Modnex.Launcher/Core/Contracts/GamesAndPipeline.cs) remains canonical. [PipelineRequestValidator](../../src/Modnex.Launcher/Core/Pipeline/PipelineRequestValidator.cs) now checks structural request/result invariants. A nonempty approval ID still needs a trusted exact-grant lookup in a future service. |
| VOV-04 | [verifyMod](../../fixtures/forge-1.20.1/build.gradle) matches version strings anywhere in the manifest. Switching the two dependency IDs while retaining their ranges still produces a successful report. | Validate the ID and range together for each mandatory client dependency. Require exactly one matching declaration per ID. The swapped fixture must fail without publishing a report. |
| VOV-05 | [GameRegistry](../../src/Modnex.Launcher/GameSystems/GameRegistry.cs) preserves Verified when a test adapter includes an Error diagnostic in an otherwise matching report. The built-in adapter never returns Verified. | Treat contradictory evidence as Unknown with a registry diagnostic. Confirm that ordinary informational reports and valid Verified reports still work. |
| VOV-06 | The [manifest reader](../../src/Modnex.Launcher/AssetPipeline/AssetManifest.cs) accepts a comma-separated origin. It silently converts `Original, ThirdParty` into ThirdParty and `Original, Generated` into Generated. | Parse a single declared token for each kind and origin. Reject combined labels without replacing session metadata. |

## Evidence by task

### VOV-01 · Contracts

All 56 external FND-01 checks passed against the fresh Release assembly, including scoped IDs, draft execution rejection, operation-specific evidence, four common result fields, rollback separation, snapshot integrity, action digest and expiry. The additional constructor probes above used valid operation stages and package hashes. Acceptance of a malformed record does not demonstrate an actual unauthorized operation. No executor exists yet.

The supplied reconciliation accepts the MVP direction. [FND-01](FND-01-reconciliation.md) still calls for both owners to review the concrete C# shapes. A passing test suite cannot supply that sign-off.

### VOV-03 · Target

The registry, adapter, Gradle properties, packaged dependency metadata and the cached Forge installer profile agree on Java Edition 1.20.1 and Forge 47.4.28. The installer archive contains profile `1.20.1-forge-47.4.28`, parent `1.20.1`, launch target `forgeclient`, matching FML arguments and `net.minecraftforge:fmlloader:1.20.1-47.4.28`. The MDK and Gradle wrapper hashes matched the recorded pins. No installer ran.

The exact target remains Planned for Build, Test and Install. Other tested targets were Unsupported. The discovery test used a folder stub that fails on any read. Joint review of the [client layout](VOV-03-minecraft-target.md) remains open. There was no live profile discovery.

### VOV-04 · Package

Two separate exports of `HEAD:fixtures/forge-1.20.1` built with `gradlew.bat --console=plain clean build --offline` using the same dependency cache. Each reported nine executed tasks and Java test NO-SOURCE. Both 2,574-byte JARs matched their reports and the earlier baseline SHA-256 `e96c7656bef59f064e81b29292a4e5264bd8950226c5e8a6edf62404c90a66a2`.

An independent NightConfig TOML read confirmed `forge → [47.4.28]` and `minecraft → [1.20.1]` in both originals. A Java verifier using the cached Forge SRG classes constructed the packaged entry point and resolved its login handler signature. Bytecode inspection confirmed the client subscriber annotation. A full Forge event bus requires a running client. Loading the JAR in a disposable world, observing the message and testing installation or rollback are still unverified.

For the negative case, change only the two dependency IDs in a third temporary copy of `src/main/resources/META-INF/mods.toml`. The Gradle build succeeded. The independent parser correctly rejected `minecraft → [47.4.28]` and `forge → [1.20.1]`. The altered package was never installed.

### VOV-05 and VOV-06 · Additional probes

For VOV-05, supply a test adapter with the requested target and operation, matching adapter version, current schema, UTC timestamp, empty limitations and a single Error diagnostic. Read the returned support state. For VOV-06, substitute each combined origin from the table into the [sample](../../src/Modnex.Launcher/AssetPipeline/sample.manifest.json) and inspect the first parsed entry. The controls `unknown` and `1` were rejected as expected.

## Root integration status (2026-12-16)

The Vova UI, registry, manifest, executable checks and Forge fixture are now present in the root project. Capability reports with Error diagnostics are discarded; combined asset enum values are rejected; Forge dependency IDs are paired with their version ranges in the fixture verifier. A temporary checksum-verified Temurin JDK 17.0.21.1 was used to build the fixture successfully; the JAR hash and required entries were verified. The fixture verifier self-checks a swapped dependency-range negative case before publishing its report. Daniil reports that both owners reviewed the integrated foundation and found it acceptable.

## Build and regression checks

`dotnet build Modnex.slnx -c Release --nologo -p:BaseOutputPath=bin/FiveReview/` succeeded with 0 warnings and 0 errors. The three [repository check programs](../TESTING.md) passed 63 registry checks, 60 asset checks and 29 UI checks each at 1280×820 and 900×620. These 181 checks plus the 56 external contract checks cover existing expectations. The VOV-04, VOV-05 and VOV-06 findings were addressed in the root integration. A root `PipelineRequestValidator` now checks structural request/result invariants before scheduling; services must call it and still resolve approvals and verify artifact bytes. Live Forge client verification remains future work.
