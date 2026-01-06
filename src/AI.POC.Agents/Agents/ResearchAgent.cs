using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AI.POC.RAG;
using Microsoft.Extensions.Logging;

namespace AI.POC.Agents.Agents;

public class ResearchAgent : IAgent
{
    private readonly IRAGPipeline _ragPipeline;
    private readonly ILogger<ResearchAgent> _logger;

    public string Name => "ResearchAgent";
    public string Description => "Performs research using RAG pipeline to find and synthesize information";

    public ResearchAgent(
        IRAGPipeline ragPipeline,
        ILogger<ResearchAgent> logger)
    {
        _ragPipeline = ragPipeline;
        _logger = logger;
    }

    public bool CanHandle(string input)
    {
        var keywords = new[] { "research", "find", "search", "information", "what is", "tell me about", "explain" };
        return keywords.Any(keyword => input.ToLower().Contains(keyword));
    }

    public async Task<AgentResult> ExecuteAsync(string input, Dictionary<string, object>? context = null)
    {
        try
        {
            _logger.LogInformation("ResearchAgent executing query: {Input}", input);
            
            var result = await _ragPipeline.QueryAsync(input, maxResults: 5);
            
            return new AgentResult(
                Output: result,
                Success: true,
                Confidence: 0.85
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ResearchAgent error: {Error}", ex.Message);
            return new AgentResult(
                Output: string.Empty,
                Success: false,
                Confidence: 0.0,
                Error: ex.Message
            );
        }
    }
}
