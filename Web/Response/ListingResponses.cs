using Domain.Dto;
using Domain.Entities;
using Domain.Enums;

namespace Web.Response;

// Ne vrakjame entiteti direktno: Listing.Owner go sodrzi i PasswordHash
public record ListingImageResponse(Guid Id, string ImageUrl, bool IsPrimary, int DisplayOrder);

public record ListingResponse(
    Guid Id, Guid OwnerId, string Title, string Description, decimal Price,
    string Address, string City, double Latitude, double Longitude, double Area,
    int NumberOfRooms, int NumberOfBathrooms, PropertyType PropertyType,
    bool IsFurnished, bool AllowsPets, bool AllowsSmoking, ListingStatus Status,
    DateTime CreatedAt, DateTime? UpdatedAt, List<ListingImageResponse> Images)
{
    public static ListingResponse From(Listing l) => new(
        l.Id, l.OwnerId, l.Title, l.Description, l.Price,
        l.Address, l.City, l.Latitude, l.Longitude, l.Area,
        l.NumberOfRooms, l.NumberOfBathrooms, l.PropertyType,
        l.IsFurnished, l.AllowsPets, l.AllowsSmoking, l.Status,
        l.CreatedAt, l.UpdatedAt,
        l.Images.OrderBy(i => i.DisplayOrder)
            .Select(i => new ListingImageResponse(i.Id, i.ImageUrl, i.IsPrimary, i.DisplayOrder))
            .ToList());
}

public record ListingSearchResponse(
    List<ListingResponse> Listings, int TotalCount, int Page, int PageSize, int TotalPages)
{
    public static ListingSearchResponse From(ListingSearchResultDto r) => new(
        r.Listings.Select(ListingResponse.From).ToList(), r.TotalCount, r.Page, r.PageSize, r.TotalPages);
}

public record ListingInterestResponse(
    Guid Id, Guid UserId, string FirstName, string LastName,
    string? Message, InterestStatus Status, DateTime CreatedAt)
{
    public static ListingInterestResponse From(ListingInterest i) => new(
        i.Id, i.UserId, i.User.FirstName, i.User.LastName, i.Message, i.Status, i.CreatedAt);
}

public record SavedSearchResponse(
    Guid Id, string Name, decimal? MinimumPrice, decimal? MaximumPrice, string? Location,
    int? MinimumRooms, int? MaximumRooms, double? MinimumArea, double? MaximumArea,
    bool? IsFurnished, bool? AllowsPets, bool? AllowsSmoking, DateTime CreatedAt)
{
    public static SavedSearchResponse From(SavedSearch s) => new(
        s.Id, s.Name, s.MinimumPrice, s.MaximumPrice, s.Location,
        s.MinimumRooms, s.MaximumRooms, s.MinimumArea, s.MaximumArea,
        s.IsFurnished, s.AllowsPets, s.AllowsSmoking, s.CreatedAt);
}