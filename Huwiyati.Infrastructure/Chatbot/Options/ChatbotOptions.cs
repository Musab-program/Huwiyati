namespace Huwiyati.Infrastructure.Chatbot.Options;

/// <summary>
/// Strongly-typed configuration options for the digital identity AI chatbot service.
/// Binds to the ChatbotSettings section in appsettings.json or User Secrets.
/// </summary>
public class ChatbotOptions
{
    public const string SectionName = "ChatbotSettings";

    /// <summary>
    /// Gets or sets the Google Gemini API key.
    /// In development environments, populate this via dotnet user-secrets.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the target Gemini conversational model identifier.
    /// </summary>
    public string ChatModel { get; set; } = "gemini-3.5-flash-lite";

    /// <summary>
    /// Gets or sets the target embedding model identifier.
    /// </summary>
    public string EmbeddingModel { get; set; } = "gemini-embedding-001";

    /// <summary>
    /// Gets or sets the maximum historical turns to supply as conversational context.
    /// </summary>
    public int MaxHistoryTurns { get; set; } = 6;

    /// <summary>
    /// Gets or sets the number of top-ranking knowledge chunks retrieved for RAG augmentation.
    /// </summary>
    public int TopKChunks { get; set; } = 4;

    /// <summary>
    /// Gets or sets a value indicating whether to call the remote embedding API in addition to local Arabic lexical RAG.
    /// Disabled by default to keep response latency low (single LLM round-trip per message).
    /// </summary>
    public bool UseRemoteEmbeddings { get; set; } = false;
}
