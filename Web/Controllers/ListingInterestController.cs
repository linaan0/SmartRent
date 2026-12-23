using System.Security.Claims;
using Domain.Dto;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Response;

namespace Web.Controllers;

[ApiController]
[Route("api/listings/{listingId:guid}/interests")]
public class ListingInterestController(IListingInterestService interestService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Tenant))]
    public async Task<IActionResult> Send(Guid listingId, [FromBody] CreateListingInterestDto dto)
    {
        if (await interestService.SendInterest(listingId, UserId, dto)) return NoContent();

        return BadRequest(new
        {
            errors = new[] { "You cannot send interest for this listing. You may have already sent one." }
        });
    }

    // samo sopstvenikot na oglasot gi gleda interesite
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Owner))]
    public async Task<IActionResult> GetAll(Guid listingId)
    {
        var interests = await interestService.GetInterests(listingId, UserId);
        return interests == null ? NotFound() : Ok(interests.Select(ListingInterestResponse.From));
    }
}