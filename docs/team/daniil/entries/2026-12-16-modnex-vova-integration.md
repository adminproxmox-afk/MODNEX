# MODNEX-Vova project integration

- Task owner: Daniil, based on the active project ownership assignment; edits prepared in this assistant session and not attributed as human-authored.
- Incoming Vova-folder authorship: unconfirmed by repository evidence. On 2026-12-16, Daniil reported that both owners reviewed the integrated result and found it acceptable.

## Integrated

- Brought the section views/view models, responsive shell resources, local game catalog and capability UI into the root Avalonia app.
- Connected Projects to the existing persisted Project Manager while retaining explicitly labeled in-memory demo mode for isolated UI checks.
- Added the bounded asset manifest, strict single-token enums, session asset catalog/editor, and regression checks.
- Added the standalone Forge sample fixture and paired dependency ID/version-range validation in `verifyMod`.
- Kept Daniil's existing Core/project/runtime contracts and SQLite dependency. Did not copy the conflicting incoming `Core/Contracts/Pipeline.cs`; root `GamesAndPipeline.cs` remains canonical. Structural pipeline invariants are checked by the new preflight validator; approval resolution, workspace authorization and artifact-byte verification remain responsibilities of a future service.
- Added `Core/Pipeline/PipelineRequestValidator` and unit tests for operation-scoped verified capability evidence, exactly one build source, nonblank test profiles, artifact paths/hashes, install profile/approval/digest references, and result/diagnostic consistency. The eventual service must call it and independently verify artifact bytes, workspace scope, and approval grants.

## Checks

- `dotnet restore Modnex.slnx`: passed.
- `dotnet build Modnex.slnx -c Release --no-restore`: passed, 0 warnings, 0 errors.
- `dotnet test --solution Modnex.slnx -c Release --no-build`: passed, 18 tests.
- `dotnet run --project tests/GameRegistry.Checks --no-restore`: passed, 63 checks.
- `dotnet run --project tests/AssetManifest.Checks --no-restore`: passed, 60 checks.
- `dotnet run --project tests/Ui.Checks --no-restore`: passed, 29 checks at 1280×820 and 29 at 900×620.
- `gradlew.bat verifyMod --offline`: plugin was not cached.
- `gradlew.bat --no-daemon clean verifyMod` with temporary Temurin JDK 17.0.21.1: passed, 9 tasks. The JAR contained all required entries; its reported SHA-256 matched the actual archive (`e96c7656bef59f064e81b29292a4e5264bd8950226c5e8a6edf62404c90a66a2`), and the Forge/Minecraft ranges matched their IDs. The temporary JDK archive checksum matched Adoptium's API metadata.

## Remaining

- Live Forge client behavior in a disposable world remains unverified; launcher build/test/install, workspace, and approval resolution are not implemented.
- A future pipeline service must call the preflight validator and separately verify workspace bindings, artifact bytes, and exact approval grants.
- Minecraft runtime capability remains Planned until a real adapter and disposable client test exist.
- The redundant `MODNEX-Vova` import folder is not part of the root solution or staged Git changes. Automatic review blocked its recursive deletion, so it remains locally. Its files are not required to build the integrated project. The incompatible alternate pipeline DTOs were reconciled into the root preflight validator rather than copied as duplicate types.
