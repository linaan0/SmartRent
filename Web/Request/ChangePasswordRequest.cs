using System.ComponentModel.DataAnnotations;

namespace Web.Request;

public class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}
