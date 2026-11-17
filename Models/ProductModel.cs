
using System.ComponentModel.DataAnnotations;

namespace SewStitchLab9.Models
{
    public class ProductModel
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Material { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(255)]
        [Display(Name = "Image Path")]
        public string? ImagePath { get; set; }

        [Range(0, 99999999.99)]
        public decimal Price { get; set; }

        [Display(Name = "Availability")]
        public bool IsAvailable { get; set; } = true;
    }
}
