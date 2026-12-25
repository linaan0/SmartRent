using Domain.Dto;
using Domain.Entities;

namespace Service.Interface;

public interface IListingInterestService
{
    Task<bool> SendInterest(Guid listingId, Guid userId, CreateListingInterestDto dto);

    // null ako oglasot ne postoi ili ne e tvoj
    Task<List<ListingInterest>?> GetInterests(Guid listingId, Guid ownerId);
}