using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product?> GetByIdWithCategoryAsync(int id);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task<bool> BrandExistsAsync(int brandId);
}