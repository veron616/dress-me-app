namespace DressMe.Models.DTOs;

public class AiClothingAnalysisDto
{
    public string Type { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public int MinTemp { get; set; }
    public int MaxTemp { get; set; }
}