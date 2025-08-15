using MoviesAPI.Data;

namespace MoviesAPI.Services
{
    public interface IInventoryItemService
    {
        Task<IEnumerable<InventoryItem>> GetAllInventories();
        Task<InventoryItem?> GetInventoryItemByIdAsync(int id);
        Task<InventoryItem?> CreateInventoryItemAsync(InventoryItem InventoryItem);
        Task UpdateInventoryItemAsync(int id, InventoryItem InventoryItem);
        Task DeleteInventoryItemAsync(InventoryItem InventoryItem);
    }
}
