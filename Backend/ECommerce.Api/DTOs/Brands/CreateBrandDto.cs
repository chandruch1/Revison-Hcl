namespace ECommerce.Api.DTOs.Brands;
public class CreateBrandDto
{
    public string BrandName { get; set; } = string.Empty;
    public string? Description { get; set; }
}