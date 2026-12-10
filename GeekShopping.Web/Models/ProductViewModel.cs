using System.ComponentModel.DataAnnotations;

namespace GeekShopping.Web.Models
{
    public class ProductViewModel
    {
        public long Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string ImageUrl { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Count { get; set; } = 1;

        public string SubstringName()
        {
            if (string.IsNullOrEmpty(Name))
                return string.Empty;
            if (Name.Length < 24)
                return Name;
            return $"{Name[..21]}...";
        }

        public string SubstringDescription()
        {
            if (string.IsNullOrEmpty(Description))
                return string.Empty;
            if (Description.Length < 355)
                return Description;
            return $"{Description[..352]}...";
        }
    }
}
