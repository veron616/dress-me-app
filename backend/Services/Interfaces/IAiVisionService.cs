using DressMe.Models.DTOs;

namespace DressMe.Services.Interfaces;

public interface IAiVisionService
{
    Task<AiClothingAnalysisDto?> AnalyzeClothingAsync(
        byte[] imageBytes,
        string mimeType,
        CancellationToken ct = default);
}