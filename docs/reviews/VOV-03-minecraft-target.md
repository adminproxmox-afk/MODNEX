# VOV-03 · First Minecraft target

2026-12-15 · REVIEW · GAME-01 · Human author unconfirmed

The user selected **Minecraft Java Edition 1.20.1 with Forge**. The proposed client baseline pins Forge **47.4.28**, the recommended build for 1.20.1 on the review date. Keep the pin stable when a newer build appears. Review a version change with fresh evidence. [Forge downloads for 1.20.1](https://files.minecraftforge.net/net/minecraftforge/forge/index_1.20.1.html)

## Target and support matrix

The [adapter](../../src/Modnex.Launcher/GameSystems/MinecraftAdapterSkeleton.cs) holds the single planned target. The exact keys are `minecraft`, `java`, `1.20.1`, loader state `Selected`, key `forge` and version `47.4.28`. The full Maven coordinate is `net.minecraftforge:forge:1.20.1-47.4.28`.

| Configuration | Build | Test | Install |
|---|---|---|---|
| Java 1.20.1 with Forge 47.4.28 | Planned | Planned | Planned |
| Different game version or Forge patch | Unsupported | Unsupported | Unsupported |
| Fabric, NeoForge, vanilla or Bedrock | Unsupported | Unsupported | Unsupported |
| Missing edition, version, loader or loader version | Unsupported | Unsupported | Unsupported |

Every case fails the execution gate. The demo displays the planned target in Games, Projects and local briefs. It never infers this target from an incomplete draft or detected folder. Discovery returns Unsupported without accessing files.

## First installation layout

The proposed fixture uses a disposable Windows client root with the standard Forge version profile and a local `mods/` directory. For future discovery, accept exactly one user-selected game root through `IReadOnlyGameFolder`. Read only the known relative metadata file:

```text
versions/1.20.1-forge-47.4.28/1.20.1-forge-47.4.28.json
```

Verify the profile ID, `inheritsFrom = 1.20.1`, launch target `forgeclient`, FML game and Forge version arguments and the `net.minecraftforge:fmlloader:1.20.1-47.4.28` library. The expected values come from the official installer archive's `version.json`. A folder name alone is insufficient evidence. Custom game directories, third-party instance layouts and dedicated servers require separate review. [Forge installer archive](https://maven.minecraftforge.net/net/minecraftforge/forge/1.20.1-47.4.28/forge-1.20.1-47.4.28-installer.jar)

Keep the project workspace separate from the game root. Installation needs a verified destination, explicit package and plan approval, and a recoverable change manifest. Discovery cannot authorize writes.

## Compatibility evidence

- The official MDK pins Minecraft 1.20.1, Forge 47.4.28, official mappings 1.20.1, Java 17 and Gradle wrapper 8.8. Its ForgeGradle selector is `[6.0,6.2)`. The [VOV-04 fixture](../../fixtures/forge-1.20.1/README.md) pins ForgeGradle 6.0.54 and records the wrapper checksums. [Forge MDK](https://maven.minecraftforge.net/net/minecraftforge/forge/1.20.1-47.4.28/forge-1.20.1-47.4.28-mdk.zip) · [Forge development prerequisites](https://docs.minecraftforge.net/en/1.20.1/gettingstarted/)
- The downloaded MDK, installer and JavaFML library matched their Maven SHA-1 sidecars. The MDK SHA-256 was `3a738a7511df78e9aa45333cc53b9c31f6f1c2984e7af8c510157535153c8906`. The installer was inspected as an archive only.
- A temporary independent probe compiled an original `@Mod` entry point with `javac -proc:none --release 17` against `net.minecraftforge:javafmllanguage:1.20.1-47.4.28`. The JAR contained class version 61, matching mod ID in the annotation and `META-INF/mods.toml`, and `pack.mcmeta`. This establishes JavaFML compilation and packaging only. [Forge JavaFML library](https://maven.minecraftforge.net/net/minecraftforge/javafmllanguage/1.20.1-47.4.28/javafmllanguage-1.20.1-47.4.28.jar)

## Verification still required

For GAME-01, review the exact Forge pin and client layout together. The [VOV-04 build record](../team/unassigned/entries/2026-12-15-vov-04-forge-fixture.md) covers packaging and reproducibility. Validate loading of that JAR in an isolated client and collect separate evidence for tests, installation and rollback before enabling any corresponding operation.
