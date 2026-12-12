using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Products;

public class UpdateProductDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public int? BrandId { get; set; }

    public bool IsActive { get; set; }
}