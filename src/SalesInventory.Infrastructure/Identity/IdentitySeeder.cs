using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SalesInventory.Domain;

namespace SalesInventory.Infrastructure.Identity;

public static class IdentitySeeder
{
    /// <summary>
    /// Idempotent: creates the three roles if missing, and a bootstrap Admin if
    /// SeedAdmin:Email / SeedAdmin:Password are configured (user-secrets or environment, never appsettings.json).
    /// </summary>
    public static async Task SeedIdentityAsync(this IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeeder));

        foreach (var role in AppRoles.All)
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;
        if (await users.FindByEmailAsync(email) is not null)
            return;

        var admin = new ApplicationUser { UserName = email, Email = email, FullName = "Quản trị viên", EmailConfirmed = true };
        var result = await users.CreateAsync(admin, password);
        if (result.Succeeded)
        {
            await users.AddToRoleAsync(admin, AppRoles.Admin);
            logger.LogInformation("Seeded bootstrap Admin account {Email}", email);
        }
        else
        {
            // Never log the password; only the reason codes.
            logger.LogWarning("Could not seed Admin account: {Errors}", string.Join(", ", result.Errors.Select(e => e.Code)));
        }
    }
}
