using System.ComponentModel.DataAnnotations;

namespace Domain.Dto;

public class CreateSavedSearchDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal? MinimumPrice { get; set; }
    public decimal? MaximumPrice { get; set; }
    public string? Location { get; set; }
    public int? MinimumRooms { get; set; }
    public int? MaximumRooms { get; set; }
    public double? MinimumArea { get; set; }
    public double? MaximumArea { get; set; }
    public bool? IsFurnished { get; set; }
    public bool? AllowsPets { get; set; }
    public bool? AllowsSmoking { get; set; }
}
