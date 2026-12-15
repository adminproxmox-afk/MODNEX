# Game adapters

Minecraft is seeded as demonstration metadata only. No edition, version, loader, installation scanner, or adapter behavior is implemented. The UI must describe its support as planned/incomplete.

## Adapter responsibilities

A concrete adapter should identify the supported game edition/version/loader range, report capabilities, discover installations only with consent, validate project prerequisites, define mod artifact/build/test/install formats, and provide compatibility evidence. Keep common project lifecycle in Core; do not put game rules in UI conditionals.

## Approved contract direction

`GameTarget` is shared by projects, brief context, capability queries and pipeline operations. `GameCapabilities` is evidence for one exact target and one `GameOperation`; it includes support state, adapter/schema version, timestamp, limitations and structured diagnostics. A report for Build does not establish Test or Install support. `LoaderSelection` distinguishes Unspecified, NotApplicable and Selected; only the adapter decides applicability.

Discovery accepts a user-selected `IReadOnlyDirectoryScope`; adapter code gets enumeration/read operations but no raw machine path or write methods. Return typed outcomes/candidates and evidence. Discovery does not authorize install.

Before declaring support, verify on real supported versions and fixtures, document edition boundaries, and test missing tools, malformed installs, permission denial, and rollback. VOV-03 still needs to choose Java/Bedrock, version and loader.
