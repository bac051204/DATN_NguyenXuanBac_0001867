using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalesInventory.Web.Services;

/// <summary>Error returned by the API (ProblemDetails) or a network failure (StatusCode 0).</summary>
public class ApiException(int statusCode, string message, IReadOnlyDictionary<string, string[]>? errors = null)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors ?? new Dictionary<string, string[]>();

    /// <summary>Every validation message, or the title when there are none.</summary>
    public IEnumerable<string> AllMessages => Errors.Count > 0 ? Errors.Values.SelectMany(v => v) : [Message];
}

/// <summary>Typed client used by every page; wraps the named HttpClient "ApiClient".</summary>
public interface IApiClient
{
    Task<T> GetAsync<T>(string url, CancellationToken ct = default);
    Task<TResponse> PostAsync<TResponse>(string url, object? body, CancellationToken ct = default);
    Task PostAsync(string url, object? body, CancellationToken ct = default);
    Task PutAsync(string url, object body, CancellationToken ct = default);
    Task DeleteAsync(string url, CancellationToken ct = default);
    /// <summary>Downloads a file (PDF, Excel) as raw bytes.</summary>
    Task<byte[]> GetBytesAsync(string url, CancellationToken ct = default);
    /// <summary>POSTs a body and reads a Server-Sent Events response as (event name, JSON data) pairs.</summary>
    IAsyncEnumerable<(string Event, JsonElement Data)> StreamEventsAsync(string url, object body, CancellationToken ct = default);
}

public class ApiClient(IHttpClientFactory factory, ILogger<ApiClient> logger) : IApiClient
{
    public const string Name = "ApiClient";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public Task<T> GetAsync<T>(string url, CancellationToken ct = default) =>
        SendAsync<T>(c => c.GetAsync(url, ct), ct);

    public Task<TResponse> PostAsync<TResponse>(string url, object? body, CancellationToken ct = default) =>
        SendAsync<TResponse>(c => c.PostAsJsonAsync(url, body, Json, ct), ct);

    public Task PostAsync(string url, object? body, CancellationToken ct = default) =>
        SendAsync<object?>(c => c.PostAsJsonAsync(url, body, Json, ct), ct, readBody: false);

    public Task PutAsync(string url, object body, CancellationToken ct = default) =>
        SendAsync<object?>(c => c.PutAsJsonAsync(url, body, Json, ct), ct, readBody: false);

    public Task DeleteAsync(string url, CancellationToken ct = default) =>
        SendAsync<object?>(c => c.DeleteAsync(url, ct), ct, readBody: false);

    public async IAsyncEnumerable<(string Event, JsonElement Data)> StreamEventsAsync(
        string url, object body, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body, options: Json) };
        HttpResponseMessage response;
        try
        {
            // ResponseHeadersRead: start reading as soon as the first event arrives instead of buffering it all.
            response = await factory.CreateClient(Name).SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "API unreachable");
            throw new ApiException(0, "Không kết nối được máy chủ, vui lòng thử lại.");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode) throw await ToExceptionAsync(response, ct);
            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream);
            string eventName = "message";
            while (await reader.ReadLineAsync(ct) is { } line)
            {
                if (line.StartsWith("event:", StringComparison.Ordinal)) eventName = line[6..].Trim();
                else if (line.StartsWith("data:", StringComparison.Ordinal))
                {
                    using var doc = JsonDocument.Parse(line[5..].Trim());
                    yield return (eventName, doc.RootElement.Clone());
                }
                else if (line.Length == 0) eventName = "message";
            }
        }
    }

    public async Task<byte[]> GetBytesAsync(string url, CancellationToken ct = default)
    {
        HttpResponseMessage response;
        try { response = await factory.CreateClient(Name).GetAsync(url, ct); }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "API unreachable");
            throw new ApiException(0, "Không kết nối được máy chủ, vui lòng thử lại.");
        }
        using (response)
        {
            if (!response.IsSuccessStatusCode) throw await ToExceptionAsync(response, ct);
            return await response.Content.ReadAsByteArrayAsync(ct);
        }
    }

    private async Task<T> SendAsync<T>(Func<HttpClient, Task<HttpResponseMessage>> send, CancellationToken ct, bool readBody = true)
    {
        HttpResponseMessage response;
        try
        {
            response = await send(factory.CreateClient(Name));
        }
        catch (HttpRequestException ex)
        {
            // Network failure: friendly message, details only in the server log.
            logger.LogWarning(ex, "API unreachable");
            throw new ApiException(0, "Không kết nối được máy chủ, vui lòng thử lại.");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "API timeout");
            throw new ApiException(0, "Máy chủ phản hồi quá lâu, vui lòng thử lại.");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw await ToExceptionAsync(response, ct);
            if (!readBody || response.StatusCode == HttpStatusCode.NoContent)
                return default!;
            return (await response.Content.ReadFromJsonAsync<T>(Json, ct))!;
        }
    }

    private static async Task<ApiException> ToExceptionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var status = (int)response.StatusCode;
        var fallback = status switch
        {
            401 => "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.",
            403 => "Bạn không có quyền thực hiện thao tác này.",
            404 => "Không tìm thấy dữ liệu.",
            >= 500 => "Máy chủ gặp lỗi, vui lòng thử lại sau.",
            _ => "Yêu cầu không hợp lệ."
        };
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<Problem>(Json, ct);
            var errors = problem?.Errors ?? new Dictionary<string, string[]>();
            // 5xx: never show server internals to the user.
            var title = status >= 500 || string.IsNullOrWhiteSpace(problem?.Title) ? fallback : problem!.Title!;
            return new ApiException(status, title, errors);
        }
        catch (JsonException)
        {
            return new ApiException(status, fallback);
        }
        catch (NotSupportedException)
        {
            return new ApiException(status, fallback);
        }
    }

    private record Problem(string? Title, int? Status, Dictionary<string, string[]>? Errors);
}
