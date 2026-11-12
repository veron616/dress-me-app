using DressMe.Models.Entities;

namespace DressMe.Models.DTOs;

public class OutfitRecommendationDto
{
    public string Date { get; set; } = string.Empty;
    public double TargetTemperature { get; set; }
    public string WeatherCondition { get; set; } = string.Empty;
    public List<ClothingItem> Items { get; set; } = [];
    public List<string> Tips { get; set; } = [];
    public bool IsCompleteOutfit { get; set; }
}

public class WeeklyCalendarResponseDto
{
    public List<OutfitRecommendationDto> Days { get; set; } = [];
    public List<ClothingItem> ItemsToPrepare { get; set; } = [];
}