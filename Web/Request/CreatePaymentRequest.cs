using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Request;

public record CreatePaymentRequest(
    [Required] Guid ReceiverId,
    Guid? ListingId,
    [Range(0.01, 1000000)] decimal Amount,
    [Required, StringLength(3, MinimumLength = 3)] string Currency,
    [Required] PaymentType? Type,
    string? CardNumber
);