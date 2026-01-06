using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AI.POC.Core.Configuration;

namespace AI.POC.Core.Services;

public class AISearchService : IAISearchService
{
    private readonly SearchClient _searchClient;
    private readonly ILogger<AISearchService> _logger;

    public AISearchService(
        SearchClient searchClient,
        ILogger<AISearchService> logger)
    {
        _searchClient = searchClient;
        _logger = logger;
    }

    public async Task<IEnumerable<SearchResult>> SearchAsync(string query, int topResults = 5)
    {
        try
        {
            var options = new SearchOptions
            {
                Size = topResults,
                IncludeTotalCount = true
            };

            var results = await _searchClient.SearchAsync<SearchDocument>(query, options);
            var searchResults = new List<SearchResult>();

            await foreach (var result in results.Value.GetResultsAsync())
            {
                searchResults.Add(new SearchResult(
                    result.Document.GetString("id") ?? string.Empty,
                    result.Document.GetString("content") ?? string.Empty,
                    (float)(result.Score ?? 0.0),
                    result.Document.TryGetValue("metadata", out var metadata) ? metadata?.ToString() : null
                ));
            }

            return searchResults;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for query: {Query}", query);
            throw;
        }
    }

    public async Task IndexDocumentAsync(string id, string content, string? metadata = null)
    {
        try
        {
            var document = new SearchDocument
            {
                ["id"] = id,
                ["content"] = content
            };

            if (!string.IsNullOrEmpty(metadata))
            {
                document["metadata"] = metadata;
            }

            var batch = IndexDocumentsBatch.Upload(new[] { document });
            await _searchClient.IndexDocumentsAsync(batch);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing document with id: {Id}", id);
            throw;
        }
    }

    public async Task IndexDocumentsAsync(IEnumerable<Document> documents)
    {
        try
        {
            var searchDocuments = documents.Select(doc =>
            {
                var searchDoc = new SearchDocument
                {
                    ["id"] = doc.Id,
                    ["content"] = doc.Content
                };

                if (!string.IsNullOrEmpty(doc.Metadata))
                {
                    searchDoc["metadata"] = doc.Metadata;
                }

                return searchDoc;
            }).ToList();

            var batch = IndexDocumentsBatch.Upload(searchDocuments);
            await _searchClient.IndexDocumentsAsync(batch);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing {Count} documents", documents.Count());
            throw;
        }
    }
}
