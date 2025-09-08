using Dex.api.Data;
using Dex.api.Entities;
using Dex.api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dex.api.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;


        public CategoryRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Category
            .AsNoTracking()
            .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Category.FindAsync(id);
        }

        public async Task<Category> AddAsync(Category category)
        {
            _context.Category.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
    }
}
