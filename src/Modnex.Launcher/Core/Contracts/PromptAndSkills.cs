namespace Modnex.Launcher.Core.Contracts;

public enum SkillTrustState { Unknown, Reviewed, Trusted, Rejected }

public sealed record ResolvedSkillReference(
    string Key,
    string Version,
    string Source,
    string ContentSha256,
    SkillTrustState Trust);

public sealed record SkillDescriptor(
    string Id,
    string Version,
    string Name,
    string Source,
    string ContentSha256,
    SkillTrustState Trust);

public sealed record BriefQuestion(Guid Id, string SourceKey, string Question, string? Answer, bool BlocksExecution);

/// <summary>User-editable content. Enforced rules and verified game evidence live in ResolvedBriefContext.</summary>
public sealed record TaskBrief(
    string OriginalIdea,
    string Title,
    string Goal,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> UserConstraints,
    IReadOnlyList<string> AcceptanceCriteria,
    IReadOnlyList<BriefQuestion> Questions);

public sealed record PromptContext(
    string OriginalIdea,
    GameTarget Target,
    GameCapabilities? CapabilityEvidence,
    IReadOnlyList<ResolvedSkillReference> Skills);

/// <summary>Resolved inputs are pinned with the user-approved brief revision.</summary>
public sealed record ResolvedBriefContext(
    GameTarget Target,
    string ProviderKey,
    GameCapabilities? CapabilityEvidence,
    IReadOnlyList<ResolvedSkillReference> Skills,
    IReadOnlyList<string> EnforcedConstraints);

/// <summary>ContentHash is lowercase SHA-256 over a versioned canonical representation of Brief and Context.</summary>
public sealed record ApprovedBriefSnapshot(
    Guid BriefId,
    int Revision,
    string SchemaVersion,
    string PromptEngineVersion,
    string ContentHash,
    Guid ApprovalId,
    DateTimeOffset ApprovedAtUtc,
    TaskBrief Brief,
    ResolvedBriefContext Context);

public interface IPromptEngine
{
    Task<TaskBrief> CreateBriefAsync(PromptContext context, CancellationToken cancellationToken);
}

public interface ISkillsCatalog
{
    Task<IReadOnlyList<SkillDescriptor>> ListAsync(GameTarget? target, CancellationToken cancellationToken);
    Task<IReadOnlyList<ResolvedSkillReference>> ResolveAsync(IReadOnlyList<string> skillIds, GameTarget target, CancellationToken cancellationToken);
}
