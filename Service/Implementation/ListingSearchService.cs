
using Domain.Dto;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Interface;

namespace Service.Implementation;

public class ListingSearchService : IListingSearchService
{
    private readonly ApplicationDbContext _context;

    public ListingSearchService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ListingSearchResultDto> SearchListings(ListingSearchDto searchDto)
    {
        var query = _context.Listings
            .AsNoTracking()
            .Include(l => l.Images)
            .Where(l => l.Status == ListingStatus.Active)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchDto.Location))
        {
            // SQLite pretvora mali/golemi samo za latinica, pa za kirilica probuvame povekje oblici
            var raw = searchDto.Location.Trim();
            var lower = raw.ToLower();
            var upper = raw.ToUpper();
            var title = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(lower);
            var first = char.ToUpper(lower[0]) + lower[1..];

            query = query.Where(l =>
                l.City.ToLower().Contains(lower) || l.City.Contains(raw) || l.City.Contains(upper) ||
                l.City.Contains(title) || l.City.Contains(first) ||
                l.Address.ToLower().Contains(lower) || l.Address.Contains(raw) || l.Address.Contains(upper) ||
                l.Address.Contains(title) || l.Address.Contains(first));
        }

        if (searchDto.MinimumPrice.HasValue)
            query = query.Where(l => l.Price >= searchDto.MinimumPrice.Value);

        if (searchDto.MaximumPrice.HasValue)
            query = query.Where(l => l.Price <= searchDto.MaximumPrice.Value);

        if (searchDto.MinimumRooms.HasValue)
            query = query.Where(l => l.NumberOfRooms >= searchDto.MinimumRooms.Value);

        if (searchDto.MaximumRooms.HasValue)
            query = query.Where(l => l.NumberOfRooms <= searchDto.MaximumRooms.Value);

        if (searchDto.MinimumArea.HasValue)
            query = query.Where(l => l.Area >= searchDto.MinimumArea.Value);

        if (searchDto.MaximumArea.HasValue)
            query = query.Where(l => l.Area <= searchDto.MaximumArea.Value);

        if (searchDto.PropertyType.HasValue)
            query = query.Where(l => l.PropertyType == searchDto.PropertyType.Value);

        if (searchDto.IsFurnished.HasValue)
            query = query.Where(l => l.IsFurnished == searchDto.IsFurnished.Value);

        if (searchDto.AllowsPets.HasValue)
            query = query.Where(l => l.AllowsPets == searchDto.AllowsPets.Value);

        if (searchDto.AllowsSmoking.HasValue)
            query = query.Where(l => l.AllowsSmoking == searchDto.AllowsSmoking.Value);

        query = searchDto.SortBy?.ToLower() switch
        {
            "price" when searchDto.SortDescending =>
                query.OrderByDescending(l => l.Price),

            "price" =>
                query.OrderBy(l => l.Price),

            "date" when searchDto.SortDescending =>
                query.OrderByDescending(l => l.CreatedAt),

            "date" =>
                query.OrderBy(l => l.CreatedAt),

            _ => query.OrderByDescending(l => l.CreatedAt)
        };

        var totalCount = await query.CountAsync();

        var page = Math.Max(1, searchDto.Page);
        var pageSize = Math.Clamp(searchDto.PageSize, 1, 50);

        var listings = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new ListingSearchResultDto
        {
            Listings = listings,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}


