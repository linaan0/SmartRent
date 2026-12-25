using Domain.Entities;

namespace Service.Interface;

public interface IConversationService
{
    //Vrakja postoecki razgovor megju isti dvajca ili megju istiot oglas ili pravi nov
    Task<Conversation> GetOrCreateAsync(Guid currentUserId, Guid otherUserId, Guid? listingId);

    Task<PaginatedResult<Conversation>> GetPagedForUserAsync(Guid userId, int pageNumber, int pageSize);

    // frla greska ako razgovorot ne postoi ili userId ne e ucesnik
    Task<Conversation> GetByIdNotNullAsync(Guid conversationId, Guid userId);

    Task<bool> IsParticipantAsync(Guid conversationId, Guid userId);

    Task MarkAsReadAsync(Guid conversationId, Guid userId);
    Task<int> GetUnreadCountAsync(Guid conversationId, Guid userId);
}