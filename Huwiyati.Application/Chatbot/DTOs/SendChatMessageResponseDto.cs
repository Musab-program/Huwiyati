namespace Huwiyati.Application.Chatbot.DTOs
{
    public class SendChatMessageResponseDto
    {
        public Guid ConversationId { get; set; }
        public ChatMessageDto UserMessage { get; set; } = null!;
        public ChatMessageDto AssistantMessage { get; set; } = null!;
    }
}
