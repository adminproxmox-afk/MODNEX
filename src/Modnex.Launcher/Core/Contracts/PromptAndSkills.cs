namespace Modnex.Launcher.Core.Contracts;

public sealed record PromptContext(string GameKey, string? GameVersion, string? ModLoader, IReadOnlyList<string> Capabilities, IReadOnlyList<string> SkillIds);
public sealed record TaskBrief(string Title, string Goal, IReadOnlyList<string> Requirements, IReadOnlyList<string> Constraints, IReadOnlyList<string> OpenQuestions);
public sealed record SkillDescriptor(string Id, string Version, string Name, string Source, string TrustState);

public interface IPromptEngine
{
    Task<TaskBrief> CreateBriefAsync(string userIdea, PromptContext context, CancellationToken cancellationToken);
}

public interface ISkillsCatalog
{
    Task<IReadOnlyList<SkillDescriptor>> ListAsync(string? gameKey, CancellationToken cancellationToken);
    Task<IReadOnlyList<SkillDescriptor>> ResolveAsync(IReadOnlyList<string> skillIds, string gameKey, CancellationToken cancellationToken);
}
