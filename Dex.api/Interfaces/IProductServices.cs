using Dex.api.Entities;

namespace Dex.api.Interfaces
{
    public interface IProductServices
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(string name, string? description, string? image, List<int> categoryIDs);
        Task UpdateAsync(int id, string name, string? description, string? image, List<int> categoryIDs);
        Task DeleteAsync(int id);
    }
}
