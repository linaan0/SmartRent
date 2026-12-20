namespace Web;

public record NotificationResponse(
    Guid Id,
    string Type,
    string Title,
    string Content,
    bool IsRead,
    DateTime CreatedAt,
    DateTime? ReadAt,
    Guid? RelatedEntityId,
    string? RelatedEntityType
);