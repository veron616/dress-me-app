namespace DressMe.Models.DTOs;

public class WeatherResponseDto
{
    public CurrentWeatherDto Current { get; set; } = new();
    public List<DailyForecastDto> Daily { get; set; } = [];
    public bool IsFromCache { get; set; }
}

public class CurrentWeatherDto
{
    public double Temperature { get; set; }
    public double ApparentTemperature { get; set; }
    public int Humidity { get; set; }
    public double Precipitation { get; set; }
    public double WindSpeed { get; set; }
    public int WeatherCode { get; set; }
    public string Condition { get; set; } = string.Empty;
}

public class DailyForecastDto
{
    public string Date { get; set; } = string.Empty;
    public double TempMin { get; set; }
    public double TempMax { get; set; }
    public double PrecipitationSum { get; set; }
    public double WindSpeedMax { get; set; }
    public int WeatherCode { get; set; }
    public string Condition { get; set; } = string.Empty;
}