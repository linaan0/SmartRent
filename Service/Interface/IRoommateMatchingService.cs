namespace Service.Interface;

using Domain.DTOs.Roommates;

public interface IRoommateMatchingService
{
    Task<IEnumerable<RoommateProfileResponseDto>> FindMatchesAsync(
        Guid userId);
    Task<RoommateProfileResponseDto?> GetMatchDetailsAsync(Guid profileId);
}
