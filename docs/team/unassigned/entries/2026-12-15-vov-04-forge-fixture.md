# Forge project fixture and package verification

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: VOV-04 and MOD-01 in REVIEW.
- Scope: [standalone Java client sample](../../../../fixtures/forge-1.20.1/README.md), [stage criteria](../../../MOD_PIPELINE.md), target review, module notes, task boards and coordination log. No launcher or shared contract changes.
- Toolchain: Windows, Temurin 17.0.1, Gradle 8.8, ForgeGradle 6.0.54 and Forge 1.20.1-47.4.28. Verified the upstream wrapper JAR SHA-256 and pinned the distribution checksum. The first build populated a temporary Gradle cache.
- Build: `gradlew.bat clean build` succeeded. `gradlew.bat clean build --offline` succeeded in two different source directories sharing that cache. All three final builds executed nine tasks including `reobfJar` and `verifyMod`. The Java unit test task reported NO-SOURCE.
- Output: `build/libs/modara_sample-1.0.0.jar`, 2,574 bytes, SHA-256 `e96c7656bef59f064e81b29292a4e5264bd8950226c5e8a6edf62404c90a66a2`. Independent PowerShell checks matched the JSON reports and both packages. `jar -tvf` and `javap` showed the metadata, Java 17 class version 61, mod ID and remapped client calls.
- Failure case: a disposable copy with the wrong mod ID failed `verifyMod` as expected with exit code 1 and no report. The original sources were unchanged.
- Open: validate this package in an isolated client. No game launch, installation or rollback was attempted. Joint review of the exact target and contracts is pending. The launcher still reports Planned for this target.
