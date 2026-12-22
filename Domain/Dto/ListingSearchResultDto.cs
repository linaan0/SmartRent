using Domain.Entities;

namespace Domain.Dto;

public class ListingSearchResultDto
{
    public List<Listing> Listings { get; set; } = new List<Listing>();

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }
}