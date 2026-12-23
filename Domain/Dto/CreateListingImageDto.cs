using System.ComponentModel.DataAnnotations;

namespace Domain.Dto;

public class CreateListingImageDto
{
    [Required, MaxLength(2000)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public int DisplayOrder { get; set; }
}
