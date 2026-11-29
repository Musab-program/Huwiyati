namespace Huwiyati.Application.Common.Interfaces;

using Huwiyati.Application.Common.Models;

/// <summary>
/// Abstraction for communicating with external generative AI models for search query contextualization,
/// embedding calculation, and knowledge-grounded response generation.
/// </summary>
public interface IAiModelClient
{
    /// <summary>
    /// Rewrites a citizen follow-up message into an independent, disambiguated search query using recent conversation turns.
    /// </summary>
    Task<string> RewriteSearchQueryAsync(
        string currentMessage,
        IReadOnlyList<ChatHistoryTurnModel> recentHistory,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a conversational reply grounded in the provided civil registry knowledge base chunks.
    /// </summary>
    Task<string> GenerateReplyAsync(
        string userMessage,
        IReadOnlyList<ChatHistoryTurnModel> recentHistory,
        IReadOnlyList<KnowledgeChunkModel> retrievedChunks,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Computes numerical semantic vector embeddings for a given input text.
    /// </summary>
    Task<float[]> CreateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Computes numerical semantic vector embeddings for a batch of texts in a single API call.
    /// </summary>
    Task<IReadOnlyList<float[]>> CreateEmbeddingsBatchAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default);
}
