# Game Registry

Vova owns the [in-memory registry](../../src/Modnex.Launcher/GameSystems/GameRegistry.cs). Its built-in catalog v1 lists one [Minecraft target](../reviews/VOV-03-minecraft-target.md). There is no persistence, remote catalog, plugin loading or installation scan.

Each registration binds a stable, case-sensitive game key to `GameMetadata`, a catalog source and revision, a reference target and an optional adapter. Duplicate keys, mismatched targets or adapters and missing version labels are rejected. The catalog status describes the reference target only.

## Capability reports

Games requests separate Build, Test and Install reports for the exact target. The adapter owns compatibility rules. The registry checks the target, operation, adapter version, schema v1, UTC timestamp and report shape. A Verified report must also pass `IsVerifiedFor`. The UI shows the reported state and limitations. It clears previous results when either version changes.

| Case | Result |
|---|---|
| Exact Java 1.20.1 with Forge 47.4.28 | Planned for all three operations |
| Other edition, game version, loader or patch, or incomplete Minecraft target | Unsupported |
| Unknown key or operation, missing adapter | Unsupported with a registry diagnostic. The adapter version is empty when no adapter exists. |
| Inconsistent report or adapter failure | Unknown with a sanitized diagnostic |
| Caller cancellation | Propagated to the caller |

Neither catalog status nor a compatibility query authorizes execution. The [shared gates](../INTEGRATION.md#target-and-pipeline) remain in force. The current adapter provides no Verified reports. See [repeatable checks](../TESTING.md) and [UI behavior](../UI_UX.md).
