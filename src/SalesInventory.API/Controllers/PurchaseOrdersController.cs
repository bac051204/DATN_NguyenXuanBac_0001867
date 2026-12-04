using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Purchase orders ("phiếu nhập"): Admin and WarehouseManager (SRS 3.2).</summary>
[ApiController]
[Route("api/purchase-orders")]
[Authorize(Policy = AuthPolicies.CanManageInventory)]
public class PurchaseOrdersController(IPurchaseOrderService orders) : ControllerBase
{
    /// <summary>Lists purchase orders, newest first.</summary>
    [HttpGet]
    public Task<List<PurchaseOrderDto>> GetAll(CancellationToken ct) => orders.GetAllAsync(ct);

    /// <summary>Gets one purchase order with its lines (404 if missing).</summary>
    [HttpGet("{id:int}")]
    public Task<PurchaseOrderDto> GetById(int id, CancellationToken ct) => orders.GetByIdAsync(id, ct);

    /// <summary>Creates a Draft purchase order; stock is not changed until approval.</summary>
    [HttpPost]
    public async Task<ActionResult<PurchaseOrderDto>> Create(CreatePurchaseOrderDto dto, CancellationToken ct)
    {
        var order = await orders.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>Replaces supplier, date, note and lines of a Draft order (409 otherwise).</summary>
    [HttpPut("{id:int}")]
    public Task<PurchaseOrderDto> Update(int id, UpdatePurchaseOrderDto dto, CancellationToken ct) =>
        orders.UpdateAsync(id, dto, ct);

    /// <summary>Approves a Draft order: adds stock and writes Import movements in one transaction (409 if not Draft).</summary>
    [HttpPost("{id:int}/approve")]
    public Task<PurchaseOrderDto> Approve(int id, CancellationToken ct) => orders.ApproveAsync(id, ct);

    /// <summary>Cancels an order. Cancelling an Approved order reverses its stock and is Admin only (FR-27).</summary>
    [HttpPost("{id:int}/cancel")]
    public Task<PurchaseOrderDto> Cancel(int id, CancellationToken ct) =>
        orders.CancelAsync(id, User.IsInRole(AppRoles.Admin), ct);
}
