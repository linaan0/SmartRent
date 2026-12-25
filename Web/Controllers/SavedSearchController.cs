using System.Security.Claims;
using Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Response;

namespace Web.Controllers;

[Authorize]
[ApiController]
[Route("api/saved-searches")]
public class SavedSearchController(ISavedSearchService savedSearchService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var searches = await savedSearchService.GetSavedSearches(UserId);
        return Ok(searches.Select(SavedSearchResponse.From));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSavedSearchDto dto)
    {
        var search = await savedSearchService.CreateSavedSearch(dto, UserId);
        return Ok(SavedSearchResponse.From(search));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await savedSearchService.DeleteSavedSearch(id, UserId) ? NoContent() : NotFound();
    }
}