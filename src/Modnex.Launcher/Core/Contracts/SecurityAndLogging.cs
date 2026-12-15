using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Modnex.Launcher.Core.Contracts;

public sealed record LauncherConfiguration(string ProjectsRoot, string PreferredLanguage, string Theme);
public sealed record LauncherEvent(string Name, DateTimeOffset OccurredAt, Guid? ProjectId, string? Summary);

public interface IApplicationLifecycle
{
    Task StartAsync(CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
}

public interface IConfigurationStore
{
    Task<LauncherConfiguration> LoadAsync(CancellationToken cancellationToken);
    Task SaveAsync(LauncherConfiguration configuration, CancellationToken cancellationToken);
}

public interface IApplicationEventSink
{
    Task PublishAsync(LauncherEvent appEvent, CancellationToken cancellationToken);
}

public enum RequestedOperationKind { ReadFile = 1, WriteFile, ExecuteProcess, NetworkAccess, InstallMod, DeleteFile }

public sealed record ToolRequest(
    OperationScope Scope, RequestedOperationKind Kind, string Target, ImmutableArray<string> Arguments);

public sealed record ApprovalRequest(ToolRequest Action, DateTimeOffset ExpiresAtUtc, string Rationale)
{
    [JsonIgnore]
    public string Digest => ContractHash.Compute(new { SchemaVersion = 1, Action, ExpiresAtUtc });
}

public sealed record ApprovalDecision(Guid ApprovalId, string RequestDigest, bool Approved, string? Reason)
{
    // The executor also checks the trusted approval record, current policy and replay state.
    public bool Matches(ApprovalRequest request, DateTimeOffset now) =>
        Approved && ApprovalId != Guid.Empty && now < request.ExpiresAtUtc &&
        Enum.IsDefined(request.Action.Kind) && RequestDigest == request.Digest;
}

public interface IOperationApproval
{
    Task<ApprovalDecision> RequestAsync(ApprovalRequest request, CancellationToken cancellationToken);
}

public interface IOperationJournal
{
    Task RecordAsync(OperationScope scope, string actor, RequestedOperationKind kind, string requestDigest,
        string outcome, DateTimeOffset occurredAt, CancellationToken cancellationToken);
}

public interface IAppLogger
{
    void Info(string message, IReadOnlyDictionary<string, object?>? properties = null);
    void Warning(string message, IReadOnlyDictionary<string, object?>? properties = null);
    void Error(string message, Exception? exception = null, IReadOnlyDictionary<string, object?>? properties = null);
}
