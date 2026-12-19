namespace Domain.Dto;

public record PaymentGatewayResult(
    bool Success,
    string TransactionId,
    string? FailureReason
    );