using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.Core.Services;

public interface IAISearchService
{
    Task<IEnumerable<SearchResult>> SearchAsync(string query, int topResults = 5);
    Task IndexDocumentAsync(string id, string content, string? metadata = null);
    Task IndexDocumentsAsync(IEnumerable<Document> documents);
}

public record SearchResult(string Id, string Content, float Score, string? Metadata = null);
public record Document(string Id, string Content, string? Metadata = null);
