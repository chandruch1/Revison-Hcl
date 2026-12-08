using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IBrandRepository
{
    Task<List<Brand>> GetAllAsync();

    Task<Brand?> GetByIdAsync(int id);

    Task AddAsync(Brand brand);

    Task UpdateAsync(Brand brand);

    Task DeleteAsync(Brand brand);

    Task<bool> ExistsByNameAsync(string brandName);
}