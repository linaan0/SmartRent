using Domain.Dto;

namespace Service.Interface;

public interface IListingSearchService
{
    Task<ListingSearchResultDto> SearchListings(ListingSearchDto searchDto);
}