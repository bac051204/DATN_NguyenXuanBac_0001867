using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Customers: Admin and SalesStaff create/read/update; only Admin deletes (SRS 3.2).</summary>
[ApiController]
[Route("api/customers")]
[Authorize(Policy = AuthPolicies.CanSell)]
public class CustomersController(ICustomerService customers) : ControllerBase
{
    /// <summary>Lists customers page by page; optional search by name or phone.</summary>
    [HttpGet]
    public Task<PagedResult<CustomerDto>> GetPage(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        customers.GetPageAsync(search, page, pageSize, ct);

    /// <summary>Gets one customer (404 if missing).</summary>
    [HttpGet("{id:int}")]
    public Task<CustomerDto> GetById(int id, CancellationToken ct) => customers.GetByIdAsync(id, ct);

    /// <summary>Creates a customer (400 invalid input, 409 phone already used).</summary>
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomerDto dto, CancellationToken ct)
    {
        var customer = await customers.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    /// <summary>Updates a customer.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerDto dto, CancellationToken ct)
    {
        await customers.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    /// <summary>Deletes a customer without sales orders (409 otherwise). Admin only.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await customers.DeleteAsync(id, ct);
        return NoContent();
    }
}
