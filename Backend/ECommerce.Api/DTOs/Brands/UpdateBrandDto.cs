namespace ECommerce.Api.DTOs.Brands;

public class UpdateBrandDto
{
    public string BrandName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}