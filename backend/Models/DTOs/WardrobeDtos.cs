namespace DressMe.Models.DTOs;

public class AnalyzePhotoResponseDto
{
    public AiClothingAnalysisDto? AiAnalysis { get; set; }
    public ExifMetadataDto Exif { get; set; } = new();
    public bool IsAiFallback { get; set; }
    public string? Message { get; set; }
}

public class CreateClothingItemRequest
{
    public string Type { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Season { get; set; } = "AllSeason";
    public int MinTemp { get; set; }
    public int MaxTemp { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime? PhotoTakenAt { get; set; }
}

public class UpdateClothingItemRequest
{
    public string Type { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Season { get; set; } = "AllSeason";
    public int MinTemp { get; set; }
    public int MaxTemp { get; set; }
}