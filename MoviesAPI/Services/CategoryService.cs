using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;

namespace MoviesAPI.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly InventoryManagementDbContext _context;

        public CategoryService(InventoryManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.Include(x => x.CategoryId).FirstOrDefaultAsync();
        }
        public async Task<Category?> CreateCategoryAsync(Category category)
        {
            if(category == null)
            {
                return null;
            }
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task UpdateCategoryAsync(int id, Category category)
        {
            if (id != category.CategoryId)
            {
                throw new ArgumentException("Category ID mismatch");
            }
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Catgeory cannot be null");
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
