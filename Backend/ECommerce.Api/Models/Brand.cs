namespace ECommerce.Api.Models;

public class Brand
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}