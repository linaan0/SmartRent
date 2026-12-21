using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Request;

public class RegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    // nullable, za da ne stane Owner ako poleto nedostasuva
    [Required, EnumDataType(typeof(UserRole))]
    public UserRole? Role { get; set; }
}
