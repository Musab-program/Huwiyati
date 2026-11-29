namespace Huwiyati.API.Controllers.Chatbot;

using Huwiyati.Application.Chatbot.Commands;
using Huwiyati.Application.Chatbot.DTOs;
using Huwiyati.Application.Chatbot.Queries;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Provides citizen portal endpoints for interactive AI chatbot assistance.
/// </summary>
[ApiController]
[Route("api/v1/chatbot")]
[Authorize(Roles = AppRoles.Citizen)]
public class ChatbotController : ControllerBase
{
    private readonly SendChatMessageHandler _sendHandler;
    private readonly GetConversationMessagesHandler _getMessagesHandler;
    private readonly IIdentityService _identityService;

    public ChatbotController(
        SendChatMessageHandler sendHandler,
        GetConversationMessagesHandler getMessagesHandler,
        IIdentityService identityService)
    {
        _sendHandler = sendHandler;
        _getMessagesHandler = getMessagesHandler;
        _identityService = identityService;
    }

    /// <summary>
    /// Dispatches a citizen inquiry to the AI chatbot and returns the knowledge-grounded reply.
    /// Route: POST api/v1/chatbot/messages
    /// </summary>
    [HttpPost("messages")]
    public async Task<ActionResult<ApiResponse<SendChatMessageResponseDto>>> SendMessage(
        [FromBody] SendChatMessageCommand command,
        CancellationToken cancellationToken)
    {
        var userId = _identityService.GetUserIdFromClaims(User);
        if (userId == Guid.Empty)
        {
            return Unauthorized(ApiResponse<SendChatMessageResponseDto>.Failure("User ID claim is missing or invalid in token.", statusCode: 401));
        }

        var result = await _sendHandler.SendAsync(command, userId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Retrieves paginated message history for the citizen's single continuous conversation.
    /// Route: GET api/v1/chatbot/messages
    /// </summary>
    [HttpGet("messages")]
    public async Task<ActionResult<ApiResponse<PaginatedList<ChatMessageDto>>>> GetMessages(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var userId = _identityService.GetUserIdFromClaims(User);
        if (userId == Guid.Empty)
        {
            return Unauthorized(ApiResponse<PaginatedList<ChatMessageDto>>.Failure("User ID claim is missing or invalid in token.", statusCode: 401));
        }

        var result = await _getMessagesHandler.GetAsync(userId, pageNumber, pageSize, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
