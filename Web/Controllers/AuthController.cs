using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Mapper;
using Web.Request;

namespace Web.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthMapper authMapper) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request)
    {
        var (response, errors) = await authMapper.RegisterAsync(request);
        if (response != null) return Ok(response);

        return BadRequest(new { errors });
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
    {
        var (response, errors) = await authMapper.LoginAsync(request);
        if (response != null) return Ok(response);

        return Unauthorized(new { errors });
    }

    // JWT ne se cuva na serverot: klientot go brise tokenot
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() => NoContent();
}
