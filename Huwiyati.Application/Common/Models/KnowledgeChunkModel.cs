namespace Huwiyati.Application.Common.Models;

/// <summary>
/// Represents a discrete knowledge base chunk retrieved during RAG search.
/// </summary>
public class KnowledgeChunkModel
{
    public string SourceTitle { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public double Score { get; set; }

    public KnowledgeChunkModel() { }

    public KnowledgeChunkModel(string sourceTitle, string content, double score)
    {
        SourceTitle = sourceTitle;
        Content = content;
        Score = score;
    }
}
