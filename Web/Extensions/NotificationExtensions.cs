using Domain.Entities;

namespace Web.Extensions;

public static class NotificationExtensions
{
    public static NotificationResponse ToResponse(this Notification notification)
    {
        return new NotificationResponse(
            notification.Id,
            notification.Type.ToString(),
            notification.Title,
            notification.Content,
            notification.IsRead,
            notification.CreatedAt,
            notification.ReadAt,
            notification.RelatedEntityId,
            notification.RelatedEntityType);
    }
}