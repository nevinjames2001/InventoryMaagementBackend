using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;

namespace MoviesAPI.Services
{
    public class InventoryItemItemService : IInventoryItemService
    {
        private readonly InventoryManagementDbContext _context;
        public InventoryItemItemService(InventoryManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InventoryItem>> GetAllInventories()
        {
            return await _context.InventoryItems.Include(x => x.ItemId).ToListAsync();
        }

        public async Task<InventoryItem?> GetInventoryItemByIdAsync(int id)
        {
            return await _context.InventoryItems.Include(x => x.ItemId).FirstOrDefaultAsync(x => x.ItemId == id);
        }

        public async Task<InventoryItem?> CreateInventoryItemAsync(InventoryItem InventoryItem)
        {
            if (InventoryItem == null)
            {
                return null;
            }
            _context.InventoryItems.Add(InventoryItem);
            await _context.SaveChangesAsync();
            return InventoryItem;
        }

        public async Task UpdateInventoryItemAsync(int id, InventoryItem InventoryItem)
        {
            if (id != InventoryItem.ItemId)
            {
                throw new ArgumentException("InventoryItem ID mismatch");
            }
            _context.InventoryItems.Update(InventoryItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteInventoryItemAsync(InventoryItem InventoryItem)
        {
            if (InventoryItem == null)
            {
                throw new ArgumentNullException(nameof(InventoryItem), "InventoryItem cannot be null");
            }
            _context.InventoryItems.Remove(InventoryItem);
            await _context.SaveChangesAsync();
        }
    }
}
