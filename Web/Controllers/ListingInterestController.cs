using System.Security.Claims;
using Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace Web.Controllers;

[Authorize(Roles = "Tenant")]
public class ListingInterestController : Controller
{
    private readonly IListingInterestService _interestService;

    public ListingInterestController(
        IListingInterestService interestService)
    {
        _interestService = interestService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(
        Guid listingId,
        CreateListingInterestDto dto)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var result = await _interestService.SendInterest(
            listingId,
            userId,
            dto
        );

        if (!result)
        {
            TempData["InterestError"] =
                "You cannot send interest for this listing. You may have already sent an interest.";

            return RedirectToAction(
                "Details",
                "Listing",
                new { id = listingId }
            );
        }

        TempData["InterestSuccess"] =
            "Your interest has been sent successfully!";

        return RedirectToAction(
            "Details",
            "Listing",
            new { id = listingId }
        );
    }
}