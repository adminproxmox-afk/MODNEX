namespace Modnex.Launcher.Core.Contracts;

public enum ProjectStatus { Draft, Planning, InProgress, BuildFailed, ReadyForReview, Installed, Archived }

public sealed record ModProject(
    Guid Id,
    string Name,
    GameTarget Target,
    string Description,
    Guid? WorkspaceId,
    ProjectStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CreateProjectRequest(string Name, GameTarget Target, string Description, Guid? WorkspaceId = null);

public interface IProjectManager
{
    Task<ModProject> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken);
    Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken);
    Task<ModProject> BindWorkspaceAsync(Guid projectId, Guid workspaceId, CancellationToken cancellationToken);
}
