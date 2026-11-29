namespace Huwiyati.Application.Chatbot.Commands;

using System.Text.Encodings.Web;
using System.Text.Json;
using Huwiyati.Application.Chatbot.DTOs;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Entities.Chatbot;
using Huwiyati.Domain.Enums;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles citizen chat interactions, orchestrating RAG lookup and AI answer generation.
/// </summary>
public class SendChatMessageHandler
{
    private const int HistoryWindowSize = 6;
    private const int TopChunksCount = 4;
    private const int MaxContentLength = 3950;
    private const int MaxSourcesJsonLength = 1900;

    private static readonly JsonSerializerOptions ArabicJsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly IApplicationDbContext _context;
    private readonly IKnowledgeRetriever _knowledgeRetriever;
    private readonly IAiModelClient _aiModelClient;

    public SendChatMessageHandler(
        IApplicationDbContext context,
        IKnowledgeRetriever knowledgeRetriever,
        IAiModelClient aiModelClient)
    {
        _context = context;
        _knowledgeRetriever = knowledgeRetriever;
        _aiModelClient = aiModelClient;
    }

    /// <summary>
    /// Processes incoming citizen message, retrieves knowledge base context, generates response, and saves both turns.
    /// </summary>
    public async Task<ApiResponse<SendChatMessageResponseDto>> SendAsync(
        SendChatMessageCommand command,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (currentUserId == Guid.Empty)
        {
            return ApiResponse<SendChatMessageResponseDto>.Failure("Invalid citizen user identifier.", statusCode: 401);
        }

        var trimmedMessage = command.Message.Trim();
        var requestReceivedAt = DateTime.UtcNow;

        // 1. Resolve or create the single continuous conversation for this citizen
        var conversation = await _context.ChatConversations
            .FirstOrDefaultAsync(c => c.UserId == currentUserId, cancellationToken);

        var isNewConversation = conversation == null;
        if (isNewConversation)
        {
            conversation = new ChatConversation
            {
                UserId = currentUserId,
                LastMessageAt = requestReceivedAt
            };
            await _context.ChatConversations.AddAsync(conversation, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // 2. Fetch recent conversation turns as context window
        var recentHistory = new List<ChatHistoryTurnModel>();
        if (!isNewConversation)
        {
            var rawHistory = await _context.ChatMessages
                .AsNoTracking()
                .Where(m => m.ConversationId == conversation!.Id)
                .OrderByDescending(m => m.CreatedAt)
                .ThenByDescending(m => m.Id)
                .Take(HistoryWindowSize)
                .Select(m => new ChatHistoryTurnModel(m.SenderRole, m.Content))
                .ToListAsync(cancellationToken);

            rawHistory.Reverse();
            recentHistory = rawHistory;
        }

        // 3. Build contextualized search query locally in 0ms using recent user turns (avoids an extra LLM network round-trip)
        var priorUserTurns = recentHistory
            .Where(h => h.Role == ChatSenderRole.User)
            .TakeLast(2)
            .Select(h => h.Content);
        var searchQuery = recentHistory.Count > 0
            ? string.Join(" ", priorUserTurns.Append(trimmedMessage))
            : trimmedMessage;

        // 4. Retrieve matching knowledge base chunks
        var chunks = await _knowledgeRetriever.RetrieveRelevantChunksAsync(
            searchQuery,
            TopChunksCount,
            cancellationToken);

        // 5. Generate AI assistant reply grounded in retrieved knowledge
        var replyContent = await _aiModelClient.GenerateReplyAsync(
            trimmedMessage,
            recentHistory,
            chunks,
            cancellationToken);

        var replyTimestamp = DateTime.UtcNow;
        if (replyTimestamp <= requestReceivedAt)
        {
            replyTimestamp = requestReceivedAt.AddMilliseconds(1);
        }

        var distinctSources = chunks.Select(c => c.SourceTitle).Distinct().ToList();
        var serializedSources = distinctSources.Count > 0
            ? JsonSerializer.Serialize(distinctSources, ArabicJsonOptions)
            : null;

        if (serializedSources is { Length: > MaxSourcesJsonLength })
        {
            serializedSources = JsonSerializer.Serialize(distinctSources.Take(2).ToList(), ArabicJsonOptions);
            if (serializedSources.Length > MaxSourcesJsonLength)
            {
                serializedSources = null;
            }
        }

        if (replyContent.Length > MaxContentLength)
        {
            replyContent = string.Concat(replyContent.AsSpan(0, MaxContentLength - 3), "...");
        }

        // 6. Persist citizen message and assistant response atomically
        var userMessage = new ChatMessage
        {
            ConversationId = conversation!.Id,
            SenderRole = ChatSenderRole.User,
            Content = trimmedMessage,
            CreatedAt = requestReceivedAt
        };

        var assistantMessage = new ChatMessage
        {
            ConversationId = conversation.Id,
            SenderRole = ChatSenderRole.Assistant,
            Content = replyContent,
            SourcesJson = serializedSources,
            CreatedAt = replyTimestamp
        };

        conversation.LastMessageAt = replyTimestamp;

        await _context.ChatMessages.AddRangeAsync(new[] { userMessage, assistantMessage }, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 7. Map and return response envelope
        var responseDto = new SendChatMessageResponseDto
        {
            ConversationId = conversation.Id,
            UserMessage = new ChatMessageDto
            {
                Id = userMessage.Id,
                ConversationId = conversation.Id,
                SenderRole = userMessage.SenderRole,
                Content = userMessage.Content,
                CreatedAt = userMessage.CreatedAt
            },
            AssistantMessage = new ChatMessageDto
            {
                Id = assistantMessage.Id,
                ConversationId = conversation.Id,
                SenderRole = assistantMessage.SenderRole,
                Content = assistantMessage.Content,
                Sources = distinctSources,
                CreatedAt = assistantMessage.CreatedAt
            }
        };

        return ApiResponse<SendChatMessageResponseDto>.Success(
            responseDto,
            message: "Chat reply generated successfully.",
            statusCode: 200);
    }
}
