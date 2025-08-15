using MoviesAPI.Data;

namespace MoviesAPI.Services
{
    public interface IWarehouseService
    {
        Task<IEnumerable<Warehouse>> GetAllWarehouses();
        Task<Warehouse?> GetWarehouseByIdAsync(int id);
        Task<Warehouse?> CreateWarehouseAsync(Warehouse warehouse);
        Task UpdateWarehouseAsync(int id, Warehouse warehouse);
        Task DeleteWarehouseAsync(Warehouse warehouse);
    }
}
