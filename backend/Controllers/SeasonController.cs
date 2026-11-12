using DressMe.Models.DTOs;
using DressMe.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DressMe.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace DressMe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeasonController(ISeasonService seasonService) : ControllerBase
{
    private string GetUserId() => User.GetFirebaseUserId();

    [HttpGet("report")]
    public async Task<ActionResult<SeasonalReportDto>> GetSeasonalReport(
        [FromQuery] double lat = 57.63,
        [FromQuery] double lon = 39.87,
        CancellationToken ct = default)
    {
        var report = await seasonService.GetSeasonalReportAsync(GetUserId(), lat, lon, ct);
        return Ok(report);
    }
}