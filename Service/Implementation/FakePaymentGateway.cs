using Service.Interface;

namespace Service.Implementation;

using Domain.Config;
using Domain.Dto;
using Microsoft.Extensions.Options;

// Lazen (sandbox) payment provider. Ne naplakja vistinski pari.
public class FakePaymentGateway : IPaymentGateway
{
    private readonly PaymentSettings _settings;

    public FakePaymentGateway(IOptions<PaymentSettings> settings)
    {
        _settings = settings.Value;
    }

    public Task<PaymentGatewayResult> ChargeAsync(PaymentGatewayRequest request)
    {
        var transactionId = $"fake_{Guid.NewGuid():N}";

        if (request.CardNumber == _settings.FailingTestCard)
        {
            return Task.FromResult(new PaymentGatewayResult(false, transactionId, "Card declined (test card)"));
        }

        if (Random.Shared.NextDouble() < _settings.SuccessRate)
        {
            return Task.FromResult(new PaymentGatewayResult(true, transactionId, null));
        }

        return Task.FromResult(new PaymentGatewayResult(false, transactionId, "Payment declined by provider (simulated)"));
    }
}