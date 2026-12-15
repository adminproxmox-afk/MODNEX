# Prompt Engine

- Owner: Daniil.
- Current: `GenerateBrief` builds a fixed demo string inside `MainViewModel`; it is not a prompt-engine service and does not validate game context.
- Approved contract direction: `TaskBrief` has editable idea/title/goal/requirements/user constraints/acceptance criteria/questions; enforced constraints and verified evidence stay in `ResolvedBriefContext`. The approved snapshot pins brief and context revision/hash.
- Types: `IPromptEngine`, `PromptContext`, `TaskBrief`, `ResolvedBriefContext`, `ApprovedBriefSnapshot`.
- Next: extract deterministic brief creation into an application service, resolve capabilities/skills from trusted services, canonicalize/hash snapshots and surface blocking questions.
- Acceptance: tests verify missing game/version constraints remain questions and user text cannot inject permissions or claim unsupported capabilities.
