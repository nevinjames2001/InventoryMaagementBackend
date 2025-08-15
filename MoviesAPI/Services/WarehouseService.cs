using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;
using System.Diagnostics;

namespace MoviesAPI.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly InventoryManagementDbContext _context;

        public WarehouseService(InventoryManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Warehouse>> GetAllWarehouses()
        {
            return await _context.Warehouses.ToListAsync();
        }


        public async Task<Warehouse?> GetWarehouseByIdAsync(int id)
        {
            return await _context.Warehouses.FindAsync(id);
        }

        public async Task<Warehouse?> CreateWarehouseAsync(Warehouse warehouse)
        {
            if (warehouse == null)
            {
                return null;
            }
            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();
            Debug.WriteLine("This is a debug message.");
            Debug.WriteLine(warehouse);
            return warehouse;
        }

        public async Task UpdateWarehouseAsync(int id, Warehouse warehouse)
        {
            if (id != warehouse.WarehouseId)
            {
                throw new ArgumentException("Warehouse ID mismatch");
            }
            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWarehouseAsync(Warehouse warehouse)
        {
            if (warehouse == null)
            {
                throw new ArgumentNullException(nameof(warehouse), "Warehouse cannot be null");
            }
            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();
        }
    }
}
