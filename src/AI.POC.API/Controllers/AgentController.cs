using Microsoft.AspNetCore.Mvc;
using AI.POC.Agents;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly IAgentOrchestrator _orchestrator;
    private readonly ILogger<AgentController> _logger;

    public AgentController(
        IAgentOrchestrator orchestrator,
        ILogger<AgentController> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    [HttpPost("execute")]
    public async Task<ActionResult<AgentResponse>> Execute([FromBody] AgentRequest request)
    {
        try
        {
            var response = await _orchestrator.ExecuteAsync(request.Query, request.Context);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing agent request");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("execute-with-rag")]
    public async Task<ActionResult<AgentResponse>> ExecuteWithRAG([FromBody] AgentRequest request)
    {
        try
        {
            var response = await _orchestrator.ExecuteWithRAGAsync(request.Query, request.Context);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing RAG agent request");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

public record AgentRequest(string Query, Dictionary<string, object>? Context = null);
