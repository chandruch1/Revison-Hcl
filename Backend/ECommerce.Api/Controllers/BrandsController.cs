
using ECommerce.Api.DTOs.Brands;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    // GET: api/brands
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var brands = await _brandService.GetAllAsync();
        return Ok(brands);
    }

    // GET: api/brands/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Brand not found.");

        return Ok(brand);
    }

    // POST: api/brands
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateBrandDto dto)
    {
        try
        {
            var brand = await _brandService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = brand.BrandId },
                brand
            );
        }
        catch (ArgumentException ex)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message);
        }
        catch (ConflictException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: ex.Message);
        }
    }

    // PUT: api/brands/1
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateBrandDto dto)
    {
        try
        {
            var brand = await _brandService.UpdateAsync(id, dto);

            if (brand == null)
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Brand not found.");

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message);
        }
        catch (ConflictException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: ex.Message);
        }
    }

    // DELETE: api/brands/1
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _brandService.DeleteAsync(id);

        if (!deleted)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Brand not found.");

        return NoContent();
    }
}
