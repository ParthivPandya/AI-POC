using Microsoft.AspNetCore.Mvc;
using AI.POC.RAG;
using System.Threading.Tasks;

namespace AI.POC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RAGController : ControllerBase
{
    private readonly IRAGPipeline _ragPipeline;
    private readonly ILogger<RAGController> _logger;

    public RAGController(
        IRAGPipeline ragPipeline,
        ILogger<RAGController> logger)
    {
        _ragPipeline = ragPipeline;
        _logger = logger;
    }

    [HttpPost("query")]
    public async Task<ActionResult<RAGQueryResponse>> Query([FromBody] RAGQueryRequest request)
    {
        try
        {
            var result = await _ragPipeline.QueryAsync(request.Question, request.MaxResults ?? 5);
            return Ok(new RAGQueryResponse(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing RAG query");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("index")]
    public async Task<ActionResult> Index([FromBody] RAGIndexRequest request)
    {
        try
        {
            await _ragPipeline.IndexContentAsync(request.Content, request.Metadata);
            return Ok(new { message = "Content indexed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing content");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("index-batch")]
    public async Task<ActionResult> IndexBatch([FromBody] RAGIndexBatchRequest request)
    {
        try
        {
            await _ragPipeline.IndexContentBatchAsync(request.Contents, request.Metadata);
            return Ok(new { message = "Batch content indexed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing batch content");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

public record RAGQueryRequest(string Question, int? MaxResults = null);
public record RAGQueryResponse(string Answer);
public record RAGIndexRequest(string Content, string? Metadata = null);
public record RAGIndexBatchRequest(string[] Contents, string[]? Metadata = null);
