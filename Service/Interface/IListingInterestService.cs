using Domain.Dto;

namespace Service.Interface;

public interface IListingInterestService
{
    Task<bool> SendInterest(Guid listingId, Guid userId, CreateListingInterestDto dto);
}