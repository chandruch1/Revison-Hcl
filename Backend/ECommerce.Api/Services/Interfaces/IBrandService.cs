
using ECommerce.Api.DTOs.Brands;

namespace ECommerce.Api.Services.Interfaces;

public interface IBrandService
{
    Task<List<BrandResponseDto>> GetAllAsync();

    Task<BrandResponseDto?> GetByIdAsync(int id);

    Task<BrandResponseDto> CreateAsync(CreateBrandDto dto);

    Task<BrandResponseDto?> UpdateAsync(int id, UpdateBrandDto dto);

    Task<bool> DeleteAsync(int id);
}
