# Game Registry

- Owner: Vova.
- Current: local game catalog with versioned adapter capability queries; Minecraft is marked Planned for Java Edition 1.20.1 / Forge 47.4.28. No installation discovery is implemented.
- Approved contract direction: shared exact `GameTarget`; `GameCapabilities` report is for one `GameOperation`, exact target, adapter version and schema version. `Verified` for one operation does not imply other operations.
- Types: `GameMetadata`, `GameTarget`, `GameCapabilities`, `IGameAdapter`, optional `IGameInstallationDiscovery`, `CapabilitySupportState`.
- `IGameAdapter.AdapterVersion` identifies capability evidence; only complete targets with current schema, exact target/operation/version, UTC timestamp, and no error diagnostics can be Verified.
- Next: the selected target and shared contract foundation were reviewed by both owners per Daniil's report. The built-in adapter remains Planned until runtime capability evidence exists. UI must display unknown, planned, partial, verified and unsupported states distinctly.
- Acceptance: registry entries have source/version, adapter availability, limitations, and tests for unknown games/versions.
