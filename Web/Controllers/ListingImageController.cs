using System.Security.Claims;
using Domain.Dto;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace Web.Controllers;

[ApiController]
[Route("api/listings")]
[Authorize(Roles = nameof(UserRole.Owner))]
public class ListingImageController(IListingImageService imageService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("{listingId:guid}/images")]
    public async Task<IActionResult> Add(Guid listingId, [FromBody] CreateListingImageDto dto)
    {
        return await imageService.AddImage(listingId, dto, UserId) ? NoContent() : NotFound();
    }

    [HttpDelete("images/{imageId:guid}")]
    public async Task<IActionResult> Delete(Guid imageId)
    {
        return await imageService.DeleteImage(imageId, UserId) ? NoContent() : NotFound();
    }

    [HttpPut("images/{imageId:guid}/primary")]
    public async Task<IActionResult> SetPrimary(Guid imageId)
    {
        return await imageService.SetPrimaryImage(imageId, UserId) ? NoContent() : NotFound();
    }
}