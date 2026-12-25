
using Domain.Dto;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Interface;

namespace Service.Implementation;

public class ListingImageService : IListingImageService
{
    private readonly ApplicationDbContext _context;

    public ListingImageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AddImage(Guid listingId, CreateListingImageDto dto, Guid ownerId)
    {
        var listing = await _context.Listings
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == listingId && l.OwnerId == ownerId);

        if (listing == null)
            return false;

        if (dto.IsPrimary || !listing.Images.Any())
        {
            foreach (var image in listing.Images)
                image.IsPrimary = false;
        }

        var newImage = new ListingImage
        {
            Id = Guid.NewGuid(),
            ImageUrl = dto.ImageUrl,
            IsPrimary = dto.IsPrimary || !listing.Images.Any(),
            DisplayOrder = dto.DisplayOrder,
            ListingId = listingId
        };

        _context.ListingImages.Add(newImage);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteImage(Guid imageId, Guid ownerId)
    {
        var image = await _context.ListingImages
            .Include(i => i.Listing)
            .FirstOrDefaultAsync(i => i.Id == imageId);

        if (image == null || image.Listing.OwnerId != ownerId)
            return false;

        bool wasPrimary = image.IsPrimary;
        Guid listingId = image.ListingId;

        _context.ListingImages.Remove(image);
        await _context.SaveChangesAsync();

        if (wasPrimary)
        {
            var nextImage = await _context.ListingImages
                .Where(i => i.ListingId == listingId)
                .OrderBy(i => i.DisplayOrder)
                .FirstOrDefaultAsync();

            if (nextImage != null)
            {
                nextImage.IsPrimary = true;
                await _context.SaveChangesAsync();
            }
        }

        return true;
    }

    public async Task<bool> SetPrimaryImage(Guid imageId, Guid ownerId)
    {
        var image = await _context.ListingImages
            .Include(i => i.Listing)
            .ThenInclude(l => l.Images)
            .FirstOrDefaultAsync(i => i.Id == imageId);

        if (image == null || image.Listing.OwnerId != ownerId)
            return false;

        foreach (var listingImage in image.Listing.Images)
            listingImage.IsPrimary = listingImage.Id == imageId;

        await _context.SaveChangesAsync();

        return true;
    }
}
