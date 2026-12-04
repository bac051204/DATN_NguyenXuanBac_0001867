using Microsoft.AspNetCore.Identity;

namespace SalesInventory.Infrastructure.Identity;

/// <summary>Login account. Lives in Infrastructure because it depends on ASP.NET Core Identity.</summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
