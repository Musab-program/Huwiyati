namespace Huwiyati.Application.Chatbot.Queries;

using System.Text.Json;
using Huwiyati.Application.Chatbot.DTOs;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Retrieves paginated messages for the authenticated citizen's continuous conversation.
/// </summary>
public class GetConversationMessagesHandler
{
    private readonly IApplicationDbContext _context;

    public GetConversationMessagesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Fetches message history with newest-first ordering for smooth chat scrolling.
    /// </summary>
    public async Task<ApiResponse<PaginatedList<ChatMessageDto>>> GetAsync(
        Guid currentUserId,
        int pageNumber = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        if (currentUserId == Guid.Empty)
        {
            return ApiResponse<PaginatedList<ChatMessageDto>>.Failure("Invalid citizen user identifier.", statusCode: 401);
        }

        var conversation = await _context.ChatConversations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == currentUserId, cancellationToken);

        if (conversation == null)
        {
            var emptyList = new PaginatedList<ChatMessageDto>(new List<ChatMessageDto>(), 0, 1, pageSize);
            return ApiResponse<PaginatedList<ChatMessageDto>>.Success(emptyList, "No messages yet.", statusCode: 200);
        }

        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize is < 1 or > 50 ? 15 : pageSize;

        var baseQuery = _context.ChatMessages
            .AsNoTracking()
            .Where(m => m.ConversationId == conversation.Id)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id);

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var pagedItems = await baseQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new
            {
                m.Id,
                m.ConversationId,
                m.SenderRole,
                m.Content,
                m.SourcesJson,
                m.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var mappedList = pagedItems.Select(m => new ChatMessageDto
        {
            Id = m.Id,
            ConversationId = m.ConversationId,
            SenderRole = m.SenderRole,
            Content = m.Content,
            Sources = string.IsNullOrEmpty(m.SourcesJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(m.SourcesJson) ?? new List<string>(),
            CreatedAt = m.CreatedAt
        }).ToList();

        var paginatedResult = new PaginatedList<ChatMessageDto>(mappedList, totalCount, pageNumber, pageSize);

        return ApiResponse<PaginatedList<ChatMessageDto>>.Success(
            paginatedResult,
            message: "Messages retrieved successfully.",
            statusCode: 200);
    }
}
