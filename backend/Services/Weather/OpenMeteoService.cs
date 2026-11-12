using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using DressMe.Models.DTOs;
using DressMe.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace DressMe.Services.Weather;

public class OpenMeteoService(HttpClient httpClient, IMemoryCache cache) : IWeatherService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<WeatherResponseDto> GetForecastAsync(
        double latitude,
        double longitude,
        CancellationToken ct = default)
    {
        string coordKey = $"{latitude.ToString("F2", CultureInfo.InvariantCulture)}_{longitude.ToString("F2", CultureInfo.InvariantCulture)}";
        string freshCacheKey = $"weather_fresh_{coordKey}";
        string fallbackCacheKey = $"weather_fallback_{coordKey}";

        if (cache.TryGetValue(freshCacheKey, out WeatherResponseDto? cached) && cached is not null)
        {
            return cached;
        }

        string latStr = latitude.ToString(CultureInfo.InvariantCulture);
        string lonStr = longitude.ToString(CultureInfo.InvariantCulture);

        string url = $"https://api.open-meteo.com/v1/forecast" +
                     $"?latitude={latStr}&longitude={lonStr}" +
                     $"&current=temperature_2m,apparent_temperature,relative_humidity_2m,precipitation,wind_speed_10m,weather_code" +
                     $"&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum,wind_speed_10m_max" +
                     $"&timezone=auto&forecast_days=7";

        try
        {
            using var response = await httpClient.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();

            var stream = await response.Content.ReadAsStreamAsync(ct);
            var raw = await JsonSerializer.DeserializeAsync<OpenMeteoRawResponse>(stream, JsonOptions, ct)
                      ?? throw new InvalidOperationException("Пустой ответ от Open-Meteo API.");

            var result = MapToDto(raw);

            // Свежий кэш на 30 минут + резервный кэш на 24 часа на случай недоступности API
            cache.Set(freshCacheKey, result, TimeSpan.FromMinutes(30));
            cache.Set(fallbackCacheKey, new WeatherResponseDto
            {
                Current = result.Current,
                Daily = result.Daily,
                IsFromCache = true
            }, TimeSpan.FromHours(24));

            return result;
        }
        catch when (cache.TryGetValue(fallbackCacheKey, out WeatherResponseDto? fallback) && fallback is not null)
        {
            return fallback;
        }
    }

    private static WeatherResponseDto MapToDto(OpenMeteoRawResponse raw)
    {
        var dto = new WeatherResponseDto
        {
            IsFromCache = false,
            Current = new CurrentWeatherDto
            {
                Temperature = raw.Current.Temperature2m,
                ApparentTemperature = raw.Current.ApparentTemperature,
                Humidity = raw.Current.RelativeHumidity2m,
                Precipitation = raw.Current.Precipitation,
                WindSpeed = raw.Current.WindSpeed10m,
                WeatherCode = raw.Current.WeatherCode,
                Condition = DecodeWmoCode(raw.Current.WeatherCode)
            }
        };

        for (int i = 0; i < raw.Daily.Time.Count; i++)
        {
            int code = raw.Daily.WeatherCode[i];
            dto.Daily.Add(new DailyForecastDto
            {
                Date = raw.Daily.Time[i],
                TempMin = raw.Daily.Temperature2mMin[i],
                TempMax = raw.Daily.Temperature2mMax[i],
                PrecipitationSum = raw.Daily.PrecipitationSum[i],
                WindSpeedMax = raw.Daily.WindSpeed10mMax[i],
                WeatherCode = code,
                Condition = DecodeWmoCode(code)
            });
        }

        return dto;
    }

    private static string DecodeWmoCode(int code) => code switch
    {
        0 => "Ясно",
        1 or 2 or 3 => "Переменная облачность",
        45 or 48 => "Туман",
        51 or 53 or 55 or 56 or 57 => "Морось",
        61 or 63 or 65 or 66 or 67 or 80 or 81 or 82 => "Дождь",
        71 or 73 or 75 or 77 or 85 or 86 => "Снег",
        95 or 96 or 99 => "Гроза",
        _ => "Облачно"
    };

    // Внутренние модели для десериализации ответа Open-Meteo
    private sealed class OpenMeteoRawResponse
    {
        [JsonPropertyName("current")]
        public RawCurrent Current { get; set; } = new();

        [JsonPropertyName("daily")]
        public RawDaily Daily { get; set; } = new();
    }

    private sealed class RawCurrent
    {
        [JsonPropertyName("temperature_2m")] public double Temperature2m { get; set; }
        [JsonPropertyName("apparent_temperature")] public double ApparentTemperature { get; set; }
        [JsonPropertyName("relative_humidity_2m")] public int RelativeHumidity2m { get; set; }
        [JsonPropertyName("precipitation")] public double Precipitation { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double WindSpeed10m { get; set; }
        [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
    }

    private sealed class RawDaily
    {
        [JsonPropertyName("time")] public List<string> Time { get; set; } = [];
        [JsonPropertyName("weather_code")] public List<int> WeatherCode { get; set; } = [];
        [JsonPropertyName("temperature_2m_max")] public List<double> Temperature2mMax { get; set; } = [];
        [JsonPropertyName("temperature_2m_min")] public List<double> Temperature2mMin { get; set; } = [];
        [JsonPropertyName("precipitation_sum")] public List<double> PrecipitationSum { get; set; } = [];
        [JsonPropertyName("wind_speed_10m_max")] public List<double> WindSpeed10mMax { get; set; } = [];
    }
}