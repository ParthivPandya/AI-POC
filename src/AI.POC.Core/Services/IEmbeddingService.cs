using System.Collections.Generic;
using System.Threading.Tasks;

namespace AI.POC.Core.Services;

public interface IEmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string text);
    Task<IEnumerable<float[]>> GenerateEmbeddingsAsync(IEnumerable<string> texts);
    int EmbeddingDimensions { get; }
}
