namespace Huwiyati.Application.Chatbot.DTOs
{
    public class ChatConversationSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime LastMessageAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
