namespace Domain.DTOs.Roommates;

using System.ComponentModel.DataAnnotations;

public class RoommateProfileRequestDto
{
    [Range(18, 100)]
    public int Age { get; set; }

    [Range(0, 100000)]
    public decimal MinimumBudget { get; set; }

    [Range(0, 100000)]
    public decimal MaximumBudget { get; set; }

    [Required]
    [MaxLength(200)]
    public string PreferredLocation { get; set; } = string.Empty;

    public bool IsSmoker { get; set; }

    public bool HasPets { get; set; }

    public string? LifestyleDescription { get; set; }

    public string? Preferences { get; set; }
}