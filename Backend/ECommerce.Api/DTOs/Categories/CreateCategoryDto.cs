using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Categories;

public class CreateCategoryDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}