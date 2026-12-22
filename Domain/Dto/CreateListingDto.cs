
using Domain.Enums;

namespace Domain.Dto;

public class CreateListingDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double Area { get; set; }

    public int NumberOfRooms { get; set; }

    public int NumberOfBathrooms { get; set; }

    public PropertyType PropertyType { get; set; }

    public bool IsFurnished { get; set; }

    public bool AllowsPets { get; set; }

    public bool AllowsSmoking { get; set; }
}
