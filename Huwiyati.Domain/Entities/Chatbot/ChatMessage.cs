namespace Huwiyati.Domain.Entities.Chatbot;

using Huwiyati.Domain.Common;
using Huwiyati.Domain.Enums;

/// <summary>
/// Represents a single message entry within a continuous citizen chatbot conversation.
/// </summary>
public class ChatMessage : AuditableEntity
{
    /// <summary>
    /// Gets or sets the unique identifier of the parent conversation.
    /// </summary>
    public Guid ConversationId { get; set; }

    /// <summary>
    /// Gets or sets the role of the party that sent the message (User or Assistant).
    /// </summary>
    public ChatSenderRole SenderRole { get; set; }

    /// <summary>
    /// Gets or sets the text body of the chat message.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional JSON string containing the titles or references of retrieved knowledge chunks.
    /// </summary>
    public string? SourcesJson { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the parent conversation entity.
    /// </summary>
    public ChatConversation Conversation { get; set; } = null!;
}
