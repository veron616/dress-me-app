using Google.Cloud.Firestore;

namespace DressMe.Models.Entities;

[FirestoreData]
public class NotificationRecord
{
    [FirestoreDocumentId]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string UserId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Type { get; set; } = string.Empty; // MorningOutfit, SeasonChange, WeeklyCalendar

    [FirestoreProperty]
    public string Title { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Body { get; set; } = string.Empty;

    [FirestoreProperty]
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    [FirestoreProperty]
    public bool IsSuccess { get; set; }
}