using Domain.Dto;
using Domain.Entities;

namespace Service.Interface;

public interface IListingService
{
    Task<Listing> CreateListing(CreateListingDto dto, Guid ownerId);

    Task<bool> UpdateListing(Guid id, UpdateListingDto dto, Guid ownerId);

    Task<bool> DeleteListing(Guid id, Guid ownerId);

    Task<Listing?> GetListingById(Guid id);

    Task<bool> SetStatus(Guid id, Domain.Enums.ListingStatus status, Guid ownerId);
}
