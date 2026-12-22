using Domain.Dto;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Interface;

namespace Service.Implementation;

public class SavedSearchService : ISavedSearchService
{
    private readonly ApplicationDbContext _context;

    public SavedSearchService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SavedSearch> CreateSavedSearch(
        CreateSavedSearchDto dto, Guid userId)
    {
        var savedSearch = new SavedSearch
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = dto.Name,
            MinimumPrice = dto.MinimumPrice,
            MaximumPrice = dto.MaximumPrice,
            Location = dto.Location,
            MinimumRooms = dto.MinimumRooms,
            MaximumRooms = dto.MaximumRooms,
            MinimumArea = dto.MinimumArea,
            MaximumArea = dto.MaximumArea,
            IsFurnished = dto.IsFurnished,
            AllowsPets = dto.AllowsPets,
            AllowsSmoking = dto.AllowsSmoking,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.SavedSearches.Add(savedSearch);
        await _context.SaveChangesAsync();

        return savedSearch;
    }

    public async Task<List<SavedSearch>> GetSavedSearches(Guid userId)
    {
        return await _context.SavedSearches
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> DeleteSavedSearch(Guid id, Guid userId)
    {
        var savedSearch = await _context.SavedSearches
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (savedSearch == null)
            return false;

        _context.SavedSearches.Remove(savedSearch);
        await _context.SaveChangesAsync();

        return true;
    }
}