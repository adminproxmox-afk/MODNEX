namespace Modnex.Launcher.Core.Contracts;

public enum ProviderAvailability { Unknown, Available, Unavailable, Misconfigured }
public enum AgentRunState { Queued, AwaitingApproval, Running, Succeeded, Failed, Cancelled }
public sealed record ProviderDescriptor(string Key, string DisplayName, ProviderAvailability Availability, IReadOnlyList<string> Capabilities);
public sealed record AgentRunRequest(Guid ProjectId, string Brief, WorkspaceContext Workspace, IReadOnlyList<string> SkillIds);
public sealed record AgentRunHandle(Guid RunId, string ProviderKey, AgentRunState State);
public sealed record AgentEvent(Guid RunId, DateTimeOffset At, string Kind, string Message);

public interface IAgentProvider
{
    string Key { get; }
    Task<ProviderDescriptor> GetStatusAsync(CancellationToken cancellationToken);
    IAsyncEnumerable<AgentEvent> RunAsync(AgentRunRequest request, CancellationToken cancellationToken);
}

public interface IAgentManager
{
    Task<IReadOnlyList<ProviderDescriptor>> ListProvidersAsync(CancellationToken cancellationToken);
    IAsyncEnumerable<AgentEvent> RunAsync(string providerKey, AgentRunRequest request, CancellationToken cancellationToken);
}
