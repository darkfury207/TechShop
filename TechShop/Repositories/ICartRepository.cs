using TechShop.Models;

namespace TechShop.Repositories
{
    public interface ICartRepository
    {
        Task<IEnumerable<CartItem>> GetUserCartAsync(int userId);
        Task<CartItem?> GetCartItemAsync(int userId, int productVariantId);
        Task AddAsync(CartItem item);
        Task<CartItem?> GetByIdAsync(int id);   
        void Remove(CartItem item);
        void RemoveRange(IEnumerable<CartItem> items);
    }
}