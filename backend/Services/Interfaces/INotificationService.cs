using DressMe.Models.DTOs;
using DressMe.Models.Entities;

namespace DressMe.Services.Interfaces;

public interface INotificationService
{
    Task RegisterDeviceAsync(string userId, RegisterDeviceRequest request, CancellationToken ct = default);
    Task UpdateSettingsAsync(string userId, UpdateNotificationSettingsRequest request, CancellationToken ct = default);
    Task<List<UserProfile>> GetAllSubscribersAsync(CancellationToken ct = default);
    Task<bool> SendPushAsync(UserProfile user, string type, string title, string body, CancellationToken ct = default);
    Task MarkUserNotifiedTodayAsync(string userId, string dateStr, CancellationToken ct = default);
}