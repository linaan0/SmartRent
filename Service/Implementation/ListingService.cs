
using Domain.Dto;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Interface;

namespace Service.Implementation;

public class ListingService : IListingService
{
    private readonly ApplicationDbContext _context;

    public ListingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Listing> CreateListing(CreateListingDto dto, Guid ownerId)
    {
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Address = dto.Address,
            City = dto.City,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Area = dto.Area,
            NumberOfRooms = dto.NumberOfRooms,
            NumberOfBathrooms = dto.NumberOfBathrooms,
            PropertyType = dto.PropertyType,
            IsFurnished = dto.IsFurnished,
            AllowsPets = dto.AllowsPets,
            AllowsSmoking = dto.AllowsSmoking,
            OwnerId = ownerId
        };

        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();

        return listing;
    }

    public async Task<bool> UpdateListing(Guid id, UpdateListingDto dto, Guid ownerId)
    {
        var listing = await _context.Listings.FindAsync(id);

        if (listing == null || listing.OwnerId != ownerId)
            return false;

        listing.Title = dto.Title;
        listing.Description = dto.Description;
        listing.Price = dto.Price;
        listing.Address = dto.Address;
        listing.City = dto.City;
        listing.Latitude = dto.Latitude;
        listing.Longitude = dto.Longitude;
        listing.Area = dto.Area;
        listing.NumberOfRooms = dto.NumberOfRooms;
        listing.NumberOfBathrooms = dto.NumberOfBathrooms;
        listing.PropertyType = dto.PropertyType;
        listing.IsFurnished = dto.IsFurnished;
        listing.AllowsPets = dto.AllowsPets;
        listing.AllowsSmoking = dto.AllowsSmoking;
        listing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteListing(Guid id, Guid ownerId)
    {
        var listing = await _context.Listings.FindAsync(id);

        if (listing == null || listing.OwnerId != ownerId)
            return false;

        _context.Listings.Remove(listing);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Listing?> GetListingById(Guid id)
    {
        return await _context.Listings
            .Include(l => l.Images)
            .Include(l => l.Owner)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> SetStatus(Guid id, Domain.Enums.ListingStatus status, Guid ownerId)
    {
        var listing = await _context.Listings.FindAsync(id);

        if (listing == null || listing.OwnerId != ownerId)
            return false;

        listing.Status = status;
        listing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }
}
