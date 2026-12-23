namespace Service.Implementation;

using Domain.DTOs.Roommates;
using Domain.Entities;
using Repository.Interface;
using Service.Interface;

public class RoommateMatchingService : IRoommateMatchingService
{
    private readonly IRepository<RoommateProfile> _roommateRepository;

    public RoommateMatchingService(
        IRepository<RoommateProfile> roommateRepository)
    {
        _roommateRepository = roommateRepository;
    }

    public async Task<IEnumerable<RoommateProfileResponseDto>> FindMatchesAsync(
        Guid userId)
    {
        var currentUser = await _roommateRepository.Get(
            profile => profile,
            profile => profile.UserId == userId);

        if (currentUser == null)
        {
            return Enumerable.Empty<RoommateProfileResponseDto>();
        }

        var candidates = await _roommateRepository.GetAllAsync(
            profile => new RoommateProfileResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Age = profile.Age,
                MinimumBudget = profile.MinimumBudget,
                MaximumBudget = profile.MaximumBudget,
                PreferredLocation = profile.PreferredLocation,
                IsSmoker = profile.IsSmoker,
                HasPets = profile.HasPets,
                LifestyleDescription = profile.LifestyleDescription,
                Preferences = profile.Preferences,
                UpdatedAt = profile.UpdatedAt
            },
            profile =>
                profile.UserId != userId &&
                profile.MinimumBudget <= currentUser.MaximumBudget &&
                profile.MaximumBudget >= currentUser.MinimumBudget &&
                profile.IsSmoker == currentUser.IsSmoker &&
                profile.HasPets == currentUser.HasPets
        );

        return candidates
            .Where(profile => string.Equals(
                profile.PreferredLocation,
                currentUser.PreferredLocation,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    public async Task<RoommateProfileResponseDto?> GetMatchDetailsAsync(
        Guid profileId)
    {
        return await _roommateRepository.Get(
            profile => new RoommateProfileResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Age = profile.Age,
                MinimumBudget = profile.MinimumBudget,
                MaximumBudget = profile.MaximumBudget,
                PreferredLocation = profile.PreferredLocation,
                IsSmoker = profile.IsSmoker,
                HasPets = profile.HasPets,
                LifestyleDescription = profile.LifestyleDescription,
                Preferences = profile.Preferences,
                UpdatedAt = profile.UpdatedAt
            },
            profile => profile.Id == profileId);
    }
}
