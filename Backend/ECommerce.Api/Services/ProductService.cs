
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // Get all products
    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(p => new ProductResponseDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,
            Price = p.Price,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.CategoryName,
            BrandId = p.BrandId,
            IsActive = p.IsActive
        }).ToList();
    }

    // Get product by ID
    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdWithCategoryAsync(id);

        if (product == null)
            return null;

        return MapToResponse(product);
    }

    // Create product
    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ProductName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid CategoryId.");

        if (dto.BrandId.HasValue &&
            !await _repository.BrandExistsAsync(dto.BrandId.Value))
            throw new ArgumentException("Invalid BrandId.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId
        };

        await _repository.AddAsync(product);

        var createdProduct = await _repository.GetByIdWithCategoryAsync(product.ProductId);

        return MapToResponse(createdProduct!);
    }

    // Update product
    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        if (string.IsNullOrWhiteSpace(dto.ProductName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid CategoryId.");

        if (dto.BrandId.HasValue &&
            !await _repository.BrandExistsAsync(dto.BrandId.Value))
            throw new ArgumentException("Invalid BrandId.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product);

        return true;
    }

    // Delete product
    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product);

        return true;
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            BrandId = product.BrandId,
            IsActive = product.IsActive
        };
    }
}
