using Domain.Entities;
using Web.Request;
using Web.Response;

namespace Web.Extensions;

public static class PaymentExtensions
{
    public static PaymentResponse ToResponse(this Payment p) =>
        new(p.Id, p.UserId, p.ReceiverId, p.ListingId, p.Amount, p.Currency, p.Type.ToString(),
            p.Status.ToString(), p.ProviderTransactionId, p.FailureReason, p.CreatedAt, p.CompletedAt);

    public static PaymentStatusResponse ToStatusResponse(this Payment p) =>
        new(p.Id, p.Status.ToString(), p.FailureReason);
}