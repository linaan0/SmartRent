namespace Service.Interface;

using Domain.DTOs.Roommates;

public interface IRoommateProfileService
{
    Task<RoommateProfileResponseDto> CreateProfileAsync(
        Guid userId,
        RoommateProfileRequestDto request);

    Task<RoommateProfileResponseDto?> GetProfileByUserIdAsync(
        Guid userId);

    Task<RoommateProfileResponseDto?> UpdateProfileAsync(
        Guid userId,
        RoommateProfileRequestDto request);

    Task<bool> DeleteProfileAsync(Guid userId);
    
    Task<IEnumerable<RoommateProfileResponseDto>> SearchProfilesAsync(
        Guid currentUserId,
        string? location,
        decimal? minBudget,
        decimal? maxBudget);
}
