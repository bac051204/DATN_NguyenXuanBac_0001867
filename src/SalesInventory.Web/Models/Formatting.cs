using System.Globalization;

namespace SalesInventory.Web.Models;

/// <summary>NFR-16: money as "1.234.567 ₫", dates as dd/MM/yyyy in Vietnam time.</summary>
public static class Formatting
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public static string Money(decimal value) => value.ToString("#,0", Vi) + " ₫";

    public static string Date(DateTime utc) => System.DateTime.SpecifyKind(utc, DateTimeKind.Utc).Add(VietnamOffset).ToString("dd/MM/yyyy", Vi);

    public static string DateTimeText(DateTime utc) =>
        System.DateTime.SpecifyKind(utc, DateTimeKind.Utc).Add(VietnamOffset).ToString("dd/MM/yyyy HH:mm", Vi);

    public static string Status(string status) => status switch
    {
        "Draft" => "Nháp",
        "Approved" => "Đã duyệt",
        "Completed" => "Hoàn tất",
        "Cancelled" => "Đã hủy",
        _ => status
    };
}
