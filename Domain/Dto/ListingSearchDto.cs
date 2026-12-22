using Domain.Enums;

namespace Domain.Dto;

public class ListingSearchDto
{
    public string? Location { get; set; }

    public decimal? MinimumPrice { get; set; }

    public decimal? MaximumPrice { get; set; }

    public int? MinimumRooms { get; set; }

    public int? MaximumRooms { get; set; }

    public double? MinimumArea { get; set; }

    public double? MaximumArea { get; set; }

    public PropertyType? PropertyType { get; set; }

    public bool? IsFurnished { get; set; }

    public bool? AllowsPets { get; set; }

    public bool? AllowsSmoking { get; set; }

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}