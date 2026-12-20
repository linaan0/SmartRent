using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Mapper;
using Web.Request;

namespace Web.Controllers;

// !! koga ke ima JWT najava, da ne zaboravam da stavam [Authorize]
[ApiController]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly NotificationMapper _notificationMapper;
    private readonly ICurrentUserService _currentUser;

    public NotificationController(NotificationMapper notificationMapper, ICurrentUserService currentUser)
    {
        _notificationMapper = notificationMapper;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromQuery] PaginatedRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        return Ok(await _notificationMapper.GetAllPaginatedAsync(userId.Value, request));
    }

    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadAsync()
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        return Ok(await _notificationMapper.GetUnreadAsync(userId.Value));
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCountAsync()
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        return Ok(new { count = await _notificationMapper.GetUnreadCountAsync(userId.Value) });
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsReadAsync([FromRoute] Guid id)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _notificationMapper.MarkAsReadAsync(userId.Value, id));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsReadAsync()
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        await _notificationMapper.MarkAllAsReadAsync(userId.Value);
        return NoContent();
    }
}