
using Domain.DTOs.Roommates;
using Domain.Entities;
using Repository.Interface;
using Service.Interface;

namespace Service.Implementation;

public class RoommateProfileService : IRoommateProfileService
{
    private readonly IRepository<RoommateProfile> _roommateRepository;

    public RoommateProfileService(
        IRepository<RoommateProfile> roommateRepository)
    {
        _roommateRepository = roommateRepository;
    }

    public async Task<RoommateProfileResponseDto> CreateProfileAsync(
        Guid userId,
        RoommateProfileRequestDto request)
    {
        var existingProfile = await _roommateRepository.Get(
            profile => profile.Id,
            profile => profile.UserId == userId);

        if (existingProfile != Guid.Empty)
        {
            throw new InvalidOperationException(
                "The user already has a roommate profile.");
        }

        ValidateBudget(request);

        var profile = new RoommateProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Age = request.Age,
            MinimumBudget = request.MinimumBudget,
            MaximumBudget = request.MaximumBudget,
            PreferredLocation = request.PreferredLocation.Trim(),
            IsSmoker = request.IsSmoker,
            HasPets = request.HasPets,
            LifestyleDescription = request.LifestyleDescription,
            Preferences = request.Preferences,
            UpdatedAt = DateTime.UtcNow
        };

        await _roommateRepository.InsertAsync(profile);

        return MapToResponseDto(profile);
    }

    public async Task<RoommateProfileResponseDto?> GetProfileByUserIdAsync(
        Guid userId)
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
            profile => profile.UserId == userId);
    }

    public async Task<RoommateProfileResponseDto?> UpdateProfileAsync(
        Guid userId,
        RoommateProfileRequestDto request)
    {
        ValidateBudget(request);

        var profile = await _roommateRepository.Get(
            profile => profile,
            profile => profile.UserId == userId);

        if (profile == null)
        {
            return null;
        }

        profile.Age = request.Age;
        profile.MinimumBudget = request.MinimumBudget;
        profile.MaximumBudget = request.MaximumBudget;
        profile.PreferredLocation = request.PreferredLocation.Trim();
        profile.IsSmoker = request.IsSmoker;
        profile.HasPets = request.HasPets;
        profile.LifestyleDescription = request.LifestyleDescription;
        profile.Preferences = request.Preferences;
        profile.UpdatedAt = DateTime.UtcNow;

        await _roommateRepository.UpdateAsync(profile);

        return MapToResponseDto(profile);
    }

    public async Task<bool> DeleteProfileAsync(Guid userId)
    {
        var profile = await _roommateRepository.Get(
            profile => profile,
            profile => profile.UserId == userId);

        if (profile == null)
        {
            return false;
        }

        await _roommateRepository.DeleteAsync(profile);

        return true;
    }

    private static void ValidateBudget(RoommateProfileRequestDto request)
    {
        if (request.MinimumBudget > request.MaximumBudget)
        {
            throw new ArgumentException(
                "Minimum budget cannot be greater than maximum budget.");
        }
    }

    private static RoommateProfileResponseDto MapToResponseDto(
        RoommateProfile profile)
    {
        return new RoommateProfileResponseDto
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
        };
    }
    
    public async Task<IEnumerable<RoommateProfileResponseDto>> SearchProfilesAsync(
        Guid currentUserId,
        string? location,
        decimal? minBudget,
        decimal? maxBudget)
    {
        var min = minBudget ?? 0;
        var max = maxBudget ?? decimal.MaxValue;

        if (min > max)
        {
            throw new ArgumentException(
                "Minimum budget cannot be greater than maximum budget.");
        }

        var profiles = await _roommateRepository.GetAllAsync(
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
            profile => profile.UserId != currentUserId &&
                       profile.MaximumBudget >= min &&
                       profile.MinimumBudget <= max);

        if (string.IsNullOrWhiteSpace(location))
        {
            return profiles;
        }

        return profiles
            .Where(profile => string.Equals(
                profile.PreferredLocation,
                location.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
