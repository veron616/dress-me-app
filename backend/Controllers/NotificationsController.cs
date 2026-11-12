using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DressMe.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace DressMe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController(
    INotificationService notificationService,
    IOutfitService outfitService) : ControllerBase
{
    private string GetUserId() => User.GetFirebaseUserId();

    [HttpPost("register")]
    public async Task<IActionResult> RegisterDevice(
        [FromBody] RegisterDeviceRequest request,
        CancellationToken ct = default)
    {
        await notificationService.RegisterDeviceAsync(GetUserId(), request, ct);
        return Ok(new { message = "Устройство и геопозиция сохранены." });
    }

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings(
        [FromBody] UpdateNotificationSettingsRequest request,
        CancellationToken ct = default)
    {
        await notificationService.UpdateSettingsAsync(GetUserId(), request, ct);
        return NoContent();
    }

    [HttpPost("test-morning")]
    public async Task<IActionResult> TriggerTestMorningPush(
        [FromQuery] double lat = 57.63,
        [FromQuery] double lon = 39.87,
        CancellationToken ct = default)
    {
        var userId = GetUserId();
        var outfit = await outfitService.GetTodayOutfitAsync(userId, lat, lon, ct);
        var subscribers = await notificationService.GetAllSubscribersAsync(ct);
        var user = subscribers.FirstOrDefault(u => u.UserId == userId)
                   ?? new UserProfile { UserId = userId, Latitude = lat, Longitude = lon };

        string body = outfit.Items.Count > 0
            ? string.Join(", ", outfit.Items.Select(i => i.Type))
            : "Добавьте вещи в гардероб для персональной подборки.";

        bool sentToDevice = await notificationService.SendPushAsync(
            user,
            type: "MorningOutfit",
            title: $"Образ на сегодня ({outfit.TargetTemperature:+0;-0;0}°C)",
            body: body,
            ct: ct);

        return Ok(new
        {
            sentToFcmDevice = sentToDevice,
            savedToHistory = true,
            previewTitle = $"Образ на сегодня ({outfit.TargetTemperature:+0;-0;0}°C)",
            previewBody = body
        });
    }
}