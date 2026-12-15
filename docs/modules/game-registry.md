# Game Registry

- Owner: Vova.
- Current: a single hand-authored Minecraft demo label; no registry model or persistence.
- Approved contract direction: shared exact `GameTarget`; `GameCapabilities` report is for one `GameOperation`, exact target, adapter version and schema version. `Verified` for one operation does not imply other operations.
- Types: `GameMetadata`, `GameTarget`, `GameCapabilities`, `IGameAdapter`, optional `IGameInstallationDiscovery`, `CapabilitySupportState`.
- Next: VOV-03 chooses target, then implement stable game keys and capability evidence. UI must display unknown, planned, partial, verified and unsupported states distinctly.
- Acceptance: registry entries have source/version, adapter availability, limitations, and tests for unknown games/versions.
