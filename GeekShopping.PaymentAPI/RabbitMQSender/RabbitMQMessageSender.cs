using GeekShopping.PaymentAPI.Messages;
using GeekShopping.MessageBus;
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
        private const string ExchangeName = "FanoutPaymentUpdateExchange";

        public async Task SendMessageAsync(BaseMessage message)
        {
            if (await ConnectionExists())
            {
                await using var channel = await _connection.CreateChannelAsync();

                await channel.ExchangeDeclareAsync(
                    exchange: ExchangeName,
                    type: ExchangeType.Fanout,
                    durable: false);

                byte[] body = GetMessageAsByteArray(message);

                await channel.BasicPublishAsync(
                    exchange: ExchangeName,
                    routingKey: string.Empty,
                    body: body);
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
