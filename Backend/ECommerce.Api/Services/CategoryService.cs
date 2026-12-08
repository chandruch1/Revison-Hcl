using ECommerce.Api.DTOs.Categories;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(c => MapToResponse(c)).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return null;

        return MapToResponse(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CategoryName))
            throw new ArgumentException("Category name is required.");

        if (await _repository.ExistsByNameAsync(dto.CategoryName.Trim()))
            throw new ArgumentException("Category already exists.");

        var category = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description?.Trim()
        };

        await _repository.AddAsync(category);

        return MapToResponse(category);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return false;

        if (string.IsNullOrWhiteSpace(dto.CategoryName))
            throw new ArgumentException("Category name is required.");

        var categoryName = dto.CategoryName.Trim();

        if (!string.Equals(category.CategoryName, categoryName,
                StringComparison.OrdinalIgnoreCase) &&
            await _repository.ExistsByNameAsync(categoryName))
        {
            throw new ArgumentException("Category already exists.");
        }

        category.CategoryName = categoryName;
        category.Description = dto.Description?.Trim();
        category.IsActive = dto.IsActive;

        await _repository.UpdateAsync(category);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return false;

        await _repository.DeleteAsync(category);

        return true;
    }

    private static CategoryResponseDto MapToResponse(Category category)
    {
        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}