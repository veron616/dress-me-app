using Google.Cloud.Firestore;

namespace DressMe.Models.Entities;

[FirestoreData]
public class ClothingItem
{
    [FirestoreDocumentId]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string UserId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Type { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Color { get; set; } = string.Empty;

    [FirestoreProperty]
    public string Season { get; set; } = "AllSeason";

    [FirestoreProperty]
    public int MinTemp { get; set; }

    [FirestoreProperty]
    public int MaxTemp { get; set; }

    [FirestoreProperty]
    public string ImageUrl { get; set; } = string.Empty;

    [FirestoreProperty]
    public DateTime? PhotoTakenAt { get; set; }

    [FirestoreProperty]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [FirestoreProperty]
    public bool IsDeleted { get; set; }

    [FirestoreProperty]
    public DateTime? DeletedAt { get; set; }
}