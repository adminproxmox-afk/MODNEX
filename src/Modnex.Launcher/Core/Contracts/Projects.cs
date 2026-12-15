namespace Modnex.Launcher.Core.Contracts;

public enum ProjectStatus
{
    Draft,
    Planning,
    InProgress,
    BuildFailed,
    ReadyForReview,
    Installed,
    Archived
}

/// <summary>Game and exact modding target selected for a project. Incomplete values are valid only for drafts.</summary>
public sealed record GameTarget(
    string GameKey,
    string? Edition,
    string? GameVersion,
    LoaderSelection Loader);

public enum LoaderState { Unspecified, NotApplicable, Selected }

public sealed record LoaderSelection(LoaderState State, string? Key = null, string? Version = null);

public sealed record ModProject(
    Guid Id,
    string Name,
    GameTarget Target,
    string Description,
    Guid? WorkspaceId,
    ProjectStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CreateProjectRequest(
    string Name,
    GameTarget Target,
    string Description,
    Guid? WorkspaceId);

public sealed record UpdateProjectMetadataRequest(string Name, GameTarget Target, string Description, Guid? WorkspaceId);

public interface IProjectManager
{
    Task<ModProject> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken);
    Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken);
    Task<ModProject> UpdateMetadataAsync(Guid projectId, UpdateProjectMetadataRequest request, CancellationToken cancellationToken);
    Task<ModProject> TransitionStatusAsync(Guid projectId, ProjectStatus nextStatus, CancellationToken cancellationToken);
}
