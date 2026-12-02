using TechShop.Models;

namespace TechShop.Services.Strategies
{
    public class PriceAscendingStrategy : IProductSortStrategy
    {
        public IEnumerable<Product> Sort(IEnumerable<Product> products)
        {
            return products.OrderBy(p => p.Variants.Min(v => v.Price));
        }
    }
}