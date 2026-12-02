using TechShop.Models;

namespace TechShop.Repositories
{
    public interface IProductRepository
    {

        Task<IEnumerable<Product>> GetAllWithDetailsAsync();

        Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);

        Task<Product?> GetByIdWithDetailsAsync(int id);

        Task<ProductVariant?> GetVariantByIdAsync(int id);


        Task<IEnumerable<Product>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice);

        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        void Update(Product product);
        void Delete(Product product);

        Task SaveChangesAsync();
    }
}