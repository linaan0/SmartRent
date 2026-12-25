namespace Web.Response;

public record PaymentStatusResponse(Guid Id, string Status, string? FailureReason);