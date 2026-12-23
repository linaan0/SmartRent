namespace Domain.DTOs.Reviews;

using System.ComponentModel.DataAnnotations;

public class ReviewRequestDto
{
    [Required]
    public Guid ReviewedUserId { get; set; }

    public Guid? ListingId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(2000)]
    public string? Comment { get; set; }
}