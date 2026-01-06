using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AI.POC.Core.Services;
using Microsoft.Extensions.Logging;

namespace AI.POC.Agents.Agents;

public class AnalysisAgent : IAgent
{
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<AnalysisAgent> _logger;

    public string Name => "AnalysisAgent";
    public string Description => "Performs analysis and reasoning on provided data or queries";

    public AnalysisAgent(
        IOpenAIService openAIService,
        ILogger<AnalysisAgent> logger)
    {
        _openAIService = openAIService;
        _logger = logger;
    }

    public bool CanHandle(string input)
    {
        var keywords = new[] { "analyze", "analysis", "compare", "evaluate", "assess", "review", "examine" };
        return keywords.Any(keyword => input.ToLower().Contains(keyword));
    }

    public async Task<AgentResult> ExecuteAsync(string input, Dictionary<string, object>? context = null)
    {
        try
        {
            _logger.LogInformation("AnalysisAgent executing query: {Input}", input);
            
            var prompt = $"Perform a detailed analysis of the following request: {input}\n\n";
            
            if (context != null && context.ContainsKey("data"))
            {
                prompt += $"Context data: {context["data"]}\n\n";
            }
            
            prompt += "Provide a structured analysis with key insights, findings, and recommendations.";

            var result = await _openAIService.GenerateCompletionAsync(prompt);
            
            return new AgentResult(
                Output: result,
                Success: true,
                Confidence: 0.80
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AnalysisAgent error: {Error}", ex.Message);
            return new AgentResult(
                Output: string.Empty,
                Success: false,
                Confidence: 0.0,
                Error: ex.Message
            );
        }
    }
}
