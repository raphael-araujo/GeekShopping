using GeekShopping.PaymentAPI.MessageConsumer;
using GeekShopping.PaymentAPI.Messages;
using GeekShopping.PaymentAPI.RabbitMQSender;
using GeekShopping.PaymentProcessor;
using GeekShopping.MessageBus;

namespace GeekShopping.PaymentAPI.Tests;

public class PaymentConsumerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ProcessPayment_PublishesProcessorResultWithOriginalOrderAndEmail(bool paymentApproved)
    {
        var processor = new StubPaymentProcessor(paymentApproved);
        var sender = new StubMessageSender();
        var consumer = new RabbitMQPaymentConsumer(processor, sender);
        var payment = new PaymentMessage
        {
            OrderId = 123,
            Email = "customer@example.com",
            PurchaseAmount = 45.50m
        };

        await consumer.ProcessPayment(payment);

        var result = Assert.IsType<UpdatePaymentResultMessage>(sender.Message);
        Assert.Equal(paymentApproved, result.Status);
        Assert.Equal(payment.OrderId, result.OrderId);
        Assert.Equal(payment.Email, result.Email);
        Assert.Equal(1, processor.CallCount);
        Assert.Equal(1, sender.CallCount);
    }

    [Fact]
    public async Task ProcessPayment_ThrowsWrappedExceptionWhenResultCannotBePublished()
    {
        var expectedException = new InvalidOperationException("broker unavailable");
        var sender = new StubMessageSender { ExceptionToThrow = expectedException };
        var consumer = new RabbitMQPaymentConsumer(new StubPaymentProcessor(true), sender);

        var exception = await Assert.ThrowsAsync<Exception>(
            () => consumer.ProcessPayment(new PaymentMessage { OrderId = 123 }));

        Assert.Equal("Could not send message to RabbitMQ", exception.Message);
        Assert.Same(expectedException, exception.InnerException);
        Assert.Equal(1, sender.CallCount);
    }

    private sealed class StubPaymentProcessor(bool result) : IProcessPayment
    {
        public int CallCount { get; private set; }

        public bool PaymentProcessor()
        {
            CallCount++;
            return result;
        }
    }

    private sealed class StubMessageSender : IRabbitMQMessageSender
    {
        public BaseMessage? Message { get; private set; }
        public int CallCount { get; private set; }
        public Exception? ExceptionToThrow { get; init; }

        public Task SendMessageAsync(BaseMessage baseMessage)
        {
            CallCount++;
            Message = baseMessage;
            return ExceptionToThrow is null
                ? Task.CompletedTask
                : Task.FromException(ExceptionToThrow);
        }
    }
}
