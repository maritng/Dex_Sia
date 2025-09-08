using Dex.api.Entities;
using Dex.api.Services;

namespace Dex.api.Interfaces
{
    public interface ICategoryRepository 
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> AddAsync(Category category);
    }
}
