using System.ComponentModel.DataAnnotations;

namespace SalesInventory.Web.Components.Products;

/// <summary>Form model shared by create and edit. Messages are shown under each field.</summary>
public class ProductFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã SKU là bắt buộc.")]
    [RegularExpression(@"^[A-Z0-9-]{3,32}$", ErrorMessage = "SKU gồm 3-32 ký tự A-Z, 0-9 hoặc '-'.")]
    public string Sku { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int CategoryId { get; set; }

    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Giá bán phải lớn hơn 0.")]
    public decimal SalePrice { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Giá nhập không được âm.")]
    public decimal PurchasePrice { get; set; }

    /// <summary>Opening stock, only used when creating.</summary>
    [Range(0, 1_000_000, ErrorMessage = "Tồn đầu kỳ không được âm.")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Đơn vị tính là bắt buộc.")]
    [StringLength(20, ErrorMessage = "Đơn vị tính tối đa 20 ký tự.")]
    public string Unit { get; set; } = "Cái";

    [Range(0, 1_000_000, ErrorMessage = "Ngưỡng tồn tối thiểu không được âm.")]
    public int ReorderLevel { get; set; }

    [StringLength(2000, ErrorMessage = "Mô tả tối đa 2000 ký tự.")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SalePrice < PurchasePrice)
            yield return new ValidationResult("Giá bán không được nhỏ hơn giá nhập.", [nameof(SalePrice)]);
    }
}
