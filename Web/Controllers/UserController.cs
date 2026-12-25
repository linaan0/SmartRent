using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Mapper;
using Web.Request;

namespace Web.Controllers;

[Authorize]
[ApiController]
[Route("api/users")]
public class UserController(UserMapper userMapper) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<IActionResult> GetMeAsync()
    {
        var user = await userMapper.GetMeAsync(UserId);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMeAsync([FromBody] UpdateProfileRequest request)
    {
        var user = await userMapper.UpdateAsync(UserId, request);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var user = await userMapper.GetPublicAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordRequest request)
    {
        var result = await userMapper.ChangePasswordAsync(UserId, request);
        if (result == null) return NotFound();
        if (result.Succeeded) return NoContent();

        return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
    }

    [HttpPost("me/photo")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> UploadPhotoAsync(IFormFile file)
    {
        var user = await userMapper.SetPhotoAsync(UserId, file);
        return user == null
            ? BadRequest(new { errors = new[] { "Upload a JPG or PNG image up to 2 MB." } })
            : Ok(user);
    }
}
