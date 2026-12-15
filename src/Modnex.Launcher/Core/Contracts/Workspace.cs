namespace Modnex.Launcher.Core.Contracts;

public enum WorkspaceAvailability { Available, Missing, Inaccessible }

/// <summary>The display path is informational. WorkspaceId is a local lookup key, not an access grant.</summary>
public sealed record WorkspaceBinding(Guid WorkspaceId, string DisplayPath, WorkspaceAvailability Availability);
public sealed record BindWorkspaceRequest(string UserSelectedPath);

/// <summary>
/// One mediated file operation. Kind must be EnumerateFiles, ReadFile, WriteFile or DeleteFile.
/// Implementations must resolve and validate the path while performing the operation.
/// </summary>
public sealed record WorkspaceFileOperationRequest(
    Guid OperationId,
    Guid ProjectId,
    Guid WorkspaceId,
    Guid? RunId,
    RequestedOperationKind Kind,
    string RelativePath,
    string RequestDigest,
    ReadOnlyMemory<byte>? Content = null,
    string? ExpectedSha256 = null,
    ApprovalGrant? Approval = null);

public sealed record WorkspaceFileOperationResult(
    OperationOutcome Outcome,
    ReadOnlyMemory<byte>? Content,
    string? ResultSha256,
    IReadOnlyList<Diagnostic> Diagnostics);

public interface IWorkspaceManager
{
    Task<WorkspaceBinding> BindAsync(BindWorkspaceRequest request, CancellationToken cancellationToken);
    Task<WorkspaceBinding?> GetBindingAsync(Guid workspaceId, CancellationToken cancellationToken);
    Task<WorkspaceFileOperationResult> ExecuteFileOperationAsync(WorkspaceFileOperationRequest request, CancellationToken cancellationToken);
}
