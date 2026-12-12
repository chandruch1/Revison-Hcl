using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize(Roles = "Admin")]
public sealed class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InventoryResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await inventoryService.GetAllAsync(cancellationToken));

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<InventoryResponse>> GetByProduct(int productId, CancellationToken cancellationToken)
    {
        var inventory = await inventoryService.GetByProductIdAsync(productId, cancellationToken);
        return inventory is null ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Inventory not found.") : Ok(inventory);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<InventoryResponse>>> GetLowStock(CancellationToken cancellationToken) =>
        Ok(await inventoryService.GetLowStockAsync(cancellationToken));

    [HttpGet("out-of-stock")]
    public async Task<ActionResult<IReadOnlyList<InventoryResponse>>> GetOutOfStock(CancellationToken cancellationToken) =>
        Ok(await inventoryService.GetOutOfStockAsync(cancellationToken));

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<InventoryResponse>> Update(int productId, UpdateInventoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var inventory = await inventoryService.UpdateAsync(productId, request, cancellationToken);
            return inventory is null ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Inventory not found.") : Ok(inventory);
        }
        catch (ArgumentException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
    }

    [HttpPost("{productId:int}/adjust")]
    public async Task<ActionResult<InventoryResponse>> Adjust(int productId, AdjustInventoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var inventory = await inventoryService.AdjustAsync(productId, request, cancellationToken);
            return inventory is null ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Inventory not found.") : Ok(inventory);
        }
        catch (ArgumentException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
        catch (BusinessRuleException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
    }
}
