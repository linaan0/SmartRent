namespace Web.Controllers;
using System.Security.Claims;
using Domain.DTOs.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

[ApiController]
[Route("api/reviews")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview(
        ReviewRequestDto request)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(value, out var reviewerId))
            return Unauthorized();

        try
        {
            var review = await _reviewService.CreateReviewAsync(
                reviewerId, request);

            return Ok(review);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("{reviewId:guid}")]
    public async Task<IActionResult> GetReview(Guid reviewId)
    {
        var review = await _reviewService.GetReviewByIdAsync(reviewId);

        if (review == null)
            return NotFound();

        return Ok(review);
    }

    [HttpGet("user/{reviewedUserId:guid}")]
    public async Task<IActionResult> GetReviews(Guid reviewedUserId)
    {
        var reviews = await _reviewService
            .GetReviewsForUserAsync(reviewedUserId);

        return Ok(reviews);
    }

    [HttpGet("user/{reviewedUserId:guid}/average")]
    public async Task<IActionResult> GetAverageRating(
        Guid reviewedUserId)
    {
        var average = await _reviewService
            .GetAverageRatingAsync(reviewedUserId);

        return Ok(new { reviewedUserId, averageRating = average });
    }

    [HttpDelete("{reviewId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(Guid reviewId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(value, out var reviewerId))
            return Unauthorized();

        var deleted = await _reviewService.DeleteReviewAsync(
            reviewId, reviewerId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
