
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Core.Entities
{
    public class ServiceProvider
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string Phone { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [MaxLength(250)]
        public string Address { get; set; } = null!;
        public bool isDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
    }
}
