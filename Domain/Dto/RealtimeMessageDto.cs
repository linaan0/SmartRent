namespace Domain.Dto;

public record RealtimeMessageDto(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string Content,
    DateTime SentAt
    );