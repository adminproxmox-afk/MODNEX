namespace Modnex.Launcher.Core.Contracts;

public enum ProviderAvailability { Unknown, Available, Unavailable, Misconfigured }
public enum AgentRunState { Queued, AwaitingApproval, Running, Succeeded, Failed, Cancelled }
public enum AgentEventKind { Progress, Output, ToolRequested, Completed, Failed, Cancelled }
public enum AgentProviderEventKind { Progress, Output, ToolRequested, Completed, Failed }
public enum AgentFailureCode
{
    ProviderUnavailable,
    AuthenticationRequired,
    RateLimited,
    Timeout,
    TransportFailure,
    InvalidResponse,
    ContentRejected,
    CancellationUnconfirmed,
    Internal
}

public sealed record ProviderDescriptor(string Key, string DisplayName, ProviderAvailability Availability, IReadOnlyList<string> Capabilities);
public sealed record ProviderToolCall(string ToolKey, string ArgumentsJson);
/// <summary>Provider output is untrusted input. The manager assigns scope/IDs, validates calls, timestamps, and sanitizes text.</summary>
public sealed record AgentProviderEvent(AgentProviderEventKind Kind, string Message, ProviderToolCall? ToolCall = null, AgentFailureCode? FailureCode = null);

/// <summary>The manager verifies this snapshot and workspace binding before starting a run.</summary>
public sealed record AgentRunRequest(Guid ProjectId, Guid WorkspaceId, string ProviderKey, ApprovedBriefSnapshot ApprovedSnapshot);

public sealed record AgentRunHandle(Guid RunId, string ProviderKey, AgentRunState State);
/// <summary>Failure text must be host-generated/sanitized; never copy provider exception messages or raw payloads.</summary>
public sealed record AgentRunFailure(AgentFailureCode Code, bool Retryable, string SafeMessage);
/// <summary>Sequence is manager-assigned, starts at 1, and strictly increases within a run.</summary>
public sealed record AgentEvent(Guid RunId, long Sequence, DateTimeOffset AtUtc, AgentEventKind Kind, string SafeMessage, AgentToolRequest? ToolRequest = null, AgentRunFailure? Failure = null);
public sealed record AgentRunResult(Guid RunId, AgentRunState State, string? Summary, IReadOnlyList<Diagnostic> Diagnostics, AgentRunFailure? Failure = null);

/// <summary>Events are a single-consumer, one-shot stream; it ends after one terminal event. Completion is authoritative and completes after the stream. Persistence/resume are deferred.</summary>
public sealed record AgentRunSession(AgentRunHandle Handle, IAsyncEnumerable<AgentEvent> Events, Task<AgentRunResult> Completion);
public sealed record AgentExecutionRequest(Guid RunId, AgentRunRequest Request);

public interface IAgentProvider
{
    string Key { get; }
    Task<ProviderDescriptor> GetStatusAsync(CancellationToken cancellationToken);
    /// <summary>Cancellation requests cooperative stop. Expected provider failures use typed events; raw exception text is never a user-facing diagnostic.</summary>
    IAsyncEnumerable<AgentProviderEvent> ExecuteAsync(AgentExecutionRequest request, CancellationToken cancellationToken);
}

public interface IAgentManager
{
    Task<IReadOnlyList<ProviderDescriptor>> ListProvidersAsync(CancellationToken cancellationToken);
    /// <summary>The token cancels admission/start only. Use CancelAsync to stop an accepted run; cancellation is idempotent and terminal runs are unchanged.</summary>
    Task<AgentRunSession> StartAsync(AgentRunRequest request, CancellationToken cancellationToken);
    Task CancelAsync(Guid runId, CancellationToken cancellationToken);
}
