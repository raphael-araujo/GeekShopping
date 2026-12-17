using GeekShopping.Email.Messages;
using GeekShopping.Email.Model;
using GeekShopping.Email.Model.Context;
using GeekShopping.Email.Repository;
using Microsoft.EntityFrameworkCore;

namespace GeekShopping.Email.Tests;

public class EmailLogTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LogEmail_PersistsOrderEmailLogRegardlessOfPaymentStatus(bool status)
    {
        var options = new DbContextOptionsBuilder<MySQLContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var repository = new EmailRepository(options);
        var before = DateTime.Now;
        var message = new UpdatePaymentResultMessage
        {
            OrderId = 42,
            Status = status,
            Email = "customer@example.com"
        };

        await repository.LogEmail(message);

        await using var context = new MySQLContext(options);
        var emailLog = await context.Emails.SingleAsync();
        Assert.Equal("customer@example.com", emailLog.Email);
        Assert.Equal("Order 42 has been created successfully!", emailLog.Log);
        Assert.InRange(emailLog.SendDate, before, DateTime.Now);
    }

    [Fact]
    public void UpdatePaymentResultMessage_DeserializesRabbitMQPayload()
    {
        const string payload = """{"OrderId":123,"Status":true,"Email":"buyer@example.com"}""";

        var message = System.Text.Json.JsonSerializer.Deserialize<UpdatePaymentResultMessage>(payload);

        Assert.NotNull(message);
        Assert.Equal(123, message.OrderId);
        Assert.True(message.Status);
        Assert.Equal("buyer@example.com", message.Email);
    }

    [Fact]
    public void EmailLog_HasDatabaseColumnMappings()
    {
        Assert.Equal("email_logs", GetTableName(typeof(EmailLog)));

        Assert.Equal("email", GetColumnName(typeof(EmailLog), nameof(EmailLog.Email)));
        Assert.Equal("log", GetColumnName(typeof(EmailLog), nameof(EmailLog.Log)));
        Assert.Equal("send_date", GetColumnName(typeof(EmailLog), nameof(EmailLog.SendDate)));
        Assert.Equal("id", GetColumnName(typeof(EmailLog), "Id"));
    }

    private static string? GetTableName(Type type)
    {
        var attribute = (System.ComponentModel.DataAnnotations.Schema.TableAttribute?)
            Attribute.GetCustomAttribute(type, typeof(System.ComponentModel.DataAnnotations.Schema.TableAttribute));
        return attribute?.Name;
    }

    private static string? GetColumnName(Type type, string propertyName)
    {
        var property = type.GetProperty(propertyName)
            ?? throw new InvalidOperationException($"Property '{propertyName}' was not found on '{type.Name}'.");
        var attribute = (System.ComponentModel.DataAnnotations.Schema.ColumnAttribute?)
            Attribute.GetCustomAttribute(property, typeof(System.ComponentModel.DataAnnotations.Schema.ColumnAttribute));
        return attribute?.Name;
    }
}
