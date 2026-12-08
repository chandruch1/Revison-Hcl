namespace ECommerce.Api.DTOs.Brands;

public class BrandResponseDto
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}