using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.Agents;

public interface IAgentOrchestrator
{
    Task<AgentResponse> ExecuteAsync(string userQuery, Dictionary<string, object>? context = null);
    Task<AgentResponse> ExecuteWithRAGAsync(string userQuery, Dictionary<string, object>? context = null);
}

public record AgentResponse(string Result, IEnumerable<AgentStep> Steps, bool Success, string? Error = null);
public record AgentStep(string AgentName, string Action, string Result, double? Confidence = null);
