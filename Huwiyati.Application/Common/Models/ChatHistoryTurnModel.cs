namespace Huwiyati.Application.Common.Models;

using Huwiyati.Domain.Enums;

/// <summary>
/// Represents a single historical turn in a multi-turn conversation.
/// </summary>
public class ChatHistoryTurnModel
{
    public ChatSenderRole Role { get; set; }
    public string Content { get; set; } = string.Empty;

    public ChatHistoryTurnModel() { }

    public ChatHistoryTurnModel(ChatSenderRole role, string content)
    {
        Role = role;
        Content = content;
    }
}
