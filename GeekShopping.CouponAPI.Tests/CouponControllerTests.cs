using GeekShopping.CouponAPI.Controllers;
using GeekShopping.CouponAPI.Data.ValueObjects;
using GeekShopping.CouponAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.CouponAPI.Tests;

public class CouponControllerTests
{
    [Fact]
    public async Task GetCouponByCouponCode_ReturnsCouponWhenRepositoryFindsIt()
    {
        var coupon = new CouponVO
        {
            Id = 10,
            CouponCode = "SAVE10",
            DiscountAmount = 10
        };
        var repository = new StubCouponRepository(coupon);
        var controller = new CouponController(repository);

        var result = await controller.GetCouponByCouponCode("SAVE10");

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(coupon, response.Value);
        Assert.Equal("SAVE10", repository.RequestedCouponCode);
    }

    [Fact]
    public async Task GetCouponByCouponCode_ReturnsNotFoundWhenRepositoryDoesNotFindCoupon()
    {
        var repository = new StubCouponRepository(null);
        var controller = new CouponController(repository);

        var result = await controller.GetCouponByCouponCode("INVALID");

        Assert.IsType<NotFoundResult>(result.Result);
        Assert.Equal("INVALID", repository.RequestedCouponCode);
    }

    [Fact]
    public async Task GetCouponByCouponCode_PassesCodeExactlyAsProvided()
    {
        var repository = new StubCouponRepository(null);
        var controller = new CouponController(repository);

        await controller.GetCouponByCouponCode("  SAVE10  ");

        Assert.Equal("  SAVE10  ", repository.RequestedCouponCode);
    }

    private sealed class StubCouponRepository(CouponVO? coupon) : ICouponRepository
    {
        public string? RequestedCouponCode { get; private set; }

        public Task<CouponVO> FindCouponByCouponCode(string couponCode)
        {
            RequestedCouponCode = couponCode;
            return Task.FromResult(coupon!);
        }
    }
}
