using DressMe.Models.DTOs;

namespace DressMe.Services.Interfaces;

public interface IOutfitService
{
    Task<OutfitRecommendationDto> GetTodayOutfitAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default);

    Task<WeeklyCalendarResponseDto> GetWeeklyCalendarAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default);
}