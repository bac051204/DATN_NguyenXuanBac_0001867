using System.Text.Json;
using System.Text.Json.Nodes;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Assistant;

/// <summary>Who is asking; tools apply the same permissions as the REST API.</summary>
public record AssistantCaller(string UserId, bool IsAdmin, bool CanSell);

/// <summary>
/// The three tools the model may call (Bài 51). Each maps to a .NET query over real data (EF Core, read-only).
/// Tools never return purchase price, average cost or customer details (FR-15, FR-50).
/// </summary>
public class AssistantToolExecutor(IRepository<Product> products, ISalesOrderRepository orders)
{
    private const int MaxMatches = 5;

    public static JsonArray Definitions() =>
    [
        Tool("get_stock",
            "Trả về số lượng tồn kho HIỆN TẠI của sản phẩm theo mã SKU hoặc tên (khớp một phần). Dùng mỗi khi người dùng hỏi còn bao nhiêu hàng.",
            "query", "Mã SKU (ví dụ DEMO-001) hoặc tên sản phẩm"),
        Tool("get_price",
            "Trả về GIÁ BÁN hiện tại (VND, chưa thuế) của sản phẩm theo mã SKU hoặc tên. Không có giá nhập hay giá vốn.",
            "query", "Mã SKU hoặc tên sản phẩm"),
        Tool("get_order_status",
            "Trả về trạng thái và tổng tiền của một đơn bán theo mã đơn dạng HD-yyyyMMdd-xxxx.",
            "order_code", "Mã đơn bán, ví dụ HD-20261122-0001"),
    ];

    private static JsonObject Tool(string name, string description, string param, string paramDescription) => new()
    {
        ["name"] = name,
        ["description"] = description,
        // Server-side validation is still applied below; strict keeps the model's arguments schema-valid.
        ["strict"] = true,
        ["eager_input_streaming"] = true,
        ["input_schema"] = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                [param] = new JsonObject { ["type"] = "string", ["description"] = paramDescription }
            },
            ["required"] = new JsonArray(param),
            ["additionalProperties"] = false
        }
    };

    /// <returns>(json result, isError)</returns>
    public async Task<(string Content, bool IsError)> ExecuteAsync(string name, JsonNode? input, AssistantCaller caller, CancellationToken ct)
    {
        if (input is JsonObject obj && obj.ContainsKey("__invalid_json"))
            return (Error("Tham số không phải JSON hợp lệ, hãy gọi lại tool."), true);

        return name switch
        {
            "get_stock" => await ProductLookup(Arg(input, "query"), includeStock: true, ct),
            "get_price" => await ProductLookup(Arg(input, "query"), includeStock: false, ct),
            "get_order_status" => await OrderStatus(Arg(input, "order_code"), caller, ct),
            _ => (Error($"Tool '{name}' không tồn tại."), true)
        };
    }

    private static string? Arg(JsonNode? input, string key)
    {
        try { return input?[key]?.GetValue<string>()?.Trim(); }
        catch (InvalidOperationException) { return null; }
    }

    private async Task<(string, bool)> ProductLookup(string? query, bool includeStock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length > 100)
            return (Error("Cần mã SKU hoặc tên sản phẩm (tối đa 100 ký tự)."), true);

        var upper = query.ToUpperInvariant();
        var matches = await products.ListAsync(p => p.Sku.ToUpper() == upper, ct);
        if (matches.Count == 0)
            matches = (await products.ListAsync(p => p.Name.Contains(query) || p.Sku.Contains(query), ct)).Take(MaxMatches).ToList();
        if (matches.Count == 0)
            return (JsonSerializer.Serialize(new { found = false, message = $"Không tìm thấy sản phẩm khớp '{query}'." }), false);

        object Row(Product p) => includeStock
            ? new { sku = p.Sku, name = p.Name, stock = p.StockQuantity, unit = p.Unit, isActive = p.IsActive }
            : new { sku = p.Sku, name = p.Name, salePrice = p.SalePrice, unit = p.Unit, isActive = p.IsActive };
        return (JsonSerializer.Serialize(new { found = true, products = matches.Select(Row) }), false);
    }

    private async Task<(string, bool)> OrderStatus(string? code, AssistantCaller caller, CancellationToken ct)
    {
        if (!caller.CanSell)
            return (Error("Vai trò của người dùng không được xem đơn bán."), true);
        if (string.IsNullOrWhiteSpace(code) || code.Length > 20)
            return (Error("Mã đơn không hợp lệ (dạng HD-yyyyMMdd-xxxx)."), true);

        var order = (await orders.ListAsync(o => o.Code == code.ToUpperInvariant(), ct)).FirstOrDefault();
        // Sales staff only see their own orders (FR-BAN-22); same answer as "not found" to avoid probing.
        if (order is null || (!caller.IsAdmin && order.CreatedByUserId != caller.UserId))
            return (JsonSerializer.Serialize(new { found = false, message = $"Không tìm thấy đơn {code} trong phạm vi bạn được xem." }), false);

        return (JsonSerializer.Serialize(new
        {
            found = true,
            code = order.Code,
            status = order.Status.ToString(),
            totalAmount = order.TotalAmount,
            orderDateUtc = order.OrderDate
        }), false);
    }

    private static string Error(string message) => JsonSerializer.Serialize(new { error = message });
}
