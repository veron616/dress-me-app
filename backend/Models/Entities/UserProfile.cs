using Google.Cloud.Firestore;

namespace DressMe.Models.Entities;

[FirestoreData]
public class UserProfile
{
    [FirestoreDocumentId]
    public string UserId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string? FcmToken { get; set; }

    [FirestoreProperty]
    public double Latitude { get; set; } = 57.63;

    [FirestoreProperty]
    public double Longitude { get; set; } = 39.87;

    [FirestoreProperty]
    public bool MorningNotificationsEnabled { get; set; } = true;

    [FirestoreProperty]
    public bool SeasonAlertsEnabled { get; set; } = true;

    [FirestoreProperty]
    public bool WeeklyRemindersEnabled { get; set; } = true;

    [FirestoreProperty]
    public string? LastNotifiedDate { get; set; }
}