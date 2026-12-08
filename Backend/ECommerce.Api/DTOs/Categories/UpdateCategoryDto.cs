namespace ECommerce.Api.DTOs.Categories;

public class UpdateCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}