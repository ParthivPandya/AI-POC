using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AI.POC.Core.Configuration;

namespace AI.POC.Core.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly OpenAIClient _client;
    private readonly AzureAIConfiguration _config;
    private readonly ILogger<EmbeddingService> _logger;
    private const int DefaultEmbeddingDimensions = 1536;

    public int EmbeddingDimensions => DefaultEmbeddingDimensions;

    public EmbeddingService(
        OpenAIClient client,
        IOptions<AzureAIConfiguration> config,
        ILogger<EmbeddingService> logger)
    {
        _client = client;
        _config = config.Value;
        _logger = logger;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            var response = await _client.GetEmbeddingsAsync(
                new EmbeddingsOptions(_config.EmbeddingDeploymentName, new[] { text }));

            return response.Value.Data[0].Embedding.ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embedding for text: {Text}", text);
            throw;
        }
    }

    public async Task<IEnumerable<float[]>> GenerateEmbeddingsAsync(IEnumerable<string> texts)
    {
        var textList = texts.ToList();
        try
        {
            var response = await _client.GetEmbeddingsAsync(
                new EmbeddingsOptions(_config.EmbeddingDeploymentName, textList));

            return response.Value.Data.Select(d => d.Embedding.ToArray());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embeddings for {Count} texts", textList.Count);
            throw;
        }
    }
}
