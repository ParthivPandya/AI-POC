using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.Agents.Agents;

public interface IAgent
{
    string Name { get; }
    string Description { get; }
    Task<AgentResult> ExecuteAsync(string input, Dictionary<string, object>? context = null);
    bool CanHandle(string input);
}

public record AgentResult(string Output, bool Success, double Confidence, string? Error = null);
