# Skills Manager

- Owner: Daniil.
- Current: static category names in UI, no skill documents loaded.
- Approved contract direction: `ISkillsCatalog` resolves against a full `GameTarget` and returns version/source/hash/trust pins.
- Types: `ISkillsCatalog`, `SkillDescriptor`, `ResolvedSkillReference`.
- Responsibilities: version/provenance/trust metadata, compatibility resolution and context packaging. Skills provide instructions; they never grant tools or permissions.
- Open: manifest schema, sources, review/signing and update policy.
- Acceptance: deterministic resolution tests, invalid manifest rejection, no path escape, and skills recorded with the run.
