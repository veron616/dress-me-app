using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DressMe.Infrastructure;
using Microsoft.AspNetCore.Authorization;


namespace DressMe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WardrobeController(
    IWardrobeService wardrobeService,
    IAiVisionService aiVisionService,
    IExifService exifService) : ControllerBase
{
    private string GetUserId() => User.GetFirebaseUserId();

    [HttpPost("analyze")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<AnalyzePhotoResponseDto>> AnalyzePhoto(
        IFormFile file,
        CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Файл изображения не передан.");

        await using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);

        var exif = exifService.ExtractMetadata(ms);
        var imageBytes = ms.ToArray();
        var mimeType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/jpeg" : file.ContentType;

        try
        {
            var aiResult = await aiVisionService.AnalyzeClothingAsync(imageBytes, mimeType, ct);
            return Ok(new AnalyzePhotoResponseDto
            {
                AiAnalysis = aiResult,
                Exif = exif,
                IsAiFallback = aiResult is null,
                Message = aiResult is null ? "Не удалось распознать вещь автоматически. Заполните поля вручную." : null
            });
        }
        catch
        {
            return Ok(new AnalyzePhotoResponseDto
            {
                AiAnalysis = null,
                Exif = exif,
                IsAiFallback = true,
                Message = "Сервис AI временно недоступен. Доступен ручной ввод характеристик."
            });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ClothingItem>>> GetWardrobe(
        [FromQuery] string? season = null,
        [FromQuery] bool includeDeleted = false,
        CancellationToken ct = default)
    {
        var items = await wardrobeService.GetItemsAsync(GetUserId(), season, includeDeleted, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<ClothingItem>> AddItem(
        [FromBody] CreateClothingItemRequest request,
        CancellationToken ct = default)
    {
        var created = await wardrobeService.AddItemAsync(GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetWardrobe), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateItem(
        string id,
        [FromBody] UpdateClothingItemRequest request,
        CancellationToken ct = default)
    {
        var updated = await wardrobeService.UpdateItemAsync(GetUserId(), id, request, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(string id, CancellationToken ct = default)
    {
        var deleted = await wardrobeService.SoftDeleteItemAsync(GetUserId(), id, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> RestoreItem(string id, CancellationToken ct = default)
    {
        var (success, error) = await wardrobeService.RestoreItemAsync(GetUserId(), id, ct);
        return success ? NoContent() : BadRequest(new { error });
    }
}