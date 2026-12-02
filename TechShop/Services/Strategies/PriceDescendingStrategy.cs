using TechShop.Models;

namespace TechShop.Services.Strategies
{
    public class PriceDescendingStrategy : IProductSortStrategy
    {
        public IEnumerable<Product> Sort(IEnumerable<Product> products)
        {
            return products.OrderByDescending(p => p.Variants.Min(v => v.Price));
        }
    }
}