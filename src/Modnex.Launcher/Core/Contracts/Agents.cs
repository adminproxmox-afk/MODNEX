namespace Modnex.Launcher.Core.Contracts;

public enum ProviderAvailability { Unknown, Available, Unavailable, Misconfigured }
public enum AgentRunState { Queued, AwaitingApproval, Running, Succeeded, Failed, Cancelled }
public enum AgentEventKind { Progress, Output, ToolRequested, Completed, Failed, Cancelled }
public enum AgentProviderEventKind { Progress, Output, ToolRequested, Completed, Failed }

public sealed record ProviderDescriptor(string Key, string DisplayName, ProviderAvailability Availability, IReadOnlyList<string> Capabilities);
public sealed record ProviderToolCall(string ToolKey, string ArgumentsJson);
/// <summary>Provider output is untrusted input. The manager assigns scope/IDs, validates calls, timestamps, and sanitizes text.</summary>
public sealed record AgentProviderEvent(AgentProviderEventKind Kind, string Message, ProviderToolCall? ToolCall = null);

/// <summary>The manager verifies this snapshot and workspace binding before starting a run.</summary>
public sealed record AgentRunRequest(Guid ProjectId, Guid WorkspaceId, string ProviderKey, ApprovedBriefSnapshot ApprovedSnapshot);

public sealed record AgentRunHandle(Guid RunId, string ProviderKey, AgentRunState State);
public sealed record AgentEvent(Guid RunId, DateTimeOffset AtUtc, AgentEventKind Kind, string SafeMessage, AgentToolRequest? ToolRequest = null);
public sealed record AgentRunResult(Guid RunId, AgentRunState State, string? Summary, IReadOnlyList<Diagnostic> Diagnostics);

/// <summary>Events are one-shot in this foundation; persistence and resume semantics remain out of scope.</summary>
public sealed record AgentRunSession(AgentRunHandle Handle, IAsyncEnumerable<AgentEvent> Events, Task<AgentRunResult> Completion);
public sealed record AgentExecutionRequest(Guid RunId, AgentRunRequest Request);

public interface IAgentProvider
{
    string Key { get; }
    Task<ProviderDescriptor> GetStatusAsync(CancellationToken cancellationToken);
    IAsyncEnumerable<AgentProviderEvent> ExecuteAsync(AgentExecutionRequest request, CancellationToken cancellationToken);
}

public interface IAgentManager
{
    Task<IReadOnlyList<ProviderDescriptor>> ListProvidersAsync(CancellationToken cancellationToken);
    Task<AgentRunSession> StartAsync(AgentRunRequest request, CancellationToken cancellationToken);
    Task CancelAsync(Guid runId, CancellationToken cancellationToken);
}
