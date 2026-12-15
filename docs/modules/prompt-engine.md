# Prompt Engine

- Owner: Daniil.
- Current: `GenerateBrief` builds a fixed demo string inside `MainViewModel`; it is not a prompt-engine service and does not validate game context.
- Draft: `IPromptEngine`, `PromptContext`, `TaskBrief`.
- Next: extract deterministic brief creation into an application service, include verified adapter capabilities and surface open questions. Store provenance/version of instructions used.
- Acceptance: tests verify missing game/version constraints remain questions and user text cannot inject permissions or claim unsupported capabilities.
