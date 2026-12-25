using Domain.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Service.Interface;
using Web.Request;
using Web.Response;

namespace Web.Mapper;

public class UserMapper(IUserService userService, IFileUploadService fileUploadService)
{
    private const long MaxPhotoBytes = 2 * 1024 * 1024;

    public async Task<UserResponse?> GetMeAsync(Guid id)
    {
        var user = await userService.GetByIdAsync(id);
        return user == null ? null : ToResponse(user);
    }

    public async Task<PublicUserResponse?> GetPublicAsync(Guid id)
    {
        var u = await userService.GetByIdAsync(id);
        return u == null
            ? null
            : new PublicUserResponse(u.Id, u.FirstName, u.LastName, u.ProfilePictureUrl, u.Role, u.CreatedAt);
    }

    public async Task<UserResponse?> UpdateAsync(Guid id, UpdateProfileRequest r)
    {
        var dto = new UpdateProfileDto(r.FirstName, r.LastName, r.PhoneNumber);
        var user = await userService.UpdateProfileAsync(id, dto);
        return user == null ? null : ToResponse(user);
    }

    public Task<IdentityResult?> ChangePasswordAsync(Guid id, ChangePasswordRequest r) =>
        userService.ChangePasswordAsync(id, r.CurrentPassword, r.NewPassword);

    // null = nevalidna slika ili nepostoecki korisnik
    public async Task<UserResponse?> SetPhotoAsync(Guid id, IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxPhotoBytes) return null;

        var current = await userService.GetByIdAsync(id);
        if (current == null) return null;
        var oldUrl = current.ProfilePictureUrl;

        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var bytes = memoryStream.ToArray();

        var extension = GetImageExtension(bytes);
        if (extension == null) return null;

        // ekstenzijata doaga od sodrzinata, ne od imeto sto go isprakja klientot
        var url = await fileUploadService.UploadFileAsync(bytes, $"photo{extension}", "profiles");

        var user = await userService.SetProfilePictureAsync(id, url);
        if (user == null) return null;

        fileUploadService.DeleteFile(oldUrl);
        return ToResponse(user);
    }

    private static string? GetImageExtension(byte[] bytes)
    {
        ReadOnlySpan<byte> data = bytes;
        if (data.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
        if (data.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return ".png";
        return null;
    }

    private static UserResponse ToResponse(User u) => new(u.Id, u.Email!, u.FirstName, u.LastName,
        u.PhoneNumber, u.ProfilePictureUrl, u.Role, u.CreatedAt);
}
