namespace Web;

public record MessageResponse(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Content,
    DateTime SentAt,
    string Status
    );