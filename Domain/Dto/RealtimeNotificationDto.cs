using Domain.Enums;

namespace Domain.Dto;

public record RealtimeNotificationDto(
    Guid Id,
    NotificationType Type,
    string Title,
    string Content,
    Guid? RelatedEntityId,
    string? RelatedEntityType,
    DateTime CreatedAt
    );