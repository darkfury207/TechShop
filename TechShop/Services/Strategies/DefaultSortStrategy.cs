using TechShop.Models;

namespace TechShop.Services.Strategies
{
    public class DefaultSortStrategy : IProductSortStrategy
    {
        public IEnumerable<Product> Sort(IEnumerable<Product> products)
        {
            return products.OrderByDescending(p => p.Id);
        }
    }
}