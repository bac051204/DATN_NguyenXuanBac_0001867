using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Infrastructure.Identity;

/// <summary>Account management through UserManager only; no raw SQL against the Identity tables.</summary>
public class UserAdminService(UserManager<ApplicationUser> users, SalesInventory.Infrastructure.Persistence.AppDbContext db) : IUserAdminService
{
    public async Task<List<UserDto>> GetUsersAsync()
    {
        var all = await users.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        // Roles of every user in ONE query instead of GetRolesAsync per user (N+1).
        var roles = await (from ur in db.UserRoles
                           join r in db.Roles on ur.RoleId equals r.Id
                           select new { ur.UserId, r.Name }).AsNoTracking().ToListAsync();
        var rolesByUser = roles.ToLookup(x => x.UserId, x => x.Name!);
        return all.Select(u => new UserDto(u.Id, u.Email ?? string.Empty, u.FullName, rolesByUser[u.Id].ToList(),
            u.LockoutEnd > DateTimeOffset.UtcNow, u.LockoutEnd)).ToList();
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        EnsureValidRole(dto.Role);
        var user = new ApplicationUser { UserName = dto.Email.Trim(), Email = dto.Email.Trim(), FullName = dto.FullName.Trim() };
        (await users.CreateAsync(user, dto.TemporaryPassword)).ThrowIfFailed();
        (await users.AddToRoleAsync(user, dto.Role)).ThrowIfFailed();
        return await ToDtoAsync(user);
    }

    public async Task SetRolesAsync(string id, SetRolesDto dto, string currentUserId)
    {
        var user = await FindAsync(id);
        foreach (var role in dto.Roles) EnsureValidRole(role);
        if (id == currentUserId && !dto.Roles.Contains(AppRoles.Admin))
            throw new BusinessRuleException("Không thể tự gỡ vai trò Admin của chính mình.");

        var current = await users.GetRolesAsync(user);
        (await users.RemoveFromRolesAsync(user, current.Except(dto.Roles))).ThrowIfFailed();
        (await users.AddToRolesAsync(user, dto.Roles.Except(current))).ThrowIfFailed();
        // Invalidate cached identity info; existing tokens are re-checked on each request (see Program.cs).
        await users.UpdateSecurityStampAsync(user);
    }

    public async Task LockAsync(string id, string currentUserId)
    {
        if (id == currentUserId)
            throw new BusinessRuleException("Không thể tự khóa tài khoản của chính mình.");
        var user = await FindAsync(id);
        (await users.SetLockoutEnabledAsync(user, true)).ThrowIfFailed();
        // "Far future" lock = account disabled until an Admin unlocks it.
        (await users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue)).ThrowIfFailed();
    }

    public async Task UnlockAsync(string id)
    {
        var user = await FindAsync(id);
        (await users.SetLockoutEndDateAsync(user, null)).ThrowIfFailed();
        (await users.ResetAccessFailedCountAsync(user)).ThrowIfFailed();
    }

    public async Task ResetPasswordAsync(string id, ResetPasswordDto dto)
    {
        var user = await FindAsync(id);
        var token = await users.GeneratePasswordResetTokenAsync(user);
        (await users.ResetPasswordAsync(user, token, dto.NewPassword)).ThrowIfFailed();
    }

    private async Task<ApplicationUser> FindAsync(string id) =>
        await users.FindByIdAsync(id) ?? throw new NotFoundException($"Không tìm thấy người dùng {id}.");

    private static void EnsureValidRole(string role)
    {
        // Ordinal comparison: role names are case-sensitive by contract.
        if (!AppRoles.All.Contains(role, StringComparer.Ordinal))
            throw new InvalidInputException(
                $"Vai trò '{role}' không hợp lệ. Chỉ chấp nhận: {string.Join(", ", AppRoles.All)}.");
    }

    private async Task<UserDto> ToDtoAsync(ApplicationUser u) => new(
        u.Id, u.Email ?? string.Empty, u.FullName, (await users.GetRolesAsync(u)).ToList(),
        u.LockoutEnd > DateTimeOffset.UtcNow, u.LockoutEnd);
}
