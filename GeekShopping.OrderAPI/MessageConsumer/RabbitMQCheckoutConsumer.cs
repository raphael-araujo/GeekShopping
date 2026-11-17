using GeekShopping.OrderAPI.Messages;
using GeekShopping.OrderAPI.Model;
using GeekShopping.OrderAPI.Repository;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace GeekShopping.OrderAPI.MessageConsumer
{
    public class RabbitMQCheckoutConsumer(OrderRepository repository) : BackgroundService
    {
        private readonly OrderRepository _repository = repository;
        private IConnection? _connection;
        private IChannel? _channel;
        private readonly ConnectionFactory factory = new()
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        protected override async Task<Task> ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
            await _channel.QueueDeclareAsync(
                queue: "checkoutqueue", 
                durable: true, 
                exclusive:  false,
                autoDelete: false, 
                arguments: null, 
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                var content = System.Text.Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                CheckoutHeaderVO? checkoutHeader = System.Text.Json.JsonSerializer.Deserialize<CheckoutHeaderVO>(content);
                ProcessOrder(checkoutHeader).GetAwaiter().GetResult();
                await _channel.BasicAckAsync(eventArgs.DeliveryTag, false);
            };

            await _channel.BasicConsumeAsync(
                queue: "checkoutqueue",
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken
            );

            return Task.CompletedTask;
        }

        private async Task ProcessOrder(CheckoutHeaderVO checkoutHeader)
        {
            OrderHeader order = new()
            {
                UserId = checkoutHeader.UserId,
                FirstName = checkoutHeader.FirstName,
                LastName = checkoutHeader.LastName,
                OrderDetails = [],
                CardNumber = checkoutHeader.CardNumber,
                CouponCode = checkoutHeader.CouponCode,
                CVV = checkoutHeader.CVV,
                DiscountAmount = checkoutHeader.DiscountAmount,
                Email = checkoutHeader.Email,
                ExpiryMonthYear = checkoutHeader.ExpiryMonthYear,
                OrderTime = DateTime.Now,
                PurchaseAmount = checkoutHeader.PurchaseAmount,
                PaymentStatus = false,
                Phone = checkoutHeader.Phone,
                PurchaseDate = checkoutHeader.DateTime,
            };

            foreach (var details in checkoutHeader.CartDetails)
            {
                OrderDetail orderDetail = new()
                {
                    ProductId = details.ProductId,
                    ProductName = details.Product.Name,
                    Price = details.Product.Price,
                    Count = details.Count,
                };
                order.CartTotalItems += details.Count;
                order.OrderDetails?.Add(orderDetail);
            }

            await _repository.AddOrder(order);
        }
    }
}
