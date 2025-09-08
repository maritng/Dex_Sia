using Dex.api.Entities;
using Dex.api.Interfaces;

namespace Dex.api.Services
{
    public class CategoryServices:ICategoryServices
    {
        private readonly ICategoryRepository _repository;


        public CategoryServices(ICategoryRepository repository)
        {
            _repository = repository;
        }


        public Task<IEnumerable<Category>> GetAllAsync()
        => _repository.GetAllAsync();


        public Task<Category?> GetByIdAsync(int id)
        => _repository.GetByIdAsync(id);

    }
}
