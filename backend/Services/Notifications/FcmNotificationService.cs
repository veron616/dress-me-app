using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Cloud.Firestore;

namespace DressMe.Services.Notifications;

public class FcmNotificationService(
    FirestoreDb db,
    ILogger<FcmNotificationService> logger) : INotificationService
{
    private const string UsersCollection = "users";
    private const string NotificationsCollection = "notifications";

    public async Task RegisterDeviceAsync(
        string userId,
        RegisterDeviceRequest request,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(UsersCollection).Document(userId);
        var snapshot = await docRef.GetSnapshotAsync(ct);

        if (!snapshot.Exists)
        {
            var profile = new UserProfile
            {
                UserId = userId,
                FcmToken = request.FcmToken,
                Latitude = request.Latitude ?? 57.63,
                Longitude = request.Longitude ?? 39.87
            };
            await docRef.SetAsync(profile, cancellationToken: ct);
            return;
        }

        var updates = new Dictionary<string, object>
        {
            { nameof(UserProfile.FcmToken), request.FcmToken }
        };

        if (request.Latitude.HasValue)
            updates[nameof(UserProfile.Latitude)] = request.Latitude.Value;

        if (request.Longitude.HasValue)
            updates[nameof(UserProfile.Longitude)] = request.Longitude.Value;

        await docRef.UpdateAsync(updates, cancellationToken: ct);
    }

    public async Task UpdateSettingsAsync(
        string userId,
        UpdateNotificationSettingsRequest request,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(UsersCollection).Document(userId);
        var updates = new Dictionary<string, object>
        {
            { nameof(UserProfile.UserId), userId },
            { nameof(UserProfile.MorningNotificationsEnabled), request.MorningNotificationsEnabled },
            { nameof(UserProfile.SeasonAlertsEnabled), request.SeasonAlertsEnabled },
            { nameof(UserProfile.WeeklyRemindersEnabled), request.WeeklyRemindersEnabled }
        };

        await docRef.SetAsync(updates, SetOptions.MergeAll, ct);
    }

    public async Task<List<UserProfile>> GetAllSubscribersAsync(CancellationToken ct = default)
    {
        var snapshot = await db.Collection(UsersCollection).GetSnapshotAsync(ct);
        return snapshot.Documents
            .Select(d => d.ConvertTo<UserProfile>())
            .ToList();
    }

    public async Task<bool> SendPushAsync(
        UserProfile user,
        string type,
        string title,
        string body,
        CancellationToken ct = default)
    {
        bool isSuccess = false;

        if (!string.IsNullOrWhiteSpace(user.FcmToken) && FirebaseApp.DefaultInstance is not null)
        {
            try
            {
                var message = new Message
                {
                    Token = user.FcmToken,
                    Notification = new Notification
                    {
                        Title = title,
                        Body = body
                    },
                    Data = new Dictionary<string, string>
                    {
                        { "type", type }
                    }
                };

                await FirebaseMessaging.DefaultInstance.SendAsync(message, ct);
                isSuccess = true;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Не удалось отправить FCM-уведомление пользователю {UserId}", user.UserId);
            }
        }
        else
        {
            logger.LogInformation("FCM-токен отсутствует или FirebaseApp не инициализирован. Уведомление [{Type}] сохранено в историю.", type);
        }

        // Фиксируем уведомление в коллекции notifications в Firestore
        var logDoc = db.Collection(NotificationsCollection).Document();
        var record = new NotificationRecord
        {
            Id = logDoc.Id,
            UserId = user.UserId,
            Type = type,
            Title = title,
            Body = body,
            SentAt = DateTime.UtcNow,
            IsSuccess = isSuccess
        };

        await logDoc.SetAsync(record, cancellationToken: ct);
        return isSuccess;
    }

    public async Task MarkUserNotifiedTodayAsync(string userId, string dateStr, CancellationToken ct = default)
    {
        var docRef = db.Collection(UsersCollection).Document(userId);
        await docRef.SetAsync(new Dictionary<string, object>
        {
            { nameof(UserProfile.LastNotifiedDate), dateStr }
        }, SetOptions.MergeAll, ct);
    }
}