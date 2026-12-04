using Microsoft.AspNetCore.Authorization;
using SalesInventory.Domain;

namespace SalesInventory.Api.Auth;

/// <summary>
/// Named authorization policies.
/// Roles vs Policy: [Authorize(Roles = "A,B")] hard-codes the role list on each endpoint;
/// a policy gives the rule a name, is defined once here, and can later grow beyond roles
/// (claims, custom requirements) without touching every controller.
/// </summary>
public static class AuthPolicies
{
    public const string AdminOnly = nameof(AdminOnly);
    /// <summary>Stock in/out/adjust: Admin or WarehouseManager (SRS 3.2 "Tồn kho, kiểm kê").</summary>
    public const string CanManageInventory = nameof(CanManageInventory);
    /// <summary>Sales orders: Admin or SalesStaff (SRS 3.2 "Đơn bán").</summary>
    public const string CanSell = nameof(CanSell);

    public static void Configure(AuthorizationOptions o)
    {
        o.AddPolicy(AdminOnly, p => p.RequireRole(AppRoles.Admin));
        o.AddPolicy(CanManageInventory, p => p.RequireRole(AppRoles.Admin, AppRoles.WarehouseManager));
        o.AddPolicy(CanSell, p => p.RequireRole(AppRoles.Admin, AppRoles.SalesStaff));

        // Secure by default: any endpoint without [AllowAnonymous] - and every plain [Authorize] - requires a
        // logged-in user WITH one of the three roles. A self-registered account has no role until an Admin
        // assigns one, so it cannot read business data or use the (paid) AI assistant (security review S-01).
        var staffOnly = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole(AppRoles.All.ToArray())
            .Build();
        o.DefaultPolicy = staffOnly;
        o.FallbackPolicy = staffOnly;
    }
}
