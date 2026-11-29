using Huwiyati.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Huwiyati.Application.Chatbot.DTOs
{
    public class ChatMessageDto
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public ChatSenderRole SenderRole { get; set; }
        public string Content { get; set; } = string.Empty;
        public List<string> Sources { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
