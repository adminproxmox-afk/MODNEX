# Game adapters

The first [Minecraft target](reviews/VOV-03-minecraft-target.md) is Java Edition 1.20.1 with Forge 47.4.28. The demo adapter reports Planned for this exact combination and Unsupported for other targets. Discovery and execution remain unavailable.

## Adapter responsibilities

A concrete adapter should identify the supported game edition/version/loader range, report capabilities, discover installations only with consent, validate project prerequisites, define mod artifact/build/test/install formats, and provide compatibility evidence. Keep common project lifecycle in Core; do not put game rules in UI conditionals.

## Contract direction

Prefer a small adapter descriptor plus focused operations (capability discovery, project setup, build/test/install) when those operations exist. Results should be typed and include evidence, warnings, and unsupported cases. Version capability data and adapter implementation version must be recorded with a project/run.

Before declaring support, verify the selected profile on disposable fixtures and test missing tools, malformed installs, permission denial and rollback.
