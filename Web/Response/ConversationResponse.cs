namespace Web;

public record ConversationResponse(
    Guid Id,
    Guid? ListingId,
    DateTime CreatedAt,
    DateTime? LastMessageAt,
    List<Guid> ParticipantIds
    );