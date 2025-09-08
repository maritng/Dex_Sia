using Dex.api.Data;
using Dex.api.Entities;
using Dex.api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dex.api.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Product.Include(p => p.Categories).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Product.Include(p => p.Categories)
                                          .FirstOrDefaultAsync(p => p.ProductID == id);
        }

        public async Task<Product> AddAsync(Product product)
        {
            _context.Product.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task UpdateAsync(Product product)
        {
           
            var existingProduct = await _context.Product
            .Include(p => p.Categories)
            .FirstOrDefaultAsync(p => p.ProductID == product.ProductID);

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Image = product.Image;

            existingProduct.Categories.Clear(); // quita todas
            foreach (var category in product.Categories)
            {
                // Adjuntar categoría existente para que EF no intente insertarla
                var existingCategory = await _context.Category.FindAsync(category.CategoryID);
                if (existingCategory != null)
                {
                    existingProduct.Categories.Add(existingCategory);
                }
            }

            await _context.SaveChangesAsync();
            
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Product.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}

