using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Dto;

public class CreateListingDto
{
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 1000000)]
    public decimal Price { get; set; }

    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Range(-90d, 90d)]
    public double Latitude { get; set; }

    [Range(-180d, 180d)]
    public double Longitude { get; set; }

    [Range(1d, 100000d)]
    public double Area { get; set; }

    [Range(1, 100)]
    public int NumberOfRooms { get; set; }

    [Range(0, 100)]
    public int NumberOfBathrooms { get; set; }

    [EnumDataType(typeof(PropertyType))]
    public PropertyType PropertyType { get; set; }

    public bool IsFurnished { get; set; }

    public bool AllowsPets { get; set; }

    public bool AllowsSmoking { get; set; }
}