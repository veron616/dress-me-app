using DressMe.Models.DTOs;
using DressMe.Models.Entities;

namespace DressMe.Services.Interfaces;

public interface IWardrobeService
{
    Task<List<ClothingItem>> GetItemsAsync(string userId, string? season = null, bool includeDeleted = false, CancellationToken ct = default);
    Task<ClothingItem> AddItemAsync(string userId, CreateClothingItemRequest request, CancellationToken ct = default);
    Task<bool> UpdateItemAsync(string userId, string itemId, UpdateClothingItemRequest request, CancellationToken ct = default);
    Task<bool> SoftDeleteItemAsync(string userId, string itemId, CancellationToken ct = default);
    Task<(bool Success, string? Error)> RestoreItemAsync(string userId, string itemId, CancellationToken ct = default);
}