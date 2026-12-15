# Asset manifest and provenance

- Author: unconfirmed.
- Date: 2026-12-15
- Task: VOV-06 in REVIEW.
- Changes: [asset module](../../../modules/asset-pipeline.md), embedded synthetic fixture, session catalog, Projects editor and navigation, [console checks](../../../../tests/AssetManifest.Checks/Program.cs), solution, task board and user documentation.
- Decisions: versioned, bounded JSON for PNG, JSON model and OGG metadata. Preserve declared source, credit, license, settings and transformation digests. Unknown credit and license use explicit null. Changes remain in memory. No shared contract edits or new package dependencies.
- Release verification using .NET SDK 10.0.203: `dotnet build Modnex.slnx -c Release --no-restore --nologo -p:BaseOutputPath=bin/Vov06/` succeeded with 0 warnings and 0 errors. Separate output kept the running launcher intact. The Release binaries for AssetManifest.Checks and GameRegistry.Checks passed 58 and 62 checks respectively.
- UI verification: external Avalonia.Headless Release harness passed 46 checks at 1280×820 and 46 at 900×620. Cases included sample details, processing history, invalid input, cancellation, switching projects, preserving unsubmitted edits and applying metadata.
- Open: review format and storage limits. Future actual imports, secure persistence and verification of file contents require workspace integration. No game installation or media files were read or changed.
