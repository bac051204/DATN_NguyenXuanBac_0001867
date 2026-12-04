using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Sales orders: Admin and SalesStaff; cancelling a completed order is Admin only.</summary>
[ApiController]
[Route("api/sales-orders")]
[Authorize(Policy = AuthPolicies.CanSell)]
public class SalesOrdersController(ISalesOrderService orders) : ControllerBase
{
    private bool IsAdmin => User.IsInRole(AppRoles.Admin);

    /// <summary>Lists sales orders, newest first; SalesStaff only see their own (FR-BAN-22).</summary>
    [HttpGet]
    public Task<PagedResult<SalesOrderDto>> GetPage([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        orders.GetPageAsync(IsAdmin, page, pageSize, ct);

    /// <summary>Gets one sales order (404 if missing, 403 if another staff member's order).</summary>
    [HttpGet("{id:int}")]
    public Task<SalesOrderDto> GetById(int id, CancellationToken ct) => orders.GetByIdAsync(id, IsAdmin, ct);

    /// <summary>
    /// Creates a completed sale: deducts stock and writes Sale movements in one transaction.
    /// 409 with every short line if stock is insufficient; response includes low-stock warnings.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateSalesOrderResultDto>> Create(CreateSalesOrderDto dto, CancellationToken ct)
    {
        var result = await orders.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Order.Id }, result);
    }

    /// <summary>Invoice of the order as PDF (invoice-{id}.pdf); same visibility rule as GET by id.</summary>
    [HttpGet("{id:int}/invoice-pdf")]
    public async Task<IActionResult> InvoicePdf(int id, [FromServices] IInvoiceService invoices, CancellationToken ct)
    {
        var (content, fileName) = await invoices.GetInvoicePdfAsync(id, IsAdmin, ct);
        return File(content, "application/pdf", fileName);
    }

    /// <summary>Cancels a completed order and returns its stock (Admin only, reason of at least 5 characters).</summary>
    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<SalesOrderDto> Cancel(int id, CancelSalesOrderDto dto, CancellationToken ct) => orders.CancelAsync(id, dto, ct);
}
