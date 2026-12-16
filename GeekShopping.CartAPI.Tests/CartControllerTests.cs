using GeekShopping.CartAPI.Controllers;
using GeekShopping.CartAPI.Data.ValueObjects;
using GeekShopping.CartAPI.Messages;
using GeekShopping.CartAPI.RabbitMQSender;
using GeekShopping.CartAPI.Repository;
using GeekShopping.MessageBus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.CartAPI.Tests;

public class CartControllerTests
{
    [Fact]
    public async Task FindById_ReturnsNotFoundWhenCartDoesNotExist()
    {
        var repository = new StubCartRepository();
        var controller = CreateController(repository);

        var result = await controller.FindById("user-1");

        Assert.IsType<NotFoundResult>(result.Result);
        Assert.Equal("user-1", repository.FindUserId);
    }

    [Fact]
    public async Task AddCart_ReturnsSavedCart()
    {
        var cart = new CartVO { CartHeader = new CartHeaderVO { UserId = "user-1" } };
        var repository = new StubCartRepository { SavedCart = cart };
        var controller = CreateController(repository);

        var result = await controller.AddCart(cart);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(cart, response.Value);
        Assert.Same(cart, repository.CartToSave);
    }

    [Fact]
    public async Task RemoveFromCart_ReturnsBadRequestWhenRepositoryCannotRemoveItem()
    {
        var repository = new StubCartRepository { RemoveResult = false };
        var controller = CreateController(repository);

        var result = await controller.RemoveFromCart(17);

        Assert.IsType<BadRequestResult>(result.Result);
        Assert.Equal(17, repository.RemovedId);
    }

    [Fact]
    public async Task Checkout_ReturnsPreconditionFailedWhenCouponDiscountDoesNotMatch()
    {
        var repository = new StubCartRepository
        {
            CartToFind = new CartVO { CartDetails = [] }
        };
        var couponRepository = new StubCouponRepository
        {
            Coupon = new CouponVO { DiscountAmount = 10 }
        };
        var sender = new StubMessageSender();
        var controller = CreateController(repository, sender, couponRepository);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.Request.Headers.Authorization = "Bearer test-token";
        var checkout = new CheckoutHeaderVO
        {
            UserId = "user-1",
            CouponCode = "SAVE",
            DiscountAmount = 5
        };

        var result = await controller.Checkout(checkout);

        Assert.Equal(412, Assert.IsType<StatusCodeResult>(result.Result).StatusCode);
        Assert.NotNull(couponRepository.Token);
        Assert.Null(sender.Message);
        Assert.Null(repository.ClearedUserId);
    }

    [Fact]
    public async Task Checkout_CopiesCartDetailsPublishesMessageAndClearsCart()
    {
        var details = new[]
        {
            new CartDetailVO { ProductId = 42, Count = 2 }
        };
        var repository = new StubCartRepository
        {
            CartToFind = new CartVO { CartDetails = details }
        };
        var sender = new StubMessageSender();
        var controller = CreateController(repository, sender);
        var checkout = new CheckoutHeaderVO { UserId = "user-1" };

        var result = await controller.Checkout(checkout);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(checkout, response.Value);
        Assert.Same(details, checkout.CartDetails);
        Assert.Same(checkout, sender.Message);
        Assert.Equal("checkoutqueue", sender.QueueName);
        Assert.Equal("user-1", repository.ClearedUserId);
    }

    private static CartController CreateController(
        StubCartRepository repository,
        StubMessageSender? sender = null,
        StubCouponRepository? couponRepository = null)
    {
        var controller = new CartController(
            repository,
            sender ?? new StubMessageSender(),
            couponRepository ?? new StubCouponRepository())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
        return controller;
    }

    private sealed class StubCartRepository : ICartRepository
    {
        public CartVO? CartToFind { get; set; }
        public CartVO? SavedCart { get; set; }
        public CartVO? CartToSave { get; private set; }
        public bool RemoveResult { get; set; }
        public long? RemovedId { get; private set; }
        public string? FindUserId { get; private set; }
        public string? ClearedUserId { get; private set; }

        public Task<CartVO> FindCartByUserId(string userId)
        {
            FindUserId = userId;
            return Task.FromResult(CartToFind!);
        }

        public Task<CartVO> SaveOrUpdateCart(CartVO cart)
        {
            CartToSave = cart;
            return Task.FromResult(SavedCart!);
        }

        public Task<bool> RemoveFromCart(long cartDetailsId)
        {
            RemovedId = cartDetailsId;
            return Task.FromResult(RemoveResult);
        }

        public Task<bool> ApplyCoupon(string userId, string couponCode) => Task.FromResult(false);

        public Task<bool> RemoveCoupon(string userId) => Task.FromResult(false);

        public Task<bool> ClearCart(string userId)
        {
            ClearedUserId = userId;
            return Task.FromResult(true);
        }
    }

    private sealed class StubCouponRepository : ICouponRepository
    {
        public CouponVO Coupon { get; set; } = new();
        public string? Token { get; private set; }

        public Task<CouponVO> FindCouponByCouponCode(string couponCode, string token)
        {
            Token = token;
            return Task.FromResult(Coupon);
        }
    }

    private sealed class StubMessageSender : IRabbitMQMessageSender
    {
        public BaseMessage? Message { get; private set; }
        public string? QueueName { get; private set; }

        public Task SendMessageAsync(BaseMessage baseMessage, string queueName)
        {
            Message = baseMessage;
            QueueName = queueName;
            return Task.CompletedTask;
        }
    }
}
