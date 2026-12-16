using GeekShopping.OrderAPI.Messages;
using GeekShopping.OrderAPI.Model.Context;
using GeekShopping.OrderAPI.Repository;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.OrderAPI.Tests;

public class OrderApiTests
{
    [Fact]
    public void CheckoutHeader_ValidPaymentDetailsPassValidation()
    {
        var checkout = CreateValidCheckout();
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            checkout,
            new ValidationContext(checkout),
            validationResults,
            validateAllProperties: true);

        Assert.True(isValid, string.Join("; ", validationResults.Select(result => result.ErrorMessage)));
        Assert.Empty(validationResults);
    }

    [Fact]
    public void CheckoutHeader_InvalidCvvFailsValidation()
    {
        var checkout = CreateValidCheckout();
        checkout.CVV = "12A";
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateProperty(
            checkout.CVV,
            new ValidationContext(checkout) { MemberName = nameof(checkout.CVV) },
            validationResults);

        Assert.False(isValid);
        Assert.Contains(validationResults, result => result.MemberNames.Contains(nameof(checkout.CVV)));
    }

    [Fact]
    public void CheckoutHeader_InvalidExpiryDateFailsValidation()
    {
        var checkout = CreateValidCheckout();
        checkout.ExpiryMonthYear = "1328";
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateProperty(
            checkout.ExpiryMonthYear,
            new ValidationContext(checkout) { MemberName = nameof(checkout.ExpiryMonthYear) },
            validationResults);

        Assert.False(isValid);
        Assert.Contains(validationResults, result => result.MemberNames.Contains(nameof(checkout.ExpiryMonthYear)));
    }

    [Fact]
    public async Task AddOrder_ReturnsFalseForNullOrder()
    {
        var options = new DbContextOptionsBuilder<MySQLContext>().Options;
        var repository = new OrderRepository(options);

        var result = await repository.AddOrder(null!);

        Assert.False(result);
    }

    private static CheckoutHeaderVO CreateValidCheckout() => new()
    {
        UserId = "user-1",
        FirstName = "Ana",
        LastName = "Silva",
        Phone = "+1-555-0101",
        Email = "ana@example.com",
        CardNumber = "4111111111111111",
        CVV = "123",
        ExpiryMonthYear = "1228"
    };
}
