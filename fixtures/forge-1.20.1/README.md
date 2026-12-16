# MODARA Sample · Java Edition 1.20.1

This standalone client mod exercises the [VOV-03 target](../../docs/reviews/VOV-03-minecraft-target.md). Its login handler requests a local `MODARA sample loaded` message when the player enters a world. The fixture has no server component. The launcher does not invoke Gradle or install this package.

## Build and inspect

Use a 64-bit JDK 17. The first build needs network access for Gradle, Forge, official mappings and Minecraft development dependencies. Use a development directory separate from any game installation. From this directory in PowerShell, run

```powershell
.\gradlew.bat --version
.\gradlew.bat clean build
Get-Content .\build\reports\modara\artifact.json
jar --list --file .\build\libs\modara_sample-1.0.0.jar
Get-FileHash .\build\libs\modara_sample-1.0.0.jar -Algorithm SHA256
```

On Unix use `sh gradlew clean build`. Gradle compiles the entry point, expands `META-INF/mods.toml`, packages the resources and remaps the JAR with ForgeGradle. The `verifyMod` check inspects the final archive for both classes, metadata, pinned versions and `pack.mcmeta`. Its JSON report gives the relative path, size, versions and lowercase SHA-256. Use the report only after a successful build.

To check reproducibility, save the first hash, repeat `clean build` in a fresh copy of the source using the same toolchain and compare hashes. The Gradle dependency cache may be shared. Keep `.gradle/`, `run/` and `build/` local. The sample license field is a placeholder to review before distribution.

## Toolchain

- [Forge MDK 1.20.1-47.4.28](https://maven.minecraftforge.net/net/minecraftforge/forge/1.20.1-47.4.28/forge-1.20.1-47.4.28-mdk.zip) provides the reference configuration. [ForgeGradle 6.0.54](https://maven.minecraftforge.net/net/minecraftforge/gradle/ForgeGradle/6.0.54/) pins the plugin for compilation and remapping. Minecraft mappings use the official 1.20.1 release.
- The [Gradle 8.8 wrapper](https://github.com/gradle/gradle/tree/v8.8.0) scripts and bootstrap JAR are upstream build inputs. The [wrapper SHA-256](https://services.gradle.org/distributions/gradle-8.8-wrapper.jar.sha256) is `cb0da6751c2b753a16ac168bb354870ebb1e162e9083f116729cec9c781156b8`. The [distribution SHA-256](https://services.gradle.org/distributions/gradle-8.8-bin.zip.sha256) is enforced by `gradle/wrapper/gradle-wrapper.properties`.
- These dependencies are confined to this fixture. They add no .NET runtime requirement and grant no launcher permissions.

## Runtime verification

The optional [Forge development client](https://docs.minecraftforge.net/en/1.20.1/gettingstarted/) uses `run/` with `gradlew.bat runClient`. This loads development classes. To validate a packaged JAR separately, use a disposable client with the exact Forge version, identify the package by hash and verify the mod list and login message in a temporary world. Record the client profile, result and diagnostics separately. Keep installation and rollback subject to the [pipeline review](../../docs/MOD_PIPELINE.md).
