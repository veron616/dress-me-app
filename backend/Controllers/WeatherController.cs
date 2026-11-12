using DressMe.Models.DTOs;
using DressMe.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DressMe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController(IWeatherService weatherService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<WeatherResponseDto>> GetWeather(
        [FromQuery] double lat = 57.63,
        [FromQuery] double lon = 39.87,
        CancellationToken ct = default)
    {
        var forecast = await weatherService.GetForecastAsync(lat, lon, ct);
        return Ok(forecast);
    }
}