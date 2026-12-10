using GeekShopping.OrderAPI.Messages;
using GeekShopping.OrderAPI.Model;
using GeekShopping.OrderAPI.RabbitMQSender;
using GeekShopping.OrderAPI.Repository;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.OrderAPI.MessageConsumer
{
    public class RabbitMQCheckoutConsumer(OrderRepository repository, IRabbitMQMessageSender rabbitMQMessageSender, ILogger<RabbitMQCheckoutConsumer> logger) : BackgroundService
    {
        private readonly OrderRepository _repository = repository;
        private readonly ILogger<RabbitMQCheckoutConsumer> _logger = logger;
        private IConnection? _connection;
        private IChannel? _channel;
        private readonly IRabbitMQMessageSender _rabbitMQMessageSender = rabbitMQMessageSender;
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
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                var content = System.Text.Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                CheckoutHeaderVO? checkoutHeader = System.Text.Json.JsonSerializer.Deserialize<CheckoutHeaderVO>(content);

                if (checkoutHeader == null)
                {
                    _logger.LogWarning("Received an empty checkout message; rejecting it.");
                    await _channel.BasicNackAsync(eventArgs.DeliveryTag, false, false);
                    return;
                }

                try
                {
                    await ProcessOrder(checkoutHeader);
                }
                catch (ValidationException ex)
                {
                    _logger.LogWarning(ex, "Received an invalid checkout message; rejecting it.");
                    await _channel.BasicNackAsync(eventArgs.DeliveryTag, false, false);
                    return;
                }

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
            Validator.ValidateObject(checkoutHeader, new ValidationContext(checkoutHeader), validateAllProperties: true);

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

            PaymentVO payment = new()
            {
                Name = $"{order.FirstName} {order.LastName}",
                CardNumber = order.CardNumber,
                CVV = order.CVV,
                ExpiryMonthYear = order.ExpiryMonthYear,
                OrderId = order.Id,
                PurchaseAmount = order.PurchaseAmount,
                Email = order.Email
            };
            try
            {
                await _rabbitMQMessageSender.SendMessageAsync(payment, "orderpaymentprocessqueue");
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception("Could not send message to RabbitMQ", ex);
            }
        }
    }
}
