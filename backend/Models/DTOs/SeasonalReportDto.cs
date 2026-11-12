using DressMe.Models.Entities;

namespace DressMe.Models.DTOs;

public class SeasonalReportDto
{
    public string CurrentSeason { get; set; } = string.Empty;
    public string TargetSeason { get; set; } = string.Empty;
    public bool IsSeasonChangeApproaching { get; set; }
    public string TransitionSummary { get; set; } = string.Empty;
    public double AverageForecastTemp { get; set; }

    public List<ClothingItem> ToTakeOut { get; set; } = [];
    public List<ClothingItem> ToPutAway { get; set; } = [];
    public List<MissingItemSuggestionDto> ToBuy { get; set; } = [];
}

public class MissingItemSuggestionDto
{
    public string CategoryName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string WildberriesSearchUrl { get; set; } = string.Empty;
}