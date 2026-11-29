namespace Huwiyati.Domain.Entities.Chatbot;

using Huwiyati.Domain.Common;

/// <summary>
/// Represents the single continuous chatbot conversation thread associated with a citizen user.
/// </summary>
public class ChatConversation : AuditableEntity
{
    /// <summary>
    /// Gets or sets the unique identifier of the citizen user who owns this continuous conversation.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the latest message exchanged in this conversation.
    /// </summary>
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the chronological collection of messages belonging to this conversation.
    /// </summary>
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
