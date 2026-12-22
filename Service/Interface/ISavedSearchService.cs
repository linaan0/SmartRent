using Domain.Dto;
using Domain.Entities;

namespace Service.Interface;

public interface ISavedSearchService
{
    Task<SavedSearch> CreateSavedSearch(
        CreateSavedSearchDto dto, Guid userId);

    Task<List<SavedSearch>> GetSavedSearches(Guid userId);

    Task<bool> DeleteSavedSearch(Guid id, Guid userId);
}