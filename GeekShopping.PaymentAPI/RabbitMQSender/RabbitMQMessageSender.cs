using GeekShopping.MessageBus;
using GeekShopping.PaymentAPI.Messages;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace GeekShopping.PaymentAPI.RabbitMQSender
{
    public class RabbitMQMessageSender : IRabbitMQMessageSender
    {
        private readonly string _hostName = "localhost";
        private readonly string _userName = "guest";
        private readonly string _password = "guest";
        private IConnection? _connection;
        private const string ExchangeName = "DirectPaymentUpdateExchange";
        private const string PaymentEmailUpdateQueueName = "PaymentEmailUpdateQueueName";
        private const string PaymentOrderUpdateQueueName = "PaymentOrderUpdateQueueName";

        public async Task SendMessageAsync(BaseMessage message)
        {
            if (await ConnectionExists())
            {
                await using var channel = await _connection.CreateChannelAsync();

                await channel.ExchangeDeclareAsync(
                    exchange: ExchangeName,
                    type: ExchangeType.Direct,
                    durable: true);

                await channel.QueueDeclareAsync(PaymentEmailUpdateQueueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
                await channel.QueueDeclareAsync(PaymentOrderUpdateQueueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

                await channel.QueueBindAsync(PaymentEmailUpdateQueueName, ExchangeName, routingKey: "PaymentEmail");
                await channel.QueueBindAsync(PaymentOrderUpdateQueueName, ExchangeName, routingKey: "PaymentOrder");

                byte[] body = GetMessageAsByteArray(message);

                await channel.BasicPublishAsync(exchange: ExchangeName, routingKey: "PaymentEmail", body: body);
                await channel.BasicPublishAsync(exchange: ExchangeName, routingKey: "PaymentOrder", body: body);
            }
        }

        private static byte[] GetMessageAsByteArray(BaseMessage message)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize<UpdatePaymentResultMessage>((UpdatePaymentResultMessage)message, options);
            var body = Encoding.UTF8.GetBytes(json);

            return body;
        }

        private async Task CreateConnection()
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _hostName,
                    UserName = _userName,
                    Password = _password
                };
                _connection = await factory.CreateConnectionAsync();
            }
            catch (Exception ex)
            {
                // Log exception or handle it as needed
                throw new Exception("Could not create RabbitMQ connection", ex);
            }
        }

        private async Task<bool> ConnectionExists()
        {
            if (_connection != null) return true;
            await CreateConnection();
            return _connection != null;
        }

    }
}
