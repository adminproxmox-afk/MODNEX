namespace Modnex.Launcher.Core.Contracts;

public sealed record WorkspaceRequest(Guid ProjectId, string RootPath);
public sealed record WorkspaceContext(Guid ProjectId, string RootPath, IReadOnlyList<string> AllowedRelativePaths);

public interface IWorkspaceManager
{
    Task<WorkspaceContext> PrepareAsync(WorkspaceRequest request, CancellationToken cancellationToken);
    Task<bool> IsPathAllowedAsync(WorkspaceContext context, string path, CancellationToken cancellationToken);
}
