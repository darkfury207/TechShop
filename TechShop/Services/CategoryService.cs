using TechShop.Models;
using TechShop.Repositories;

namespace TechShop.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> CreateCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name)) return false;

            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            _repository.Update(category);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null) return false;

            _repository.Delete(category);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}