using System.Security.Claims;
using Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace Web.Controllers;

[Authorize]
public class SavedSearchController : Controller
{
    private readonly ISavedSearchService _savedSearchService;

    public SavedSearchController(ISavedSearchService savedSearchService)
    {
        _savedSearchService = savedSearchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var searches = await _savedSearchService.GetSavedSearches(userId);

        return View(searches);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSavedSearchDto dto)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await _savedSearchService.CreateSavedSearch(dto, userId);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var deleted = await _savedSearchService.DeleteSavedSearch(id, userId);

        if (!deleted)
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}