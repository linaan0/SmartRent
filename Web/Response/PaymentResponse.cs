namespace Web.Request;

public record PaymentResponse(
    Guid Id,
    Guid UserId,
    Guid ReceiverId,
    Guid? ListingId,
    decimal Amount,
    string Currency,
    string Type,
    string Status,
    string? ProviderTransactionId,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt
    );