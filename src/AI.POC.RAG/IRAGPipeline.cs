using System.Threading.Tasks;

namespace AI.POC.RAG;

public interface IRAGPipeline
{
    Task<string> QueryAsync(string question, int maxResults = 5);
    Task IndexContentAsync(string content, string? metadata = null);
    Task IndexContentBatchAsync(string[] contents, string[]? metadata = null);
}
