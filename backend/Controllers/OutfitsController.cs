using DressMe.Models.DTOs;
using DressMe.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DressMe.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace DressMe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OutfitsController(IOutfitService outfitService) : ControllerBase
{
    private string GetUserId() => User.GetFirebaseUserId();

    [HttpGet("today")]
    public async Task<ActionResult<OutfitRecommendationDto>> GetTodayOutfit(
        [FromQuery] double lat = 57.63,
        [FromQuery] double lon = 39.87,
        CancellationToken ct = default)
    {
        var outfit = await outfitService.GetTodayOutfitAsync(GetUserId(), lat, lon, ct);
        return Ok(outfit);
    }

    [HttpGet("week")]
    public async Task<ActionResult<WeeklyCalendarResponseDto>> GetWeeklyCalendar(
        [FromQuery] double lat = 57.63,
        [FromQuery] double lon = 39.87,
        CancellationToken ct = default)
    {
        var calendar = await outfitService.GetWeeklyCalendarAsync(GetUserId(), lat, lon, ct);
        return Ok(calendar);
    }
}