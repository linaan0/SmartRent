using Domain.Entities;

namespace Service.Interface;

public interface IMessageService
{
    Task<Message> SendAsync(Guid conversationId, Guid senderId, string content);

    // Najnovite prvo, samo ucesnik smee da cita
    Task<PaginatedResult<Message>> GetPagedByConversationAsync(
        Guid conversationId, Guid userId, int pageNumber, int pageSize);
}
