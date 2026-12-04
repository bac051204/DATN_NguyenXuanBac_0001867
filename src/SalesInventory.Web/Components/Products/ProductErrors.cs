using SalesInventory.Web.Services;

namespace SalesInventory.Web.Components.Products;

/// <summary>Turns API errors of the product endpoints into messages for the form.</summary>
public static class ProductErrors
{
    public static List<string> From(ApiException ex) => ex.StatusCode switch
    {
        400 => ex.AllMessages.ToList(),
        409 when ex.Message.Contains("SKU") => ["Mã SKU đã tồn tại"],
        409 => [ex.Message],
        403 => ["Bạn không có quyền sửa sản phẩm."],
        0 => [ex.Message],
        _ => ["Không thể lưu, vui lòng thử lại"]
    };
}
