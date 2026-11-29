namespace Huwiyati.Application.Chatbot.Commands;

public class SendChatMessageCommand
{
    public Guid? ConversationId { get; set; }
    public string Message { get; set; } = string.Empty;
}