using Domain.Entities;
using Domain.Enums;

namespace Service.Interface;

public interface INotificationService
{
    Task<Notification> CreateAsync(
        Guid userId,
        NotificationType type,
        string title,
        string content,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null);

    Task<PaginatedResult<Notification>> GetPagedAsync(Guid userId, int pageNumber, int pageSize);
    Task<List<Notification>> GetUnreadAsync(Guid userId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<Notification> MarkAsReadAsync(Guid userId, Guid notificationId);
    Task MarkAllAsReadAsync(Guid userId);
}