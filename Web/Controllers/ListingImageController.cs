using System.Security.Claims;
using Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace Web.Controllers;

[Authorize(Roles = "Landlord")]
public class ListingImageController : Controller
{
    private readonly IListingImageService _imageService;

    public ListingImageController(IListingImageService imageService)
    {
        _imageService = imageService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Guid listingId, CreateListingImageDto dto)
    {
        var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _imageService.AddImage(listingId, dto, ownerId);

        if (!result)
            return NotFound();

        return RedirectToAction("Details", "Listing", new { id = listingId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid imageId, Guid listingId)
    {
        var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _imageService.DeleteImage(imageId, ownerId);

        if (!result)
            return NotFound();

        return RedirectToAction("Details", "Listing", new { id = listingId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimary(Guid imageId, Guid listingId)
    {
        var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _imageService.SetPrimaryImage(imageId, ownerId);

        if (!result)
            return NotFound();

        return RedirectToAction("Details", "Listing", new { id = listingId });
    }
}