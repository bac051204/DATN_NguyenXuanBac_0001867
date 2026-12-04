using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Api.Controllers;

/// <summary>Employee account management (UC-02). Admin only.</summary>
[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class UserAdminController(IUserAdminService users) : ControllerBase
{
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    /// <summary>Lists accounts with their roles and lock state.</summary>
    [HttpGet]
    public Task<List<UserDto>> GetAll() => users.GetUsersAsync();

    /// <summary>Creates an employee account with one initial role (409 if the email exists).</summary>
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
    {
        var user = await users.CreateUserAsync(dto);
        return StatusCode(StatusCodes.Status201Created, user);
    }

    /// <summary>Replaces the user's role (exactly one role, SRS FR-03).</summary>
    [HttpPut("{id}/roles")]
    public async Task<IActionResult> SetRoles(string id, SetRolesDto dto)
    {
        await users.SetRolesAsync(id, dto, CurrentUserId);
        return NoContent();
    }

    /// <summary>Disables the account; its existing tokens are rejected on the next request.</summary>
    [HttpPost("{id}/lock")]
    public async Task<IActionResult> Lock(string id)
    {
        await users.LockAsync(id, CurrentUserId);
        return NoContent();
    }

    /// <summary>Re-enables a locked account.</summary>
    [HttpPost("{id}/unlock")]
    public async Task<IActionResult> Unlock(string id)
    {
        await users.UnlockAsync(id);
        return NoContent();
    }

    /// <summary>Sets a new password (reset token generated server-side).</summary>
    [HttpPost("{id}/reset-password")]
    public async Task<IActionResult> ResetPassword(string id, ResetPasswordDto dto)
    {
        await users.ResetPasswordAsync(id, dto);
        return NoContent();
    }
}
