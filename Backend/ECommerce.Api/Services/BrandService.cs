
using ECommerce.Api.DTOs.Brands;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _brandRepository;

    public BrandService(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<List<BrandResponseDto>> GetAllAsync()
    {
        var brands = await _brandRepository.GetAllAsync();

        return brands.Select(b => new BrandResponseDto
        {
            BrandId = b.BrandId,
            BrandName = b.BrandName,
            Description = b.Description,
            IsActive = b.IsActive
        }).ToList();
    }

    public async Task<BrandResponseDto?> GetByIdAsync(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return null;

        return MapToResponse(brand);
    }

    public async Task<BrandResponseDto> CreateAsync(CreateBrandDto dto)
    {
        var brandName = dto.BrandName.Trim();

        if (string.IsNullOrWhiteSpace(brandName))
            throw new ArgumentException("Brand name is required.");

        if (await _brandRepository.ExistsByNameAsync(brandName))
            throw new ConflictException("Brand name already exists.");

        var brand = new Brand
        {
            BrandName = brandName,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        await _brandRepository.AddAsync(brand);

        return MapToResponse(brand);
    }

    public async Task<BrandResponseDto?> UpdateAsync(int id, UpdateBrandDto dto)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return null;

        var brandName = dto.BrandName.Trim();

        if (string.IsNullOrWhiteSpace(brandName))
            throw new ArgumentException("Brand name is required.");

        if (!brand.BrandName.Equals(brandName, StringComparison.OrdinalIgnoreCase)
            && await _brandRepository.ExistsByNameAsync(brandName))
        {
            throw new ConflictException("Brand name already exists.");
        }

        brand.BrandName = brandName;
        brand.Description = dto.Description?.Trim();
        brand.IsActive = dto.IsActive;

        await _brandRepository.UpdateAsync(brand);

        return MapToResponse(brand);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return false;

        await _brandRepository.DeleteAsync(brand);

        return true;
    }

    private static BrandResponseDto MapToResponse(Brand brand)
    {
        return new BrandResponseDto
        {
            BrandId = brand.BrandId,
            BrandName = brand.BrandName,
            Description = brand.Description,
            IsActive = brand.IsActive
        };
    }
}
