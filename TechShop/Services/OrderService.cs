using TechShop.Models;
using TechShop.Repositories;

namespace TechShop.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            return await _uow.Orders.GetUserOrdersAsync(userId);
        }

        public async Task<Order?> GetOrderDetailsAsync(int orderId, int userId)
        {
            return await _uow.Orders.GetOrderWithDetailsAsync(orderId, userId);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _uow.Orders.GetAllAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _uow.Orders.GetByIdAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _uow.SaveChangesAsync();
            }
        }
    }
}