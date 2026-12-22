using System.Security.Claims;
using Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace Web.Controllers;

public class ListingController : Controller
{
    private readonly IListingService _listingService;
    private readonly IListingSearchService _listingSearchService;

    public ListingController(
        IListingService listingService,
        IListingSearchService listingSearchService)
    {
        _listingService = listingService;
        _listingSearchService = listingSearchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ListingSearchDto searchDto)
    {
        var result = await _listingSearchService.SearchListings(searchDto);

        return View(result);
    }

    [HttpGet]
    [Authorize(Roles = "Landlord")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Landlord")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateListingDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _listingService.CreateListing(dto, userId);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var listing = await _listingService.GetListingById(id);

        if (listing == null)
            return NotFound();

        return View(listing);
    }

    [HttpGet]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var listing = await _listingService.GetListingById(id);

        if (listing == null)
            return NotFound();

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (listing.OwnerId != userId)
            return Forbid();

        var dto = new UpdateListingDto
        {
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price,
            Address = listing.Address,
            City = listing.City,
            Latitude = listing.Latitude,
            Longitude = listing.Longitude,
            Area = listing.Area,
            NumberOfRooms = listing.NumberOfRooms,
            NumberOfBathrooms = listing.NumberOfBathrooms,
            PropertyType = listing.PropertyType,
            IsFurnished = listing.IsFurnished,
            AllowsPets = listing.AllowsPets,
            AllowsSmoking = listing.AllowsSmoking
        };

        return View(dto);
    }

    [HttpPost]
    [Authorize(Roles = "Landlord")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateListingDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var updated = await _listingService.UpdateListing(id, dto, userId);

        if (!updated)
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Landlord")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var deleted = await _listingService.DeleteListing(id, userId);

        if (!deleted)
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}