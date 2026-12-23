using Domain.Dto;
using Service.Interface;
using Web.Extensions;
using Web.Request;
using Web.Response;

namespace Web.Mapper;

public class PaymentMapper
{
    private readonly IPaymentService _paymentService;

    public PaymentMapper(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<PaymentResponse> CreateAsync(Guid userId, CreatePaymentRequest request)
    {
        var dto = new CreatePaymentDto(
            request.ReceiverId,
            request.ListingId,
            request.Amount,
            request.Currency,
            request.Type!.Value,
            request.CardNumber);

        var result = await _paymentService.CreateAsync(userId, dto);
        return result.ToResponse();
    }

    public async Task<PaymentResponse> GetByIdAsync(Guid userId, Guid paymentId)
    {
        var result = await _paymentService.GetByIdNotNullAsync(paymentId, userId);
        return result.ToResponse();
    }

    public async Task<PaymentStatusResponse> GetStatusAsync(Guid userId, Guid paymentId)
    {
        var result = await _paymentService.GetByIdNotNullAsync(paymentId, userId);
        return result.ToStatusResponse();
    }

    public async Task<PaginatedResponse<PaymentResponse>> GetAllPaginatedAsync(Guid userId, PaginatedRequest request)
    {
        var result = await _paymentService.GetPagedForUserAsync(userId, request.PageNumber, request.PageSize);
        return result.ToPaginatedResponse(x => x.ToResponse());
    }
}