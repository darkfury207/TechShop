using TechShop.Models;
using TechShop.Repositories;
using TechShop.Services.Strategies;

namespace TechShop.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        private readonly IProductSortStrategy _priceAscStrategy;
        private readonly IProductSortStrategy _priceDescStrategy;
        private readonly IProductSortStrategy _defaultStrategy;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
            _priceAscStrategy = new PriceAscendingStrategy();
            _priceDescStrategy = new PriceDescendingStrategy();
            _defaultStrategy = new DefaultSortStrategy();
        }

        public async Task<IEnumerable<Product>> GetCatalogAsync(string? sortOrder, decimal? minPrice, decimal? maxPrice)
        {
            var products = await _repository.GetFilteredAsync(minPrice, maxPrice);

            return sortOrder switch
            {
                "price_asc" => _priceAscStrategy.Sort(products),
                "price_desc" => _priceDescStrategy.Sort(products),
                _ => _defaultStrategy.Sort(products)
            };
        }

        public async Task<IEnumerable<Product>> GetCategoryProductsAsync(int categoryId)
        {
            return await _repository.GetByCategoryIdAsync(categoryId);
        }

        public async Task<Product?> GetProductDetailsAsync(int id)
        {
            return await _repository.GetByIdWithDetailsAsync(id);
        }

        public async Task<bool> CreateProductAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name)) return false;

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            _repository.Update(product);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return false;

            _repository.Delete(product);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}