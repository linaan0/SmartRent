namespace Domain.Dto;

public record PaymentGatewayRequest(
    Guid PaymentId,
    decimal Amount,
    string Currency,
    string? CardNumber
    );