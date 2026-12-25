using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Mapper;
using Web.Request;

namespace Web.Controllers;

// !! koga ke ima JWT najava, da ne zaboravam da stavam [Authorize]
[ApiController]
[Route("api/conversations")]
public class ConversationController : ControllerBase
{
    private readonly ConversationMapper _mapper;
    private readonly ICurrentUserService _currentUser;

    public ConversationController(ConversationMapper mapper, ICurrentUserService currentUser)
    {
        _mapper = mapper;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateConversationRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _mapper.GetOrCreateAsync(userId.Value, request));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromQuery] PaginatedRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        return Ok(await _mapper.GetAllPaginatedAsync(userId.Value, request));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _mapper.GetByIdAsync(userId.Value, id));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id}/messages")]
    public async Task<IActionResult> GetMessagesAsync([FromRoute] Guid id, [FromQuery] PaginatedRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _mapper.GetMessagesAsync(userId.Value, id, request));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/messages")]
    public async Task<IActionResult> SendMessageAsync([FromRoute] Guid id, [FromBody] SendMessageRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _mapper.SendMessageAsync(userId.Value, id, request));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsReadAsync([FromRoute] Guid id)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            await _mapper.MarkAsReadAsync(userId.Value, id);
            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }
}