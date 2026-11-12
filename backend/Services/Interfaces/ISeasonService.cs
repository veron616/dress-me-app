using DressMe.Models.DTOs;

namespace DressMe.Services.Interfaces;

public interface ISeasonService
{
    Task<SeasonalReportDto> GetSeasonalReportAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default);
}