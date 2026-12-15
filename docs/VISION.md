# Vision

## Problem

Making a game mod often requires discovering a game's formats, choosing tools and versions, preparing a workspace, implementing assets/code, and validating installation. A general-purpose coding agent lacks that game-specific context and a safe, reviewable workflow by default.

## Product

MODARA aims to be a desktop mod-development environment where a creator describes an outcome, selects a game and provider, reviews a concrete task plan, then supervises the work through build, test, and install. The launcher coordinates tools; it is not itself a game launcher, a generic chat client, or a promise that an agent can mod every game.

## Principles

- Show what is implemented and what is planned.
- Keep the creator in control of scope, file access, commands, and installation.
- Make game/version/loader requirements explicit.
- Prefer inspectable artifacts and reproducible steps over opaque automation.
- Start as a modular desktop application; split deployment only when a real operational need appears.

## Initial scope and success

The foundation establishes navigation, core concepts, a visible demonstration, and architecture/documentation boundaries. It succeeds when a contributor can understand the intended lifecycle and add the first real adapter/provider without confusing a mock with a working integration. Long-term usability should be measured by task completion, successful reproducible builds, recovery from failed agent runs, and user confidence in permissions.

## Open questions

Which Minecraft edition and loader should be first? Should provider integrations use installed CLI tools, SDK/API access, or both? How should generated assets and licenses be attributed? Which Windows isolation mechanism is a realistic baseline?
