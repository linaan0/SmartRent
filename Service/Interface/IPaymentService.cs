using Domain.Dto;
using Domain.Entities;

namespace Service.Interface;

public interface IPaymentService
{
    Task<Payment> CreateAsync(Guid userId, CreatePaymentDto dto);

    // Samo platec ili primac moze da go vidi
    Task<Payment> GetByIdNotNullAsync(Guid paymentId, Guid userId);

    Task<PaginatedResult<Payment>> GetPagedForUserAsync(Guid userId, int pageNumber, int pageSize);

    // Vika background service: gi obrabotuva Pending plakjanjata preku IPaymentGateway
    Task ProcessPendingAsync();
}