namespace Modnex.Launcher.Core.Contracts;

public enum ProjectStatus { Draft, Planning, InProgress, BuildFailed, ReadyForReview, Installed, Archived }

public sealed record ModProject(
    Guid Id,
    string Name,
    string GameKey,
    string Description,
    string WorkspacePath,
    ProjectStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CreateProjectRequest(string Name, string GameKey, string Description, string WorkspacePath);

public interface IProjectManager
{
    Task<ModProject> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken);
    Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken);
}
