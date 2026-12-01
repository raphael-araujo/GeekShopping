using GeekShopping.Email.Messages;
using GeekShopping.Email.Model;
using GeekShopping.Email.Model.Context;
using Microsoft.EntityFrameworkCore;

namespace GeekShopping.Email.Repository
{
    public class EmailRepository(DbContextOptions<MySQLContext> context) : IEmailRepository
    {
        private readonly DbContextOptions<MySQLContext> _context = context;

        public async Task LogEmail(UpdatePaymentResultMessage message)
        {
            var emailLog = new EmailLog
            {
                Email = message.Email,
                SendDate = DateTime.Now,
                Log = $"Order {message.OrderId} has been created successfully!",
            };
            await using var _db = new MySQLContext(_context);
            _db.Emails.Add(emailLog);
            await _db.SaveChangesAsync();
        }
    }
}
