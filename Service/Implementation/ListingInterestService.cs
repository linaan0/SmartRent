using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Interface;

namespace Service.Implementation;

public class ListingInterestService : IListingInterestService
{
    private readonly ApplicationDbContext _context;

    public ListingInterestService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> SendInterest(
        Guid listingId,
        Guid userId,
        CreateListingInterestDto dto)
    {
        var listing = await _context.Listings
            .FirstOrDefaultAsync(l =>
                l.Id == listingId &&
                l.Status == ListingStatus.Active);

        if (listing == null)
            return false;

        if (listing.OwnerId == userId)
            return false;

        var alreadyInterested = await _context.ListingInterests
            .AnyAsync(i =>
                i.ListingId == listingId &&
                i.UserId == userId);

        if (alreadyInterested)
            return false;

        var interest = new ListingInterest
        {
            Id = Guid.NewGuid(),
            ListingId = listingId,
            UserId = userId,
            Message = dto.Message,
            Status = InterestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.ListingInterests.Add(interest);

        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<List<ListingInterest>?> GetInterests(Guid listingId, Guid ownerId)
    {
        var isOwner = await _context.Listings
            .AnyAsync(l => l.Id == listingId && l.OwnerId == ownerId);

        if (!isOwner)
            return null;

        return await _context.ListingInterests
            .AsNoTracking()
            .Include(i => i.User)
            .Where(i => i.ListingId == listingId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }
}