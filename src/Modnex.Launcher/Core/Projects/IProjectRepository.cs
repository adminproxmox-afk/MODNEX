using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.Core.Projects;

public interface IProjectRepository
{
    Task<ModProject> CreateAsync(ModProject project, CancellationToken cancellationToken);
    Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken);
    Task<ModProject?> UpdateMetadataAsync(ModProject project, ProjectStatus expectedStatus, DateTimeOffset expectedUpdatedAt, CancellationToken cancellationToken);
    Task<ModProject?> UpdateStatusAsync(Guid projectId, ProjectStatus expectedStatus, DateTimeOffset expectedUpdatedAt,
        ProjectStatus status, DateTimeOffset updatedAt, CancellationToken cancellationToken);
}
