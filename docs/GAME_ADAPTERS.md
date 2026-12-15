# Game adapters

Minecraft is seeded as demonstration metadata only. No edition, version, loader, installation scanner, or adapter behavior is implemented. The UI must describe its support as planned/incomplete.

## Adapter responsibilities

A concrete adapter should identify the supported game edition/version/loader range, report capabilities, discover installations only with consent, validate project prerequisites, define mod artifact/build/test/install formats, and provide compatibility evidence. Keep common project lifecycle in Core; do not put game rules in UI conditionals.

## Contract direction

Prefer a small adapter descriptor plus focused operations (capability discovery, project setup, build/test/install) when those operations exist. Results should be typed and include evidence, warnings, and unsupported cases. Version capability data and adapter implementation version must be recorded with a project/run.

Before declaring support, verify on real supported versions and fixtures, document edition boundaries, and test missing tools, malformed installs, permission denial, and rollback. First decision still needed: Java vs Bedrock and target Minecraft loader.
