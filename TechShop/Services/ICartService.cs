using TechShop.Models;
namespace TechShop.Services
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCartAsync(int userId);
        Task<int> GetCartCountAsync(int userId);
        Task<bool> AddToCartAsync(int userId, int productVariantId);
        Task RemoveFromCartAsync(int cartItemId);
        Task<bool> CheckoutAsync(int userId);
    }
}