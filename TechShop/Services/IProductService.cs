using TechShop.Models;

namespace TechShop.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetCatalogAsync(string? sortOrder, decimal? minPrice, decimal? maxPrice);
        Task<IEnumerable<Product>> GetCategoryProductsAsync(int categoryId);
        Task<Product?> GetProductDetailsAsync(int id);
        Task<bool> CreateProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);
    }
}