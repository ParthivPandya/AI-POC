using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AI.POC.Agents.Agents;
using AI.POC.RAG;
using Microsoft.Extensions.Logging;

namespace AI.POC.Agents;

public class AgentOrchestrator : IAgentOrchestrator
{
    private readonly IEnumerable<IAgent> _agents;
    private readonly IRAGPipeline _ragPipeline;
    private readonly ILogger<AgentOrchestrator> _logger;

    public AgentOrchestrator(
        IEnumerable<IAgent> agents,
        IRAGPipeline ragPipeline,
        ILogger<AgentOrchestrator> logger)
    {
        _agents = agents;
        _ragPipeline = ragPipeline;
        _logger = logger;
    }

    public async Task<AgentResponse> ExecuteAsync(string userQuery, Dictionary<string, object>? context = null)
    {
        try
        {
            _logger.LogInformation("AgentOrchestrator processing query: {Query}", userQuery);

            var steps = new List<AgentStep>();
            var selectedAgent = SelectAgent(userQuery);

            if (selectedAgent == null)
            {
                _logger.LogWarning("No suitable agent found for query: {Query}", userQuery);
                return new AgentResponse(
                    Result: "I couldn't determine the best way to handle your query. Please try rephrasing.",
                    Steps: steps,
                    Success: false,
                    Error: "No suitable agent found"
                );
            }

            _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);
            
            var agentResult = await selectedAgent.ExecuteAsync(userQuery, context);
            
            steps.Add(new AgentStep(
                AgentName: selectedAgent.Name,
                Action: $"Processed query: {userQuery}",
                Result: agentResult.Output,
                Confidence: agentResult.Confidence
            ));

            return new AgentResponse(
                Result: agentResult.Output,
                Steps: steps,
                Success: agentResult.Success,
                Error: agentResult.Error
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in AgentOrchestrator: {Error}", ex.Message);
            return new AgentResponse(
                Result: string.Empty,
                Steps: new List<AgentStep>(),
                Success: false,
                Error: ex.Message
            );
        }
    }

    public async Task<AgentResponse> ExecuteWithRAGAsync(string userQuery, Dictionary<string, object>? context = null)
    {
        try
        {
            _logger.LogInformation("AgentOrchestrator processing RAG query: {Query}", userQuery);

            var steps = new List<AgentStep>();

            // Step 1: Use RAG to get context
            var ragResult = await _ragPipeline.QueryAsync(userQuery, maxResults: 5);
            
            steps.Add(new AgentStep(
                AgentName: "RAGPipeline",
                Action: "Retrieved relevant context",
                Result: $"Found relevant information",
                Confidence: 0.9
            ));

            // Step 2: Select and execute agent with RAG context
            var selectedAgent = SelectAgent(userQuery);
            
            if (selectedAgent == null)
            {
                // If no specific agent, return RAG result directly
                return new AgentResponse(
                    Result: ragResult,
                    Steps: steps,
                    Success: true
                );
            }

            var enhancedContext = context ?? new Dictionary<string, object>();
            enhancedContext["rag_context"] = ragResult;

            var agentResult = await selectedAgent.ExecuteAsync(userQuery, enhancedContext);
            
            steps.Add(new AgentStep(
                AgentName: selectedAgent.Name,
                Action: $"Processed query with RAG context",
                Result: agentResult.Output,
                Confidence: agentResult.Confidence
            ));

            return new AgentResponse(
                Result: agentResult.Output,
                Steps: steps,
                Success: agentResult.Success,
                Error: agentResult.Error
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in AgentOrchestrator RAG execution: {Error}", ex.Message);
            return new AgentResponse(
                Result: string.Empty,
                Steps: new List<AgentStep>(),
                Success: false,
                Error: ex.Message
            );
        }
    }

    private IAgent? SelectAgent(string query)
    {
        var queryLower = query.ToLower();
        
        // Score agents based on their ability to handle the query
        var agentScores = _agents.Select(agent => new
        {
            Agent = agent,
            Score = agent.CanHandle(query) ? 1.0 : 0.0
        }).Where(x => x.Score > 0).OrderByDescending(x => x.Score).ToList();

        return agentScores.FirstOrDefault()?.Agent;
    }
}
