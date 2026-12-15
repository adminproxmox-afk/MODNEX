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

public enum RequestedOperationKind { ReadFile, WriteFile, ExecuteProcess, NetworkAccess, InstallMod, DeleteFile }
public sealed record ApprovalRequest(Guid RunId, RequestedOperationKind Kind, string Target, string Rationale);
public sealed record ApprovalDecision(bool Approved, string? Reason);

public interface IOperationApproval
{
    Task<ApprovalDecision> RequestAsync(ApprovalRequest request, CancellationToken cancellationToken);
}

public interface IOperationJournal
{
    Task RecordAsync(Guid runId, string actor, string operation, string outcome, DateTimeOffset occurredAt, CancellationToken cancellationToken);
}

public interface IAppLogger
{
    void Info(string message, IReadOnlyDictionary<string, object?>? properties = null);
    void Warning(string message, IReadOnlyDictionary<string, object?>? properties = null);
    void Error(string message, Exception? exception = null, IReadOnlyDictionary<string, object?>? properties = null);
}
