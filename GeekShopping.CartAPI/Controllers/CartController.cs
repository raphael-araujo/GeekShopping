using GeekShopping.CartAPI.Data.ValueObjects;
using GeekShopping.CartAPI.Messages;
using GeekShopping.CartAPI.RabbitMQSender;
using GeekShopping.CartAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.CartAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CartController(ICartRepository cartRepository, IRabbitMQMessageSender rabbitMQMessageSender, ICouponRepository couponRepository) : ControllerBase
    {
        private readonly ICartRepository _cartRepository = cartRepository ?? throw new ArgumentNullException(nameof(cartRepository));
        private readonly ICouponRepository _couponRepository = couponRepository ?? throw new ArgumentNullException(nameof(couponRepository));
        private readonly IRabbitMQMessageSender _rabbitMQMessageSender = rabbitMQMessageSender ?? throw new ArgumentNullException(nameof(rabbitMQMessageSender));

        [HttpGet("find-cart/{userId}")]
        public async Task<ActionResult<CartVO>> FindById(string userId)
        {
            var cart = await _cartRepository.FindCartByUserId(userId);
            if (cart == null)
                return NotFound();
            return Ok(cart);
        }

        [HttpPost("add-cart")]
        public async Task<ActionResult<CartVO>> AddCart([FromBody] CartVO cartVo)
        {
            if (cartVo == null)
                return BadRequest();

            var addedCart = await _cartRepository.SaveOrUpdateCart(cartVo);
            if (addedCart == null)
                return BadRequest();

            return Ok(addedCart);
        }

        [HttpPut("update-cart/{id}")]
        public async Task<ActionResult<CartVO>> UpdateCart(long id, [FromBody] CartVO cartVo)
        {
            if (cartVo == null)
                return BadRequest();

            var updatedCart = await _cartRepository.SaveOrUpdateCart(cartVo);
            if (updatedCart == null)
                return BadRequest();

            return Ok(updatedCart);
        }

        [HttpDelete("remove-cart/{id}")]
        public async Task<ActionResult<bool>> RemoveFromCart(long id)
        {
            var status = await _cartRepository.RemoveFromCart(id);
            if (!status)
                return BadRequest();
            return Ok(status);
        }

        [HttpPost("apply-coupon")]
        public async Task<ActionResult<CartVO>> ApplyCoupon([FromBody] CartVO cartVo)
        {
            var status = await _cartRepository.ApplyCoupon(cartVo.CartHeader.UserId, cartVo.CartHeader.CouponCode);
            if (!status)
                return BadRequest();
            return Ok(status);
        }

        [HttpDelete("remove-coupon/{userId}")]
        public async Task<ActionResult<CartVO>> RemoveCoupon(string userId)
        {
            var status = await _cartRepository.RemoveCoupon(userId);
            if (!status)
                return BadRequest();
            return Ok(status);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<CheckoutHeaderVO>> Checkout([FromBody] CheckoutHeaderVO checkoutHeaderVo)
        {
            string token = Request.Headers.Authorization;

            if (checkoutHeaderVo?.UserId == null)
                return BadRequest();

            var cart = await _cartRepository.FindCartByUserId(checkoutHeaderVo.UserId);
            if (cart == null)
                return NotFound();

            if (!string.IsNullOrEmpty(checkoutHeaderVo.CouponCode))
            {
                var coupon = await _couponRepository.FindCouponByCouponCode(checkoutHeaderVo.CouponCode, token);
                if (checkoutHeaderVo.DiscountAmount != coupon.DiscountAmount)
                    return StatusCode(412);
            }
            checkoutHeaderVo.CartDetails = cart.CartDetails;
            checkoutHeaderVo.DateTime = DateTime.Now;

            // Send Message to RabbitMQ
            await _rabbitMQMessageSender.SendMessageAsync(checkoutHeaderVo, "checkoutqueue");

            await _cartRepository.ClearCart(checkoutHeaderVo.UserId);

            return Ok(checkoutHeaderVo);
        }
    }
}
