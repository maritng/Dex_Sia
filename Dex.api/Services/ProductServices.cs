using Dex.api.Entities;
using Dex.api.Interfaces;

namespace Dex.api.Services
{
    public class ProductServices: IProductServices  
    {
        private readonly IProductRepository _repo;
        private readonly ICategoryRepository _catRepo;

        public ProductServices(IProductRepository repo, ICategoryRepository catRepo)
        {
            _repo = repo;
            _catRepo = catRepo;
        }

        public Task<IEnumerable<Product>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task<Product> CreateAsync(string name, string? description, string? image, List<int> categoryIDs)
        {
            var categories = new List<Category>();
            foreach (var id in categoryIDs)
            {
                var cat = await _catRepo.GetByIdAsync(id);
                if (cat != null) categories.Add(cat);
            }

            var product = new Product
            {
                Name = name,
                Description = description,
                Image = image,
                Categories = categories
            };

            return await _repo.AddAsync(product);
        }

        public async Task UpdateAsync(int id, string name, string? description, string? image, List<int> categoryIDs)
        {
            
            var product = new Product
            {
                ProductID = id,
                Name = name,
                Description = description,
                Image = image
            };

            product.Categories.Clear();
            foreach (var catId in categoryIDs)
            {
                var cat = await _catRepo.GetByIdAsync(catId);
                if (cat != null) product.Categories.Add(cat);
            }

            await _repo.UpdateAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Producto no encontrado");
            await _repo.DeleteAsync(product);
        }
    }
}
