using GeekShopping.CartAPI.Data.ValueObjects;
using GeekShopping.MessageBus;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.CartAPI.Messages
{
    public class CheckoutHeaderVO : BaseMessage
    {
        [Required]
        public string? UserId { get; set; }

        [StringLength(30)]
        public string? CouponCode { get; set; }

        public decimal PurchaseAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string? LastName { get; set; }

        public DateTime DateTime { get; set; }

        [Required]
        [Phone]
        [StringLength(25)]
        public string? Phone { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string? Email { get; set; }

        [Required]
        [CreditCard]
        public string? CardNumber { get; set; }

        [Required]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "CVV must contain 3 digits.")]
        public string? CVV { get; set; }

        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\d{2}$", ErrorMessage = "Expiry date must be in MMYY format.")]
        public string? ExpiryMonthYear { get; set; }

        public int CartTotalItems { get; set; }
        public IEnumerable<CartDetailVO>? CartDetails { get; set; }
    }
}
