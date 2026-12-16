# Asset Pipeline

- Owner: Vova.
- Current: bounded schema-versioned JSON manifest with path, source, hash, license, attribution and transformation history checks; session-only catalog/editor projects entries as `AssetDescriptor` through `IAssetCatalog`.
- Limits: no image/model/audio import, generation, conversion, persistence, or Blender integration. The included manifest is sample data and the catalog is not durable storage.
- Next: choose supported formats and tools only after an actual mod pipeline exists. Track source, license/provenance, hashes and import settings.
- Acceptance: fixture round trips, validation/error reporting, provenance, and bounded resource use. No 3D editor/marketplace is in MVP scope.
