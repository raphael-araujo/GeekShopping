using GeekShopping.PaymentAPI.Messages;
using GeekShopping.PaymentAPI.RabbitMQSender;
using GeekShopping.PaymentProcessor;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace GeekShopping.PaymentAPI.MessageConsumer
{
    public class RabbitMQPaymentConsumer(IProcessPayment processPayment, IRabbitMQMessageSender rabbitMQMessageSender) : BackgroundService
    {
        private IConnection? _connection;
        private IChannel? _channel;
        private readonly IRabbitMQMessageSender? _rabbitMQMessageSender = rabbitMQMessageSender;
        private readonly IProcessPayment _processPayment = processPayment;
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
                queue: "orderpaymentprocessqueue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                var content = System.Text.Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                PaymentMessage? paymentMessage = System.Text.Json.JsonSerializer.Deserialize<PaymentMessage>(content);
                ProcessPayment(paymentMessage).GetAwaiter().GetResult();
                await _channel.BasicAckAsync(eventArgs.DeliveryTag, false);
            };

            await _channel.BasicConsumeAsync(
                queue: "orderpaymentprocessqueue",
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken
            );

            return Task.CompletedTask;
        }

        private async Task ProcessPayment(PaymentMessage paymentMessage)
        {
            var result = _processPayment.PaymentProcessor();

            UpdatePaymentResultMessage paymentResult = new()
            {
                Status = result,
                OrderId = paymentMessage.OrderId,
                Email = paymentMessage.Email
            };

            try
            {
                await _rabbitMQMessageSender.SendMessageAsync(paymentResult, "orderpaymentresultqueue");
            }
            catch (Exception ex)    
            {
                // Log the exception or handle it as needed
                throw new Exception("Could not send message to RabbitMQ", ex);
            }
        }
    }
}
