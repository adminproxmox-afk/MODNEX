# VOV-01 contract proposals

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: VOV-01 in review, DAN-01 in progress, joint approval pending under FND-01.
- Goal: respond to the five UI and game questions in the supplied DAN-01 contract review and include asset provenance.
- Work: checked the supplied review against the shared C# drafts, adapter skeleton, UI and proposed data schema. Recorded the proposals in [VOV-01](../../../reviews/VOV-01-contract-review.md). Updated both task boards, the integration note and this coordination log to reflect parallel review.
- Decisions pending: workspace selection, target and capability shape, discovery, stage outcomes and recovery, brief provenance and asset metadata. VOV-03 owns selection of the Minecraft target.
- Build check on the code baseline with temporary SDK 10.0.203: `dotnet build Modnex.slnx --nologo --no-restore` failed with 10 warnings and 2 errors because the running launcher held the Debug executable. Repeating with `-p:OutputPath=bin/ContractReview/` succeeded with 0 warnings and 0 errors.
- Verification scope: documentation and existing build only. The proposals need review and implementation before behavioral testing.
- Next: both owners reconcile the open decisions at FND-01 and update the contracts, consumers and integration document together.
