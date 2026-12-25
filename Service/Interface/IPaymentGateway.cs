using Domain.Dto;

namespace Service.Interface;

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> ChargeAsync(PaymentGatewayRequest request);
}