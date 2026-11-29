using Huwiyati.Application.Common.Models;

namespace Huwiyati.Application.Common.Interfaces
{
    public interface IKnowledgeRetriever
    {
        Task<IReadOnlyList<KnowledgeChunkModel>> RetrieveRelevantChunksAsync(
            string searchQuery,
            int topK = 4,
            CancellationToken cancellationToken = default);
    }
}



