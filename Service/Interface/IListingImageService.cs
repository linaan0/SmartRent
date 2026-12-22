using Domain.Dto;

namespace Service.Interface;

public interface IListingImageService
{
    Task<bool> AddImage(Guid listingId, CreateListingImageDto dto, Guid ownerId);
    Task<bool> DeleteImage(Guid imageId, Guid ownerId);
    Task<bool> SetPrimaryImage(Guid imageId, Guid ownerId);
}