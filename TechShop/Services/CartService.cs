using TechShop.Models;
using TechShop.Repositories;

namespace TechShop.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _uow;

        public CartService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<CartItem>> GetCartAsync(int userId)
        {
            return await _uow.Cart.GetUserCartAsync(userId);
        }

        public async Task<int> GetCartCountAsync(int userId)
        {
            var cart = await _uow.Cart.GetUserCartAsync(userId);
            return cart.Sum(c => c.Quantity);
        }

        public async Task<bool> AddToCartAsync(int userId, int productVariantId)
        {
            var variant = await _uow.Products.GetVariantByIdAsync(productVariantId);
            if (variant == null) return false;

            var cartItem = await _uow.Cart.GetCartItemAsync(userId, productVariantId);
            int currentQty = cartItem?.Quantity ?? 0;

            if (variant.StockQuantity <= currentQty) return false;

            if (cartItem != null) cartItem.Quantity++;
            else await _uow.Cart.AddAsync(new CartItem { UserId = userId, ProductVariantId = productVariantId, Quantity = 1 });

            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            var item = await _uow.Cart.GetByIdAsync(cartItemId);
            if (item != null)
            {
                _uow.Cart.Remove(item);
                await _uow.SaveChangesAsync();
            }
        }

        public async Task<bool> CheckoutAsync(int userId)
        {
            var cartItems = await _uow.Cart.GetUserCartAsync(userId);
            if (!cartItems.Any()) return false;

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = cartItems.Sum(c => c.Quantity * c.ProductVariant.Price)
            };

            await _uow.Orders.AddOrderAsync(order);
            await _uow.SaveChangesAsync();

            foreach (var item in cartItems)
            {
                await _uow.Orders.AddOrderItemAsync(new OrderItem
                {
                    OrderId = order.Id,
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.ProductVariant.Price
                });

                var variant = await _uow.Products.GetVariantByIdAsync(item.ProductVariantId);
                if (variant != null) variant.StockQuantity -= item.Quantity;
            }

            _uow.Cart.RemoveRange(cartItems);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}