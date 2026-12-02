using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;

namespace TechShop.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        public CartRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<CartItem>> GetUserCartAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.ProductVariant).ThenInclude(v => v.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<CartItem?> GetCartItemAsync(int userId, int productVariantId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductVariantId == productVariantId);
        }

        public async Task AddAsync(CartItem item) => await _context.CartItems.AddAsync(item);
        public void Remove(CartItem item) => _context.CartItems.Remove(item);
        public void RemoveRange(IEnumerable<CartItem> items) => _context.CartItems.RemoveRange(items);
        public async Task<CartItem?> GetByIdAsync(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }
    }
}