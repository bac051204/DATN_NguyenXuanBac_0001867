using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Suppliers: Admin and WarehouseManager create/read/update; only Admin deletes (SRS 3.2).</summary>
[ApiController]
[Route("api/suppliers")]
[Authorize(Policy = AuthPolicies.CanManageInventory)]
public class SuppliersController(ISupplierService suppliers) : ControllerBase
{
    /// <summary>Lists suppliers ordered by code.</summary>
    [HttpGet]
    public Task<List<SupplierDto>> GetAll(CancellationToken ct) => suppliers.GetAllAsync(ct);

    /// <summary>Gets one supplier (404 if missing).</summary>
    [HttpGet("{id:int}")]
    public Task<SupplierDto> GetById(int id, CancellationToken ct) => suppliers.GetByIdAsync(id, ct);

    /// <summary>Creates a supplier (400 invalid input, 409 duplicate code).</summary>
    [HttpPost]
    public async Task<ActionResult<SupplierDto>> Create(CreateSupplierDto dto, CancellationToken ct)
    {
        var supplier = await suppliers.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    /// <summary>Updates a supplier, including IsActive ("Ngừng hợp tác").</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateSupplierDto dto, CancellationToken ct)
    {
        await suppliers.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    /// <summary>Deletes a supplier without purchase orders (409 otherwise). Admin only.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await suppliers.DeleteAsync(id, ct);
        return NoContent();
    }
}
