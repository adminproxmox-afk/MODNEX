using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Modnex.Launcher.Core.Contracts;

public enum SkillTrustState { Unknown, Trusted, Rejected }

public sealed record SkillDescriptor(
    string Id, string Version, string Name, string Source, string ContentHash, SkillTrustState TrustState);

public sealed record PromptContext(
    Guid ProjectId,
    Guid? WorkspaceId,
    GameTarget Target,
    string ProviderKey,
    string ProviderVersion,
    string PromptEngineVersion,
    ImmutableArray<GameCapabilities> Capabilities,
    ImmutableArray<SkillDescriptor> Skills,
    ImmutableArray<string> EnforcedConstraints);

public sealed record BriefQuestion(string Id, string Source, string Text, bool Blocking, string? Answer);

public sealed record TaskBrief(
    string Idea,
    string Title,
    string Goal,
    ImmutableArray<string> Requirements,
    ImmutableArray<string> UserConstraints,
    ImmutableArray<string> AcceptanceCriteria,
    ImmutableArray<BriefQuestion> OpenQuestions);

public sealed record BriefReference(Guid BriefId, int Revision, string ContentHash);

/// <summary>Immutable review payload. Approval is recorded separately against Reference.</summary>
public sealed record BriefSnapshot
{
    public const int SchemaVersion = 1;
    public BriefReference Reference { get; }
    public TaskBrief Brief { get; }
    public PromptContext Context { get; }

    [JsonConstructor]
    public BriefSnapshot(BriefReference reference, TaskBrief brief, PromptContext context)
        : this(reference?.BriefId ?? throw new JsonException("Missing brief reference."), reference.Revision, brief, context)
    {
        if (Reference != reference)
            throw new JsonException("The stored brief or context does not match its reference.");
    }

    public BriefSnapshot(Guid briefId, int revision, TaskBrief brief, PromptContext context)
    {
        if (briefId == Guid.Empty)
            throw new ArgumentException("Expected a brief ID.", nameof(briefId));
        ArgumentOutOfRangeException.ThrowIfLessThan(revision, 1);
        ArgumentNullException.ThrowIfNull(brief);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(context.Target);
        if (context.Capabilities.Any(report => report.Target != context.Target))
            throw new ArgumentException("Capability evidence belongs to a different target.", nameof(context));

        Brief = brief;
        Context = context;
        var hash = ContractHash.Compute(new { SchemaVersion, briefId, revision, Brief, Context });
        Reference = new BriefReference(briefId, revision, hash);
    }
}

public interface IPromptEngine
{
    Task<TaskBrief> CreateBriefAsync(string userIdea, PromptContext context, CancellationToken cancellationToken);
}

public interface ISkillsCatalog
{
    Task<IReadOnlyList<SkillDescriptor>> ListAsync(string? gameKey, CancellationToken cancellationToken);
    Task<IReadOnlyList<SkillDescriptor>> ResolveAsync(IReadOnlyList<string> skillIds, string gameKey, CancellationToken cancellationToken);
}
