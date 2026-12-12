using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Brands;

public class UpdateBrandDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string BrandName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }
}