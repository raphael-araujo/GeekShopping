using GeekShopping.Web.Models;
using GeekShopping.Web.Services.IServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.Web.Controllers
{
    public class CartController(ICartService cartService, ICouponService couponService) : Controller
    {
        private readonly ICartService _cartService = cartService;
        private readonly ICouponService _couponService = couponService;

        [Authorize]
        public async Task<IActionResult> CartIndex()
        {
            return View(await FindUserCart());
        }

        public async Task<IActionResult> Remove(int id)
        {
            var token = await HttpContext.GetTokenAsync("access_token");
            var response = await _cartService.RemoveFromCart(id, token);
            if (response)
            {
                return RedirectToAction(nameof(CartIndex));
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            return View(await FindUserCart());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CartViewModel model)
        {
            if (model.CartHeader is null)
            {
                ModelState.AddModelError("CartHeader", "Checkout information is required.");
                return View(await FindUserCart());
            }

            if (!ModelState.IsValid)
                return View(await FindUserCart());

            var token = await HttpContext.GetTokenAsync("access_token");
            var response = await _cartService.Checkout(model.CartHeader, token);

            if (response != null && response.GetType() == typeof(string))
            {
                TempData["Error"] = response;
                return RedirectToAction(nameof(Checkout));
            }
            else if (response != null)
            {
                return RedirectToAction(nameof(Confirmation));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation()
        {
            return View();
        }

        [HttpPost]
        [ActionName("ApplyCoupon")]
        public async Task<IActionResult> ApplyCoupon(CartViewModel model)
        {
            var couponCode = model.CartHeader?.CouponCode?.Trim();

            if (string.IsNullOrWhiteSpace(couponCode))
            {
                ModelState.AddModelError(
                    "CartHeader.CouponCode",
                    "Informe um cupom para continuar.");

                return View("CartIndex", await FindUserCart());
            }

            model.CartHeader!.CouponCode = couponCode;

            var token = await HttpContext.GetTokenAsync("access_token");
            var response = await _cartService.ApplyCoupon(model, token);

            if (response)
            {
                return RedirectToAction(nameof(CartIndex));
            }
            return View("CartIndex", await FindUserCart());
        }

        [HttpPost]
        [ActionName("RemoveCoupon")]
        public async Task<IActionResult> RemoveCoupon()
        {
            var token = await HttpContext.GetTokenAsync("access_token");
            var userId = User.Claims.Where(u => u.Type == "sub")?.FirstOrDefault()?.Value;
            var response = await _cartService.RemoveCoupon(userId, token);
            if (response)
            {
                return RedirectToAction(nameof(CartIndex));
            }
            return View();
        }

        private async Task<CartViewModel> FindUserCart()
        {
            var token = await HttpContext.GetTokenAsync("access_token");
            var userId = User.Claims.Where(u => u.Type == "sub")?.FirstOrDefault()?.Value;

            var response = await _cartService.FindCartByUserId(userId, token);

            if (response?.CartHeader != null)
            {
                var couponCode = response.CartHeader.CouponCode;

                if (!string.IsNullOrWhiteSpace(couponCode))
                {
                    var coupon = await _couponService.GetCoupon(couponCode, token);

                    if (coupon?.CouponCode != null)
                    {
                        response.CartHeader.DiscountAmount = coupon.DiscountAmount;
                    }
                    else
                    {
                        ModelState.AddModelError(
                            "CartHeader.CouponCode",
                            "Cupom inválido ou expirado.");
                    }
                }

                foreach (var detail in response.CartDetails)
                {
                    response.CartHeader.PurchaseAmount += detail.Product.Price * detail.Count;
                }

                response.CartHeader.PurchaseAmount -= response.CartHeader.DiscountAmount;
            }
            return response;
        }
    }

}
