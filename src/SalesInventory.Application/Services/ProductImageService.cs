using SalesInventory.Application.Common;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

/// <summary>Stores uploaded files; implemented in the API project (wwwroot on local disk).</summary>
public interface IFileStorage
{
    /// <returns>Public URL path of the saved file, e.g. "/uploads/products/{name}".</returns>
    Task<string> SaveAsync(string folder, string fileName, Stream content, CancellationToken ct = default);
    void DeleteIfExists(string urlPath);
}

public interface IProductImageService
{
    Task<string> UploadAsync(int productId, string fileName, string contentType, long length, Stream content, CancellationToken ct = default);
}

/// <summary>
/// Validates and stores a product image. Never trusts the client: content type, extension, size AND the
/// file signature (magic bytes) must all match an allowed image type; the stored name is a new GUID.
/// </summary>
public class ProductImageService(IRepository<Product> products, IFileStorage storage) : IProductImageService
{
    public const long MaxBytes = 2 * 1024 * 1024;
    public const string Folder = "products";

    private static readonly Dictionary<string, (string[] Extensions, byte[][] Signatures)> Allowed = new()
    {
        ["image/jpeg"] = ([".jpg", ".jpeg"], [[0xFF, 0xD8, 0xFF]]),
        ["image/png"] = ([".png"], [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]]),
        // WebP: "RIFF" .... "WEBP"; checked separately below.
        ["image/webp"] = ([".webp"], [[0x52, 0x49, 0x46, 0x46]])
    };

    public async Task<string> UploadAsync(int productId, string fileName, string contentType, long length, Stream content, CancellationToken ct = default)
    {
        var product = await products.GetByIdAsync(productId, ct)
                      ?? throw new NotFoundException($"Không tìm thấy sản phẩm {productId}.");

        if (length <= 0)
            throw new InvalidInputException("File ảnh rỗng.");
        if (length > MaxBytes)
            throw new InvalidInputException("Ảnh vượt quá dung lượng tối đa 2 MB.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!Allowed.TryGetValue(contentType.ToLowerInvariant(), out var rule) || !rule.Extensions.Contains(extension))
            throw new InvalidInputException("Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP (.jpg, .jpeg, .png, .webp).");

        // Read the whole (<= 2 MB) file once, then check its real signature.
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, ct);
        var bytes = buffer.ToArray();
        if (!MatchesSignature(contentType.ToLowerInvariant(), bytes, rule.Signatures))
            throw new InvalidInputException("Nội dung file không phải ảnh hợp lệ.");

        // Never use the client's file name: a random GUID + the validated extension.
        buffer.Position = 0;
        var url = await storage.SaveAsync(Folder, $"{Guid.NewGuid():N}{extension}", buffer, ct);

        var oldUrl = product.ImageUrl;
        product.ImageUrl = url;
        await products.SaveChangesAsync(ct);
        if (oldUrl is not null) storage.DeleteIfExists(oldUrl);
        return url;
    }

    private static bool MatchesSignature(string contentType, byte[] bytes, byte[][] signatures)
    {
        foreach (var signature in signatures)
        {
            if (!bytes.AsSpan().StartsWith(signature)) continue;
            return contentType != "image/webp" || (bytes.Length >= 12 && bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8));
        }
        return false;
    }
}
