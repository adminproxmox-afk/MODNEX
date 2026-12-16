# Game registry and version checks

- Author: unconfirmed.
- Date: 2026-12-15
- Task: VOV-05 in REVIEW.
- Scope: [local registry](../../../modules/game-registry.md), Minecraft demo adapter 0.0.2, Games page, shell navigation, [console checks](../../../../tests/GameRegistry.Checks/Program.cs), solution and developer notes.
- Decisions: case-sensitive catalog keys and one built-in Minecraft entry. Separate reports for Build, Test and Install. Comparisons leave the project target and brief untouched. Unknown keys and missing adapters give Unsupported. Invalid reports and adapter failures give Unknown.
- Dependencies: the console project references the launcher and needs no new NuGet packages. The shared Core contracts are unchanged.
- Release checks with temporary SDK 10.0.203: `dotnet build Modnex.slnx -c Release --no-restore` succeeded with 0 warnings and 0 errors. `dotnet run --project tests/GameRegistry.Checks -c Release --no-build` passed 62 checks.
- External checks: the launcher built with `-p:OutputPath=bin/ContractReview/` with 0 warnings and 0 errors. The FND-01 harness passed 56 checks. Avalonia.Headless Release passed 37 checks each at 1280×820 and 900×620, including version edits, unsupported results, reset, search and navigation.
- Open: joint review of the existing target and shared contracts. This change enables no discovery, build, test or installation in the launcher. No game folders were accessed.
