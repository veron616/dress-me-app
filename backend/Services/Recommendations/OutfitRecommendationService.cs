using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;

namespace DressMe.Services.Recommendations;

public class OutfitRecommendationService(
    IWeatherService weatherService,
    IWardrobeService wardrobeService) : IOutfitService
{
    public async Task<OutfitRecommendationDto> GetTodayOutfitAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default)
    {
        var weather = await weatherService.GetForecastAsync(latitude, longitude, ct);
        var items = await wardrobeService.GetItemsAsync(userId, includeDeleted: false, ct: ct);

        return BuildOutfitForConditions(
            date: DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd"),
            targetTemp: weather.Current.ApparentTemperature,
            precipitation: weather.Current.Precipitation,
            windSpeed: weather.Current.WindSpeed,
            condition: weather.Current.Condition,
            wardrobe: items,
            daySeed: DateTime.Now.DayOfYear);
    }

    public async Task<WeeklyCalendarResponseDto> GetWeeklyCalendarAsync(
        string userId,
        double latitude,
        double longitude,
        CancellationToken ct = default)
    {
        var weather = await weatherService.GetForecastAsync(latitude, longitude, ct);
        var items = await wardrobeService.GetItemsAsync(userId, includeDeleted: false, ct: ct);

        var days = new List<OutfitRecommendationDto>();
        var uniqueItems = new Dictionary<string, ClothingItem>();

        for (int i = 0; i < weather.Daily.Count; i++)
        {
            var day = weather.Daily[i];
            // Дневная комфортная температура с учётом утреннего и дневного прогрева
            double daytimeTemp = Math.Round(day.TempMin * 0.3 + day.TempMax * 0.7, 1);

            var outfit = BuildOutfitForConditions(
                date: day.Date,
                targetTemp: daytimeTemp,
                precipitation: day.PrecipitationSum,
                windSpeed: day.WindSpeedMax,
                condition: day.Condition,
                wardrobe: items,
                daySeed: i + DateTime.Now.DayOfYear);

            days.Add(outfit);

            foreach (var item in outfit.Items)
            {
                uniqueItems.TryAdd(item.Id, item);
            }
        }

        return new WeeklyCalendarResponseDto
        {
            Days = days,
            ItemsToPrepare = uniqueItems.Values.ToList()
        };
    }

    private static OutfitRecommendationDto BuildOutfitForConditions(
        string date,
        double targetTemp,
        double precipitation,
        double windSpeed,
        string condition,
        List<ClothingItem> wardrobe,
        int daySeed)
    {
        var tips = new List<string>();
        var selectedItems = new List<ClothingItem>();

        if (wardrobe.Count == 0)
        {
            tips.Add("В гардеробе пока нет вещей. Добавьте одежду по фото, чтобы получать персональные образы.");
            return new OutfitRecommendationDto
            {
                Date = date,
                TargetTemperature = targetTemp,
                WeatherCondition = condition,
                Items = selectedItems,
                Tips = tips,
                IsCompleteOutfit = false
            };
        }

        // Подбираем вещи, подходящие по температурному диапазону (с допуском ±2°C)
        var suitable = wardrobe
            .Where(x => x.MinTemp - 2 <= targetTemp && x.MaxTemp + 2 >= targetTemp)
            .ToList();

        var grouped = suitable
            .GroupBy(x => ClothingSlotClassifier.DetectSlot(x.Type))
            .ToDictionary(g => g.Key, g => g.ToList());

        // 1. Верхняя одежда (обязательна при температуре ниже +16°C или при осадках/ветре)
        bool needsOuterwear = targetTemp < 16 || precipitation > 0.5 || windSpeed > 8;
        if (needsOuterwear && grouped.TryGetValue(ClothingSlot.Outerwear, out var outerwearList))
        {
            selectedItems.Add(PickItemWithRotation(outerwearList, targetTemp, daySeed));
        }
        else if (needsOuterwear)
        {
            tips.Add("Подходящей верхней одежды под эту температуру в гардеробе не найдено.");
        }

        // 2. Базовый верх
        if (grouped.TryGetValue(ClothingSlot.Top, out var topList))
        {
            selectedItems.Add(PickItemWithRotation(topList, targetTemp, daySeed));
        }

        // 3. Низ
        if (grouped.TryGetValue(ClothingSlot.Bottom, out var bottomList))
        {
            selectedItems.Add(PickItemWithRotation(bottomList, targetTemp, daySeed));
        }

        // 4. Обувь
        if (grouped.TryGetValue(ClothingSlot.Shoes, out var shoesList))
        {
            selectedItems.Add(PickItemWithRotation(shoesList, targetTemp, daySeed));
        }

        // 5. Тёплые аксессуары при температуре ниже +3°C
        if (targetTemp <= 3 && grouped.TryGetValue(ClothingSlot.Accessory, out var accList))
        {
            selectedItems.Add(PickItemWithRotation(accList, targetTemp, daySeed));
        }

        // Погодные подсказки
        if (precipitation > 0.2)
            tips.Add("Ожидаются осадки — лучше взять зонт и выбрать непромокаемую обувь.");

        if (windSpeed > 7.0)
            tips.Add($"Порывистый ветер ({windSpeed:F1} м/с) — отдайте предпочтение закрытому вороту или капюшону.");

        if (targetTemp <= -10)
            tips.Add("Морозно — рекомендуем многослойность (термобельё или тёплый свитер под куртку).");

        bool isComplete = selectedItems.Any(i => ClothingSlotClassifier.DetectSlot(i.Type) == ClothingSlot.Top)
                       && selectedItems.Any(i => ClothingSlotClassifier.DetectSlot(i.Type) == ClothingSlot.Bottom);

        return new OutfitRecommendationDto
        {
            Date = date,
            TargetTemperature = targetTemp,
            WeatherCondition = condition,
            Items = selectedItems,
            Tips = tips,
            IsCompleteOutfit = isComplete
        };
    }

    private static ClothingItem PickItemWithRotation(List<ClothingItem> candidates, double targetTemp, int seed)
    {
        // Сортируем по близости середины температурного диапазона вещи к текущей погоде,
        // а среди лучших делаем ротацию по дням недели, чтобы образы не дублировались каждый день
        var ranked = candidates
            .OrderBy(x => Math.Abs((x.MinTemp + x.MaxTemp) / 2.0 - targetTemp))
            .Take(3)
            .ToList();

        return ranked[Math.Abs(seed) % ranked.Count];
    }
}