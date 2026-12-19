using Domain.Enums;

namespace Domain.Dto;

public record CreatePaymentDto(
    Guid ReceiverId,
    Guid? ListingId,
    decimal Amount,
    string Currency,
    PaymentType Type,
    string? CardNumber   // za lazen provider, sekogash pagja
);