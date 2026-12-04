namespace SalesInventory.Domain;

/// <summary>
/// The only three role names in the system. Role checks are case-sensitive,
/// so always reference these constants instead of typing the strings.
/// </summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string WarehouseManager = "WarehouseManager";
    public const string SalesStaff = "SalesStaff";

    public static readonly IReadOnlyList<string> All = [Admin, WarehouseManager, SalesStaff];
}
