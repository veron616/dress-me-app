using DressMe.Models.DTOs;
using DressMe.Models.Entities;
using DressMe.Services.Interfaces;
using Google.Cloud.Firestore;

namespace DressMe.Services.Wardrobe;

public class FirestoreWardrobeService(FirestoreDb db) : IWardrobeService
{
    private const string CollectionName = "clothing_items";

    public async Task<List<ClothingItem>> GetItemsAsync(
        string userId,
        string? season = null,
        bool includeDeleted = false,
        CancellationToken ct = default)
    {
        Query query = db.Collection(CollectionName)
            .WhereEqualTo(nameof(ClothingItem.UserId), userId);

        if (!includeDeleted)
        {
            query = query.WhereEqualTo(nameof(ClothingItem.IsDeleted), false);
        }

        if (!string.IsNullOrWhiteSpace(season))
        {
            query = query.WhereEqualTo(nameof(ClothingItem.Season), season);
        }

        var snapshot = await query.GetSnapshotAsync(ct);
        return snapshot.Documents
            .Select(d => d.ConvertTo<ClothingItem>())
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
    }

    public async Task<ClothingItem> AddItemAsync(
        string userId,
        CreateClothingItemRequest request,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(CollectionName).Document();

        var item = new ClothingItem
        {
            Id = docRef.Id,
            UserId = userId,
            Type = request.Type,
            Color = request.Color,
            Season = request.Season,
            MinTemp = request.MinTemp,
            MaxTemp = request.MaxTemp,
            ImageUrl = request.ImageUrl,
            PhotoTakenAt = request.PhotoTakenAt.HasValue
                ? DateTime.SpecifyKind(request.PhotoTakenAt.Value, DateTimeKind.Utc)
                : null,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            DeletedAt = null
        };

        await docRef.SetAsync(item, cancellationToken: ct);
        return item;
    }

    public async Task<bool> UpdateItemAsync(
        string userId,
        string itemId,
        UpdateClothingItemRequest request,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(CollectionName).Document(itemId);
        var snapshot = await docRef.GetSnapshotAsync(ct);

        if (!snapshot.Exists) return false;
        var existing = snapshot.ConvertTo<ClothingItem>();
        if (existing.UserId != userId) return false;

        var updates = new Dictionary<string, object>
        {
            { nameof(ClothingItem.Type), request.Type },
            { nameof(ClothingItem.Color), request.Color },
            { nameof(ClothingItem.Season), request.Season },
            { nameof(ClothingItem.MinTemp), request.MinTemp },
            { nameof(ClothingItem.MaxTemp), request.MaxTemp }
        };

        await docRef.UpdateAsync(updates, cancellationToken: ct);
        return true;
    }

    public async Task<bool> SoftDeleteItemAsync(
        string userId,
        string itemId,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(CollectionName).Document(itemId);
        var snapshot = await docRef.GetSnapshotAsync(ct);

        if (!snapshot.Exists) return false;
        var existing = snapshot.ConvertTo<ClothingItem>();
        if (existing.UserId != userId) return false;

        await docRef.UpdateAsync(new Dictionary<string, object>
        {
            { nameof(ClothingItem.IsDeleted), true },
            { nameof(ClothingItem.DeletedAt), DateTime.UtcNow }
        }, cancellationToken: ct);

        return true;
    }

    public async Task<(bool Success, string? Error)> RestoreItemAsync(
        string userId,
        string itemId,
        CancellationToken ct = default)
    {
        var docRef = db.Collection(CollectionName).Document(itemId);
        var snapshot = await docRef.GetSnapshotAsync(ct);

        if (!snapshot.Exists) return (false, "Вещь не найдена.");
        var existing = snapshot.ConvertTo<ClothingItem>();
        if (existing.UserId != userId) return (false, "Нет доступа к записи.");
        if (!existing.IsDeleted) return (true, null);

        if (existing.DeletedAt.HasValue && (DateTime.UtcNow - existing.DeletedAt.Value).TotalDays > 30)
        {
            return (false, "Срок восстановления (30 дней) истёк.");
        }

        await docRef.UpdateAsync(new Dictionary<string, object>
        {
            { nameof(ClothingItem.IsDeleted), false },
            { nameof(ClothingItem.DeletedAt), FieldValue.Delete }
        }, cancellationToken: ct);

        return (true, null);
    }
}