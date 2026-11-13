using GeekShopping.OrderAPI.Model;
using GeekShopping.OrderAPI.Model.Context;
using Microsoft.EntityFrameworkCore;

namespace GeekShopping.OrderAPI.Repository
{
    public class OrderRepository(DbContextOptions<MySQLContext> context) : IOrderRepository
    {
        private readonly DbContextOptions<MySQLContext> _context = context;

        public async Task<bool> AddOrder(OrderHeader orderHeader)
        {
            if (orderHeader == null)
                return false;

            await using var _db = new MySQLContext(_context);
            _db.Headers.Add(orderHeader);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task UpdateOrderPaymentStatus(long orderHeaderId, bool status)
        {
            await using var _db = new MySQLContext(_context);
            var orderHeader = await _db.Headers.FirstOrDefaultAsync(o => o.Id == orderHeaderId);
            if (orderHeader != null)
            {
                orderHeader.PaymentStatus = status;
                await _db.SaveChangesAsync();
            }


        }
    }
}
