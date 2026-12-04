using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Domain;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Api.Controllers;

/// <summary>Category CRUD; the controller only talks to <see cref="ICategoryService"/>.</summary>
[ApiController]
[Route("api/categories")]
[Authorize] // GET: any logged-in role (SRS 3.2: R for everyone)
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    /// <summary>Lists all categories.</summary>
    [HttpGet]
    public Task<List<CategoryDto>> GetAll(CancellationToken ct) => categories.GetCategoriesAsync(ct);

    /// <summary>Gets one category by id (404 if missing).</summary>
    [HttpGet("{id:int}")]
    public Task<CategoryDto> GetById(int id, CancellationToken ct) => categories.GetCategoryAsync(id, ct);

    /// <summary>Creates a category.</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)] // SRS 3.2: only Admin creates/updates/deletes catalogue data
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto, CancellationToken ct)
    {
        var category = await categories.CreateCategoryAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    /// <summary>Updates a category (404 if missing).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto, CancellationToken ct)
    {
        await categories.UpdateCategoryAsync(id, dto, ct);
        return NoContent();
    }

    /// <summary>Deletes a category (404 if missing, 409 if it still has products).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await categories.DeleteCategoryAsync(id, ct);
        return NoContent();
    }
}
