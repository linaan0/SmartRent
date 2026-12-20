using Service.Interface;
using Web.Extensions;
using Web.Request;

namespace Web.Mapper;

public class ConversationMapper
{
    private readonly IConversationService _conversationService;
    private readonly IMessageService _messageService;

    public ConversationMapper(IConversationService conversationService, IMessageService messageService)
    {
        _conversationService = conversationService;
        _messageService = messageService;
    }

    public async Task<ConversationResponse> GetOrCreateAsync(Guid userId, CreateConversationRequest request)
    {
        var result = await _conversationService.GetOrCreateAsync(userId, request.OtherUserId, request.ListingId);
        return result.ToResponse();
    }

    public async Task<PaginatedResponse<ConversationResponse>> GetAllPaginatedAsync(Guid userId, PaginatedRequest request)
    {
        var result = await _conversationService.GetPagedForUserAsync(userId, request.PageNumber, request.PageSize);
        return result.ToPaginatedResponse(x => x.ToResponse());
    }

    public async Task<ConversationResponse> GetByIdAsync(Guid userId, Guid conversationId)
    {
        var result = await _conversationService.GetByIdNotNullAsync(conversationId, userId);
        return result.ToResponse();
    }

    public async Task<PaginatedResponse<MessageResponse>> GetMessagesAsync(Guid userId, Guid conversationId, PaginatedRequest request)
    {
        var result = await _messageService.GetPagedByConversationAsync(conversationId, userId, request.PageNumber, request.PageSize);
        return result.ToPaginatedResponse(x => x.ToResponse());
    }

    public async Task<MessageResponse> SendMessageAsync(Guid userId, Guid conversationId, SendMessageRequest request)
    {
        var result = await _messageService.SendAsync(conversationId, userId, request.Content);
        return result.ToResponse();
    }

    public async Task MarkAsReadAsync(Guid userId, Guid conversationId)
    {
        await _conversationService.MarkAsReadAsync(conversationId, userId);
    }
}