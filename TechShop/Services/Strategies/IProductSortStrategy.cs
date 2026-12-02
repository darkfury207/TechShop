using TechShop.Models;

namespace TechShop.Services.Strategies
{
    public interface IProductSortStrategy
    {
        IEnumerable<Product> Sort(IEnumerable<Product> products);
    }
}