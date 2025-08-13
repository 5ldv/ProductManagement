using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.Product
{
    public class AddProductDto
    {
        [Required]
        [StringLength(100, ErrorMessage = "Product name cannot be longer than 100 characters.")]
        public string Name { get; set; } = null!;
        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
        [Required]
        public int ServiceProviderId { get; set; }
    }
}
