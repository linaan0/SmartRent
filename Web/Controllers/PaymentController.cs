using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Web.Mapper;
using Web.Request;

namespace Web.Controllers;

[Authorize]
[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly PaymentMapper _mapper;
    private readonly ICurrentUserService _currentUser;

    public PaymentController(PaymentMapper mapper, ICurrentUserService currentUser)
    {
        _mapper = mapper;
        _currentUser = currentUser;
    }

    // Kreira plakjanje vo status Pending i vedna vrakja 202. Zavrsuva podocna (background service)
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreatePaymentRequest request)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            var result = await _mapper.CreateAsync(userId.Value, request);
            return Accepted($"/api/payments/{result.Id}/status", result);
        }
        catch (ArgumentException ex)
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

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetStatusAsync([FromRoute] Guid id)
    {
        var userId = _currentUser.GetUserId();
        if (userId == null) return Unauthorized();

        try
        {
            return Ok(await _mapper.GetStatusAsync(userId.Value, id));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }
}