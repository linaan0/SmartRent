using System.Security.Claims;
using Domain.Dto;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Response;

namespace Web.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingController(
    IListingService listingService,
    IListingSearchService listingSearchService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    //Prebaruvanje na aktivni oglasi
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ListingSearchDto searchDto)
    {
        var result = await listingSearchService.SearchListings(searchDto);
        return Ok(ListingSearchResponse.From(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var listing = await listingService.GetListingById(id);
        if (listing == null) return NotFound();

        // neaktiven oglas go gleda samo sopstvenikot
        var isOwner = User.FindFirstValue(ClaimTypes.NameIdentifier) == listing.OwnerId.ToString();
        if (listing.Status != ListingStatus.Active && !isOwner) return NotFound();

        return Ok(ListingResponse.From(listing));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Owner))]
    public async Task<IActionResult> Create([FromBody] CreateListingDto dto)
    {
        var listing = await listingService.CreateListing(dto, UserId);
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, ListingResponse.From(listing));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Owner))]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateListingDto dto)
    {
        return await listingService.UpdateListing(id, dto, UserId) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Owner))]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await listingService.DeleteListing(id, UserId) ? NoContent() : NotFound();
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = nameof(UserRole.Owner))]
    public async Task<IActionResult> SetStatus(Guid id, [FromQuery] ListingStatus status)
    {
        if (!Enum.IsDefined(status)) return BadRequest();
        return await listingService.SetStatus(id, status, UserId) ? NoContent() : NotFound();
    }
}
