using System.Collections.Immutable;

namespace Modnex.Launcher.Core.Contracts;

public sealed record WorkspaceBinding(Guid WorkspaceId, string DisplayPath);

/// <summary>Correlation IDs only. Each operation must resolve the current binding and authorization.</summary>
public sealed record OperationScope
{
    public Guid OperationId { get; }
    public Guid ProjectId { get; }
    public Guid WorkspaceId { get; }
    public Guid? RunId { get; }

    public OperationScope(Guid operationId, Guid projectId, Guid workspaceId, Guid? runId = null)
    {
        if (operationId == Guid.Empty || projectId == Guid.Empty || workspaceId == Guid.Empty || runId == Guid.Empty)
            throw new ArgumentException("Operation scope identifiers must be non-empty.");

        OperationId = operationId;
        ProjectId = projectId;
        WorkspaceId = workspaceId;
        RunId = runId;
    }
}

/// <summary>Only the local picker supplies a root. Resolve, authorize and perform each access together.</summary>
public interface IWorkspaceManager
{
    Task<WorkspaceBinding> BindAsync(string selectedRoot, CancellationToken cancellationToken);
    Task<WorkspaceBinding?> ResolveAsync(Guid workspaceId, CancellationToken cancellationToken);
    Task<ImmutableArray<byte>> ReadAsync(OperationScope scope, string relativePath, CancellationToken cancellationToken);
    Task WriteAsync(OperationScope scope, string relativePath, ImmutableArray<byte> content, CancellationToken cancellationToken);
}
