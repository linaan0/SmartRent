using Domain.Entities;
using Domain.Enums;

namespace Domain.Dto;

public record RegisterDto(string Email, string Password, string FirstName, string LastName, UserRole Role);

public record LoginDto(string Email, string Password);

public record TokenDto(string Token, DateTime ExpiresAt);

public record AuthResultDto(User? User, TokenDto? Token, IReadOnlyList<string> Errors)
{
    public bool Succeeded => User != null && Token != null;

    public static AuthResultDto Success(User user, TokenDto token) => new(user, token, []);
    public static AuthResultDto Failure(params string[] errors) => new(null, null, errors);
}
