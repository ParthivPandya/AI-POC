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

public class OpenAIService : IOpenAIService
{
    private readonly OpenAIClient _client;
    private readonly AzureAIConfiguration _config;
    private readonly ILogger<OpenAIService> _logger;

    public OpenAIService(
        OpenAIClient client,
        IOptions<AzureAIConfiguration> config,
        ILogger<OpenAIService> logger)
    {
        _client = client;
        _config = config.Value;
        _logger = logger;
    }

    public async Task<string> GenerateCompletionAsync(string prompt, IEnumerable<Message>? conversationHistory = null)
    {
        try
        {
            var chatMessages = BuildChatMessages(prompt, conversationHistory);
            
            var options = new ChatCompletionsOptions(_config.OpenAIDeploymentName, chatMessages)
            {
                Temperature = 0.7f,
                MaxTokens = 2000
            };

            var response = await _client.GetChatCompletionsAsync(options);
            return response.Value.Choices[0].Message.Content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating completion for prompt: {Prompt}", prompt);
            throw;
        }
    }

    public async Task<string> GenerateCompletionWithContextAsync(
        string prompt, 
        string context, 
        IEnumerable<Message>? conversationHistory = null)
    {
        try
        {
            var systemMessage = $"You are a helpful assistant. Use the following context to answer questions:\n\n{context}";
            var chatMessages = BuildChatMessages(prompt, conversationHistory, systemMessage);
            
            var options = new ChatCompletionsOptions(_config.OpenAIDeploymentName, chatMessages)
            {
                Temperature = 0.7f,
                MaxTokens = 2000
            };

            var response = await _client.GetChatCompletionsAsync(options);
            return response.Value.Choices[0].Message.Content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating completion with context for prompt: {Prompt}", prompt);
            throw;
        }
    }

    public async Task<StreamingResponse> GenerateCompletionStreamAsync(
        string prompt, 
        IEnumerable<Message>? conversationHistory = null)
    {
        try
        {
            var chatMessages = BuildChatMessages(prompt, conversationHistory);
            
            var options = new ChatCompletionsOptions(_config.OpenAIDeploymentName, chatMessages)
            {
                Temperature = 0.7f,
                MaxTokens = 2000
            };

            var response = _client.GetChatCompletionsStreaming(options);
            
            async IAsyncEnumerable<string> StreamChunks()
            {
                await foreach (var update in response)
                {
                    if (update.ContentUpdate != null)
                    {
                        yield return update.ContentUpdate;
                    }
                }
            }

            return new StreamingResponse(StreamChunks());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating streaming completion for prompt: {Prompt}", prompt);
            throw;
        }
    }

    private List<ChatRequestMessage> BuildChatMessages(
        string prompt, 
        IEnumerable<Message>? conversationHistory = null,
        string? systemMessage = null)
    {
        var messages = new List<ChatRequestMessage>();

        if (!string.IsNullOrEmpty(systemMessage))
        {
            messages.Add(new ChatRequestSystemMessage(systemMessage));
        }

        if (conversationHistory != null)
        {
            foreach (var msg in conversationHistory)
            {
                messages.Add(msg.Role.ToLower() switch
                {
                    "user" => new ChatRequestUserMessage(msg.Content),
                    "assistant" => new ChatRequestAssistantMessage(msg.Content),
                    "system" => new ChatRequestSystemMessage(msg.Content),
                    _ => new ChatRequestUserMessage(msg.Content)
                });
            }
        }

        messages.Add(new ChatRequestUserMessage(prompt));
        return messages;
    }
}
