namespace Web.Request;

public record CreateConversationRequest(
    Guid OtherUserId, Guid? ListingId
    );