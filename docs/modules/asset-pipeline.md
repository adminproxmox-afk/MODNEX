# Asset Pipeline

Vova owns the [manifest](../../src/Modnex.Launcher/AssetPipeline/AssetManifest.cs) and [session catalog](../../src/Modnex.Launcher/AssetPipeline/SessionAssetCatalog.cs). VOV-06 is in review. Projects can display, validate and replace metadata in memory. There is no asset import, conversion, generation, Blender integration, game access or automatic license verification.

## Manifest v1

The [embedded example](../../src/Modnex.Launcher/AssetPipeline/sample.manifest.json) is a synthetic fixture. Credits, licenses, processing history and hashes are examples. The hashes cover sample labels only. No media files accompany the fixture.

The JSON root requires `schemaVersion` equal to 1 and an ordered `assets` array. All fields below must be present. Unknown and duplicate fields are rejected.

| Field | Meaning |
|---|---|
| `relativePath`, `kind` | Unique logical path within the project. The first metadata profile pairs Texture with .png, Model with .json and Sound with .ogg. Extensions do not validate file contents. |
| `origin`, `source` | Original, ThirdParty or Generated. Record an origin label or public HTTPS URL without credentials, query or fragment. For generated assets include the tool version and a nonsecret run reference. |
| `attribution`, `license` | Credit line and declared license identifier or terms reference. Use explicit null for either unknown value. The UI counts records missing either field. All declarations need review before redistribution. |
| `sourceSha256`, `importSettings` | Declared original digest in 64 lowercase hexadecimal characters and a short description of import settings. Settings are inert text. |
| `history` | Ordered array of up to eight steps. Each records `tool`, `version`, `settings` and `outputSha256`. Input is the previous output, starting with the source digest. |

## Storage and limits

- The catalog maps session project IDs to immutable manifests. It projects only the path, kind and latest declared digest into the existing [inventory contract](../../src/Modnex.Launcher/Core/Contracts/GamesAndPipeline.cs). With no transformations the source digest is used. Pipeline artifact hashes remain separate.
- The JSON input and its formatted round trip each have a 256 KiB UTF-8 limit. Maximum depth is 10 with up to 64 entries. Text fields take one line of up to 256 characters. Validation completes before replacement. Errors leave the previous manifest intact.
- Paths have up to 240 characters, with lowercase ASCII letters, digits, dots, underscores, hyphens and forward slashes. Empty segments, leading or trailing dots and Windows device names are rejected. Paths never resolve to files here.
- No credentials, private prompts or local machine paths belong in metadata. No source URL is fetched. Closing the launcher clears all edits. Future persistence and file verification need Workspace Manager review with Daniil, scoped authorization and a fresh hash of the actual bytes.

See [UI behavior](../UI_UX.md) and [repeatable checks](../TESTING.md).
