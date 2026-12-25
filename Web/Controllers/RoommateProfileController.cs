namespace Web.Controllers;
using System.Security.Claims;
using Domain.DTOs.Roommates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

[ApiController]
[Route("api/roommate-profiles")]
[Authorize]
public class RoommateProfileController : ControllerBase
{
    private readonly IRoommateProfileService _roommateProfileService;

    public RoommateProfileController(
        IRoommateProfileService roommateProfileService)
    {
        _roommateProfileService = roommateProfileService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProfile(
        RoommateProfileRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _roommateProfileService.CreateProfileAsync(
                userId.Value, request);

            return CreatedAtAction(
                nameof(GetMyProfile), null, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var profile = await _roommateProfileService
            .GetProfileByUserIdAsync(userId.Value);

        if (profile == null)
            return NotFound();

        return Ok(profile);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile(
        RoommateProfileRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var profile = await _roommateProfileService
                .UpdateProfileAsync(userId.Value, request);

            if (profile == null)
                return NotFound();

            return Ok(profile);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteProfile()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var deleted = await _roommateProfileService
            .DeleteProfileAsync(userId.Value);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
    
    [HttpGet("/api/roommates")]
    public async Task<IActionResult> SearchProfiles(
        [FromQuery] string? location,
        [FromQuery] decimal? minBudget,
        [FromQuery] decimal? maxBudget)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var profiles = await _roommateProfileService.SearchProfilesAsync(
                userId.Value, location, minBudget, maxBudget);

            return Ok(profiles);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("/api/roommates/{userId:guid}")]
    public async Task<IActionResult> GetProfileByUserId(Guid userId)
    {
        var profile = await _roommateProfileService
            .GetProfileByUserIdAsync(userId);

        if (profile == null)
            return NotFound();

        return Ok(profile);
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(value, out var userId))
            return userId;

        return null;
    }
}
