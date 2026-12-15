using System.Collections.Immutable;

namespace Modnex.Launcher.Core.Contracts;

public enum ProviderAvailability { Unknown, Available, Unavailable, Misconfigured }
public enum AgentRunState { Queued, AwaitingApproval, Running, Succeeded, Failed, Cancelled }
public enum AgentOutcome { Succeeded = 1, Failed, Cancelled }
public enum AgentEventKind { StateChanged, Message, ToolRequested, ArtifactProduced, Diagnostic }

public sealed record ProviderDescriptor(
    string Key, string DisplayName, string Version, ProviderAvailability Availability, ImmutableArray<string> Capabilities);

/// <summary>The manager resolves the reviewed reference and checks the current binding before dispatch.</summary>
public sealed record AgentRunRequest
{
    public Guid RunId { get; }
    public BriefSnapshot Snapshot { get; }

    public AgentRunRequest(Guid runId, BriefSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (runId == Guid.Empty || snapshot.Context.ProjectId == Guid.Empty ||
            snapshot.Context.WorkspaceId is not Guid workspaceId || workspaceId == Guid.Empty)
            throw new ArgumentException("An agent run requires run, project and workspace IDs.");
        if (snapshot.Context.Target.GameVersion is null ||
            snapshot.Context.Target.Loader.State == LoaderState.Unspecified ||
            snapshot.Brief.OpenQuestions.Any(question => question.Blocking))
            throw new ArgumentException("Resolve blocking questions before dispatch.", nameof(snapshot));

        RunId = runId;
        Snapshot = snapshot;
    }
}

public sealed record AgentRunHandle(Guid RunId, string ProviderKey, AgentRunState State);
public sealed record AgentEvent(
    Guid RunId, DateTimeOffset At, AgentEventKind Kind, string Message,
    AgentRunState? State = null, ToolRequest? Tool = null);
public sealed record AgentRunResult(
    Guid RunId, AgentOutcome Outcome, ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<ArtifactRef> Artifacts);

public interface IAgentProvider
{
    string Key { get; }
    Task<ProviderDescriptor> GetStatusAsync(CancellationToken cancellationToken);
    Task<AgentRunResult> RunAsync(
        AgentRunRequest request, IProgress<AgentEvent> events, CancellationToken cancellationToken);
}

public interface IAgentManager
{
    Task<IReadOnlyList<ProviderDescriptor>> ListProvidersAsync(CancellationToken cancellationToken);
    Task<AgentRunHandle> StartAsync(BriefReference approvedBrief, CancellationToken cancellationToken);
    IAsyncEnumerable<AgentEvent> WatchAsync(Guid runId, CancellationToken cancellationToken);
    Task<AgentRunResult> WaitForResultAsync(Guid runId, CancellationToken cancellationToken);
    Task CancelAsync(Guid runId, CancellationToken cancellationToken);
}
