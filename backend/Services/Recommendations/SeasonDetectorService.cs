using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;

namespace DressMe.Services.Recommendations;

public class SeasonDetectorService(
    IWeatherService weatherService,
    IWardrobeService wardrobeService) : ISeasonService
{
    public async Task<SeasonalReportDto> GetSeasonalReportAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default)
    {
        var weather = await weatherService.GetForecastAsync(latitude, longitude, ct);
        var wardrobe = await wardrobeService.GetItemsAsync(userId, includeDeleted: false, ct: ct);

        double avgTemp = weather.Daily.Count > 0
            ? Math.Round(weather.Daily.Average(d => (d.TempMin + d.TempMax) / 2.0), 1)
            : weather.Current.Temperature;

        var (currentSeason, targetSeason, isApproaching, summary) = DetectSeasonTransition(DateTime.UtcNow, avgTemp);

        // 1. Что достать: вещи целевого сезона (или всесезонные, подходящие по температуре прогноза)
        var toTakeOut = wardrobe
            .Where(x => string.Equals(x.Season, targetSeason, StringComparison.OrdinalIgnoreCase)
                     || (x.Season == "AllSeason" && x.MinTemp <= avgTemp + 5 && x.MaxTemp >= avgTemp - 5))
            .ToList();

        // 2. Что убрать: вещи уходящего сезона (не AllSeason), не подходящие под грядущую температуру
        var toPutAway = wardrobe
            .Where(x => !string.Equals(x.Season, targetSeason, StringComparison.OrdinalIgnoreCase)
                     && !string.Equals(x.Season, "AllSeason", StringComparison.OrdinalIgnoreCase)
                     && (x.MinTemp > avgTemp + 6 || x.MaxTemp < avgTemp - 6))
            .ToList();

        // 3. Чего не хватает (докупить) + генерация ссылки «Найти на WB»
        var toBuy = BuildMissingSuggestions(targetSeason, toTakeOut);

        return new SeasonalReportDto
        {
            CurrentSeason = currentSeason,
            TargetSeason = targetSeason,
            IsSeasonChangeApproaching = isApproaching,
            TransitionSummary = summary,
            AverageForecastTemp = avgTemp,
            ToTakeOut = toTakeOut,
            ToPutAway = toPutAway,
            ToBuy = toBuy
        };
    }

    private static (string Current, string Target, bool Approaching, string Summary) DetectSeasonTransition(
        DateTime now,
        double avgTemp)
    {
        int month = now.Month;

        // Определяем базовый календарный сезон
        string calendarSeason = month switch
        {
            12 or 1 or 2 => "Winter",
            3 or 4 or 5 => "Spring",
            6 or 7 or 8 => "Summer",
            _ => "Autumn"
        };

        // Проверяем климатический сдвиг по 7-дневному прогнозу
        if (calendarSeason == "Autumn" && (month == 11 || avgTemp <= 3.0))
        {
            return ("Autumn", "Winter", true,
                $"Средняя температура на неделе {avgTemp:+0.0;-0.0;0}°C — приближается зимний сезон, пора подготовить тёплые вещи.");
        }

        if (calendarSeason == "Winter" && (month == 2 || avgTemp >= 2.0))
        {
            return ("Winter", "Spring", true,
                $"Температура поднимается до {avgTemp:+0.0;-0.0;0}°C — скоро весна, можно готовить демисезонный гардероб.");
        }

        if (calendarSeason == "Spring" && (month == 5 || avgTemp >= 17.0))
        {
            return ("Spring", "Summer", true,
                $"Прогнозируется потепление до {avgTemp:+0.0;-0.0;0}°C — приближается летний сезон.");
        }

        if (calendarSeason == "Summer" && (month == 8 || avgTemp <= 15.0))
        {
            return ("Summer", "Autumn", true,
                $"Средняя температура снижается до {avgTemp:+0.0;-0.0;0}°C — пора подготовить вещи на осень.");
        }

        return (calendarSeason, calendarSeason, false,
            $"Погода соответствует текущему сезону ({TranslateSeason(calendarSeason)}, в среднем {avgTemp:+0.0;-0.0;0}°C).");
    }

    private static List<MissingItemSuggestionDto> BuildMissingSuggestions(
        string targetSeason,
        List<ClothingItem> seasonItems)
    {
        var missing = new List<MissingItemSuggestionDto>();
        var existingSlots = seasonItems
            .Select(x => ClothingSlotClassifier.DetectSlot(x.Type))
            .ToHashSet();

        var requiredCapsule = targetSeason switch
        {
            "Winter" => new List<(ClothingSlot Slot, string Name, string Query, string Reason)>
            {
                (ClothingSlot.Outerwear, "Зимняя верхняя одежда", "зимняя куртка пуховик", "Необходима защита от мороза и ветра"),
                (ClothingSlot.Top, "Тёплый свитер или худи", "теплый свитер вязаный", "Базовый утепляющий слой на зиму"),
                (ClothingSlot.Bottom, "Утеплённые брюки или джинсы", "утепленные джинсы брюки", "Для комфорта при минусовой температуре"),
                (ClothingSlot.Shoes, "Зимняя обувь", "зимние ботинки утепленные", "Защита от снега и гололёда"),
                (ClothingSlot.Accessory, "Шапка и шарф", "зимняя шапка шарф комплект", "Обязательны при температуре ниже 0°C")
            },
            "Spring" or "Autumn" => new List<(ClothingSlot Slot, string Name, string Query, string Reason)>
            {
                (ClothingSlot.Outerwear, "Демисезонная куртка или плащ", "демисезонная куртка ветровка", "Защита от переменчивой погоды и дождя"),
                (ClothingSlot.Top, "Лонгслив или свитшот", "свитшот лонгслив базовый", "Универсальный верх для межсезонья"),
                (ClothingSlot.Bottom, "Джинсы или повседневные брюки", "джинсы прямые классические", "Базовый низ на каждый день"),
                (ClothingSlot.Shoes, "Демисезонные ботинки или кроссовки", "демисезонные ботинки кроссовки", "Подходят для влажной погоды")
            },
            _ => new List<(ClothingSlot Slot, string Name, string Query, string Reason)>
            {
                (ClothingSlot.Top, "Лёгкая футболка или рубашка", "футболка хлопковая базовая", "Комфорт в тёплую погоду"),
                (ClothingSlot.Bottom, "Шорты или лёгкие брюки", "шорты летние легкие", "Базовый летний низ"),
                (ClothingSlot.Shoes, "Лёгкие кеды или сандалии", "кеды легкие летние", "Дышащая обувь на лето")
            }
        };

        foreach (var req in requiredCapsule)
        {
            if (!existingSlots.Contains(req.Slot))
            {
                missing.Add(new MissingItemSuggestionDto
                {
                    CategoryName = req.Name,
                    Reason = req.Reason,
                    WildberriesSearchUrl = $"https://www.wildberries.ru/catalog/0/search.aspx?search={Uri.EscapeDataString(req.Query)}"
                });
            }
        }

        return missing;
    }

    private static string TranslateSeason(string season) => season switch
    {
        "Winter" => "Зима",
        "Spring" => "Весна",
        "Summer" => "Лето",
        "Autumn" => "Осень",
        _ => season
    };
}