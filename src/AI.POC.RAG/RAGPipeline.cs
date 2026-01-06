using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AI.POC.Core.Services;
using Microsoft.Extensions.Logging;

namespace AI.POC.RAG;

public class RAGPipeline : IRAGPipeline
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IAISearchService _searchService;
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<RAGPipeline> _logger;

    public RAGPipeline(
        IEmbeddingService embeddingService,
        IAISearchService searchService,
        IOpenAIService openAIService,
        ILogger<RAGPipeline> logger)
    {
        _embeddingService = embeddingService;
        _searchService = searchService;
        _openAIService = openAIService;
        _logger = logger;
    }

    public async Task<string> QueryAsync(string question, int maxResults = 5)
    {
        try
        {
            _logger.LogInformation("Processing RAG query: {Question}", question);

            // Step 1: Generate embedding for the query
            var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);
            
            // Step 2: Search for relevant documents using semantic search
            // Note: Azure AI Search handles vector search internally when configured
            var searchResults = await _searchService.SearchAsync(question, maxResults);

            if (!searchResults.Any())
            {
                _logger.LogWarning("No relevant documents found for query: {Question}", question);
                return await _openAIService.GenerateCompletionAsync(
                    $"I don't have specific information about: {question}. Can you provide more context or rephrase your question?");
            }

            // Step 3: Build context from search results
            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("Relevant context:");
            foreach (var result in searchResults)
            {
                contextBuilder.AppendLine($"- {result.Content}");
                if (!string.IsNullOrEmpty(result.Metadata))
                {
                    contextBuilder.AppendLine($"  Metadata: {result.Metadata}");
                }
            }

            var context = contextBuilder.ToString();

            // Step 4: Generate answer using OpenAI with context
            var answer = await _openAIService.GenerateCompletionWithContextAsync(
                question,
                context);

            _logger.LogInformation("RAG query completed successfully");
            return answer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing RAG query: {Question}", question);
            throw;
        }
    }

    public async Task IndexContentAsync(string content, string? metadata = null)
    {
        try
        {
            var id = Guid.NewGuid().ToString();
            await _searchService.IndexDocumentAsync(id, content, metadata);
            _logger.LogInformation("Indexed content with id: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing content");
            throw;
        }
    }

    public async Task IndexContentBatchAsync(string[] contents, string[]? metadata = null)
    {
        try
        {
            var documents = contents.Select((content, index) => 
                new Core.Services.Document(
                    Guid.NewGuid().ToString(),
                    content,
                    metadata != null && index < metadata.Length ? metadata[index] : null
                )).ToList();

            await _searchService.IndexDocumentsAsync(documents);
            _logger.LogInformation("Indexed {Count} documents in batch", documents.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing content batch");
            throw;
        }
    }
}
