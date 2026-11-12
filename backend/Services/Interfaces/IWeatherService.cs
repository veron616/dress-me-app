using DressMe.Models.DTOs;

namespace DressMe.Services.Interfaces;

public interface IWeatherService
{
    Task<WeatherResponseDto> GetForecastAsync(
        double latitude,
        double longitude,
        CancellationToken ct = default);
}