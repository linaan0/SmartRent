using Domain.Enums;

namespace Web.Response;

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    UserRole Role);
