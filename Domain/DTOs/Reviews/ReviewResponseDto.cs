namespace Domain.DTOs.Reviews;

public class ReviewResponseDto
{
    public Guid Id { get; set; }

    public Guid ReviewerId { get; set; }

    public Guid ReviewedUserId { get; set; }

    public Guid? ListingId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}