using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.Core.Services;

public interface IOpenAIService
{
    Task<string> GenerateCompletionAsync(string prompt, IEnumerable<Message>? conversationHistory = null);
    Task<string> GenerateCompletionWithContextAsync(string prompt, string context, IEnumerable<Message>? conversationHistory = null);
    Task<StreamingResponse> GenerateCompletionStreamAsync(string prompt, IEnumerable<Message>? conversationHistory = null);
}

public record Message(string Role, string Content);
public record StreamingResponse(IAsyncEnumerable<string> Chunks);
