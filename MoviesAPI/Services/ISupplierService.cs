using MoviesAPI.Data;

namespace MoviesAPI.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllSuppliers();
        Task<Supplier?> GetSupplierByIdAsync(int id);
        Task<Supplier?> CreateSupplierAsync(Supplier supplier);
        Task UpdateSupplierAsync(int id, Supplier supplier);
        Task DeleteSupplierAsync(Supplier supplier);
    }
}
