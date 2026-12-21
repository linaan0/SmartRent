using Domain.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Service.Interface;

namespace Service.Implementation;

public class UserService(UserManager<User> userManager) : IUserService
{
    public async Task<User?> GetByIdAsync(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        return user is { IsActive: true } ? user : null;
    }

    public async Task<User?> UpdateProfileAsync(Guid id, UpdateProfileDto dto)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return null;

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.PhoneNumber = dto.PhoneNumber?.Trim();

        return await SaveAsync(user);
    }

    public async Task<IdentityResult?> ChangePasswordAsync(Guid id, string currentPassword, string newPassword)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return null;

        return await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
    }

    public async Task<User?> SetProfilePictureAsync(Guid id, string url)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return null;

        user.ProfilePictureUrl = url;
        return await SaveAsync(user);
    }

    private async Task<User> SaveAsync(User user)
    {
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        return user;
    }
}
