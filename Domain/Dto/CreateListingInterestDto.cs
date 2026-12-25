using System.ComponentModel.DataAnnotations;

namespace Domain.Dto;

public class CreateListingInterestDto
{
    [MaxLength(1000)]
    public string? Message { get; set; }
}
