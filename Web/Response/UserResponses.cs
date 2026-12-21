using Domain.Enums;

namespace Web.Response;

// sopstven profil
public record UserResponse(Guid Id, string Email, string FirstName, string LastName,
    string? PhoneNumber, string? ProfilePictureUrl, UserRole Role, DateTime CreatedAt);

// javen profil: bez email i telefon
public record PublicUserResponse(Guid Id, string FirstName, string LastName,
    string? ProfilePictureUrl, UserRole Role, DateTime CreatedAt);
