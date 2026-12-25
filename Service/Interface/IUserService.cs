using Domain.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Service.Interface;

public interface IUserService
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> UpdateProfileAsync(Guid id, UpdateProfileDto dto);
    Task<IdentityResult?> ChangePasswordAsync(Guid id, string currentPassword, string newPassword);
    Task<User?> SetProfilePictureAsync(Guid id, string url);
}
