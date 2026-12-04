using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using SalesInventory.Application.Assistant;

namespace SalesInventory.Infrastructure.Assistant;

/// <summary>
/// Optional semantic embeddings via Voyage AI (Embeddings:Provider = "voyage"; key in user-secrets as
/// Embeddings:VoyageApiKey). Anthropic itself has no embeddings endpoint.
/// </summary>
public class VoyageEmbeddingService(IHttpClientFactory factory, EmbeddingOptions options) : IEmbeddingService
{
    public const string HttpClientName = "Voyage";

    public string ProviderName => $"voyage:{options.VoyageModel}";

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(options.VoyageApiKey))
            throw new LlmException("Chưa cấu hình khóa dịch vụ embeddings.", 503);

        using var request = new HttpRequestMessage(HttpMethod.Post, "v1/embeddings")
        {
            Content = JsonContent.Create(new { input = new[] { text }, model = options.VoyageModel })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.VoyageApiKey);
        using var response = await factory.CreateClient(HttpClientName).SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new LlmException("Dịch vụ embeddings tạm thời gặp lỗi.", 503);

        var json = await response.Content.ReadFromJsonAsync<JsonObject>(ct);
        var vector = json!["data"]![0]!["embedding"]!.AsArray().Select(v => v!.GetValue<float>()).ToArray();
        return vector;
    }
}
