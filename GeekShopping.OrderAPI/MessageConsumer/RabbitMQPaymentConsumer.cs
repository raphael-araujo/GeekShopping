using GeekShopping.OrderAPI.Messages;
using GeekShopping.OrderAPI.Repository;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace GeekShopping.OrderAPI.MessageConsumer
{
    public class RabbitMQPaymentConsumer(OrderRepository repository) : BackgroundService
    {
        private readonly OrderRepository _repository = repository;
        private IConnection? _connection;
        private IChannel? _channel;
        private const string ExchangeName = "FanoutPaymentUpdateExchange";

        private readonly ConnectionFactory factory = new()
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
            await _channel.ExchangeDeclareAsync(
                exchange: ExchangeName,
                type: ExchangeType.Fanout,
                cancellationToken: stoppingToken);

            var queue = await _channel.QueueDeclareAsync(
                queue: string.Empty,
                durable: false,
                exclusive: true,
                autoDelete: true,
                arguments: null,
                cancellationToken: stoppingToken);
            var queueName = queue.QueueName;

            await _channel.QueueBindAsync(
                queue: queueName,
                exchange: ExchangeName,
                "",
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                var content = System.Text.Encoding.UTF8.GetString(eventArgs.Body.ToArray());
                UpdatePaymentResultVO? updatePaymentResult = System.Text.Json.JsonSerializer.Deserialize<UpdatePaymentResultVO>(content);
                UpdatePaymentStatus(updatePaymentResult).GetAwaiter().GetResult();
                await _channel.BasicAckAsync(eventArgs.DeliveryTag, false);
            };

            await _channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task UpdatePaymentStatus(UpdatePaymentResultVO updatePaymentResult)
        {
            try
            {
                await _repository.UpdateOrderPaymentStatus(updatePaymentResult.OrderId, updatePaymentResult.Status);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                throw new Exception("Could not send message to RabbitMQ", ex);
            }
        }
    }
}
