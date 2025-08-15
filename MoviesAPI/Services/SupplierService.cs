using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;
using System.Diagnostics;

namespace MoviesAPI.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly InventoryManagementDbContext _context;
        public SupplierService(InventoryManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliers()
        {
            return await _context.Suppliers.ToListAsync();
        }

        public async Task<Supplier?> GetSupplierById(int id)
        {
            return await _context.Suppliers.Include(x => x.SupplierId).FirstOrDefaultAsync(x => x.SupplierId == id);
        }

        public async Task<Supplier?> CreateSupplierAsync(Supplier supplier)
        {
            if (supplier == null)
            {
                return null;
            }
            Debug.Print(supplier.ToString());
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task UpdateSupplierAsync(int id, Supplier supplier)
        {
            if (id != supplier.SupplierId)
            {
                throw new ArgumentException("Supplier ID mismatch");
            }
            _context.Suppliers.Update(supplier);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSupplierAsync(Supplier supplier)
        {
            if (supplier == null)
            {
                throw new ArgumentNullException(nameof(supplier), "Supplier cannot be null");
            }
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
        }

        public Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
