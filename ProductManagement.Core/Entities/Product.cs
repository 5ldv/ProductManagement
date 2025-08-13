using ProductManagement.Core.Entities;
using System.ComponentModel.DataAnnotations;

public class Product
{
    public int Id { get; set; }
    [Required]
    [StringLength(100, ErrorMessage = "Product name cannot be longer than 100 characters.")]
    public string Name { get; set; } = null!;
    [Required]
    [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    [Required]
    public int ServiceProviderId { get; set; }
    public ServiceProvider ServiceProvider { get; set; } = null!;
    public bool isDeleted { get; set; }

}
