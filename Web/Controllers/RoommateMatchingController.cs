namespace Web.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

[ApiController]
[Route("api/roommate-matching")]
[Authorize]
public class RoommateMatchingController : ControllerBase
{
    private readonly IRoommateMatchingService _matchingService;

    public RoommateMatchingController(
        IRoommateMatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    [HttpGet]
    public async Task<IActionResult> FindMatches()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(value, out var userId))
            return Unauthorized();

        var matches = await _matchingService.FindMatchesAsync(userId);

        return Ok(matches);
    }
    
    [HttpGet("{profileId:guid}")]
    public async Task<IActionResult> GetMatchDetails(Guid profileId)
    {
        var match = await _matchingService.GetMatchDetailsAsync(profileId);

        if (match == null)
        {
            return NotFound();
        }

        return Ok(match);
    }
}
