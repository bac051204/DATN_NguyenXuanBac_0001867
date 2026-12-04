using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using SalesInventory.Application.Assistant;

namespace SalesInventory.Infrastructure.Assistant;

/// <summary>
/// Calls the Anthropic Messages API from the backend with a named HttpClient ("Anthropic") and parses the
/// Server-Sent Events stream. Content blocks are rebuilt from the stream so the caller can send them back
/// unchanged (required for tool use and thinking blocks).
/// </summary>
public class AnthropicChatService(
    IHttpClientFactory factory,
    AssistantOptions options,
    ILogger<AnthropicChatService> logger) : ILlmClient
{
    public const string HttpClientName = "Anthropic";
    private const string FallbackBeta = "server-side-fallback-2026-07-01";

    public async IAsyncEnumerable<LlmEvent> StreamAsync(
        JsonObject request, bool useRefusalFallback, [EnumeratorCancellation] CancellationToken ct = default)
    {
        if (!options.IsConfigured)
            throw new LlmException("Trợ lý AI chưa được cấu hình (thiếu API key).", 503);

        request["stream"] = true;
        if (useRefusalFallback)
            request["fallbacks"] = "default";

        using var message = new HttpRequestMessage(HttpMethod.Post, "v1/messages")
        {
            Content = new StringContent(request.ToJsonString(), Encoding.UTF8, "application/json")
        };
        // The key is read from configuration at runtime and only ever placed in this header.
        message.Headers.Add("x-api-key", options.ApiKey);
        message.Headers.Add("anthropic-version", options.ApiVersion);
        if (useRefusalFallback)
            message.Headers.Add("anthropic-beta", FallbackBeta);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        HttpResponseMessage response;
        try
        {
            response = await factory.CreateClient(HttpClientName)
                .SendAsync(message, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Anthropic API unreachable");
            throw new LlmException("Không kết nối được dịch vụ AI, vui lòng thử lại sau.");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Anthropic API timeout");
            throw new LlmException("Dịch vụ AI phản hồi quá lâu, vui lòng thử lại.");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw await ToExceptionAsync(response, ct);

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var parser = new StreamAccumulator();

            string? eventName = null;
            var data = new StringBuilder();
            while (await reader.ReadLineAsync(ct) is { } line)
            {
                if (line.Length == 0)
                {
                    // Blank line = end of one SSE event.
                    if (data.Length > 0)
                    {
                        foreach (var evt in parser.Handle(eventName, data.ToString()))
                            yield return evt;
                    }
                    eventName = null;
                    data.Clear();
                    continue;
                }
                if (line.StartsWith("event:", StringComparison.Ordinal))
                    eventName = line[6..].Trim();
                else if (line.StartsWith("data:", StringComparison.Ordinal))
                    data.Append(line[5..].TrimStart());
            }
            if (data.Length > 0)
            {
                foreach (var evt in parser.Handle(eventName, data.ToString()))
                    yield return evt;
            }

            if (!parser.Completed)
                throw new LlmException("Kết nối tới dịch vụ AI bị ngắt giữa chừng, vui lòng thử lại.");
        }
    }

    private async Task<LlmException> ToExceptionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var status = (int)response.StatusCode;
        string? apiMessage = null;
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            apiMessage = doc.RootElement.GetProperty("error").GetProperty("message").GetString();
        }
        catch (Exception) { /* body is not the documented error shape */ }

        // Log the provider's message for operators; return a generic one to users.
        logger.LogWarning("Anthropic API returned {Status}: {Message}", status, apiMessage);
        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                new LlmException("Trợ lý AI chưa được cấu hình đúng (API key không hợp lệ).", 503),
            HttpStatusCode.TooManyRequests => new LlmException("Dịch vụ AI đang quá tải, vui lòng thử lại sau ít phút.", 503),
            (HttpStatusCode)529 => new LlmException("Dịch vụ AI đang quá tải, vui lòng thử lại sau ít phút.", 503),
            _ when status >= 500 => new LlmException("Dịch vụ AI tạm thời gặp lỗi, vui lòng thử lại sau.", 503),
            _ => new LlmException("Yêu cầu tới dịch vụ AI không hợp lệ.", 502)
        };
    }

    /// <summary>Rebuilds content blocks from stream events (text, thinking, tool_use, and any other block type).</summary>
    internal sealed class StreamAccumulator
    {
        private readonly Dictionary<int, JsonObject> _blocks = new();
        private readonly Dictionary<int, StringBuilder> _toolJson = new();
        private string? _stopReason;
        private string? _model;
        private int _inputTokens;
        private int _outputTokens;

        public bool Completed { get; private set; }

        public IEnumerable<LlmEvent> Handle(string? eventName, string data)
        {
            var node = JsonNode.Parse(data)?.AsObject();
            if (node is null) yield break;
            var type = node["type"]?.GetValue<string>() ?? eventName;

            switch (type)
            {
                case "message_start":
                    _model = node["message"]?["model"]?.GetValue<string>();
                    _inputTokens = node["message"]?["usage"]?["input_tokens"]?.GetValue<int>() ?? 0;
                    break;

                case "content_block_start":
                {
                    var index = node["index"]!.GetValue<int>();
                    var block = node["content_block"]!.DeepClone().AsObject();
                    if (block["type"]?.GetValue<string>() == "tool_use")
                        _toolJson[index] = new StringBuilder();
                    _blocks[index] = block;
                    break;
                }

                case "content_block_delta":
                {
                    var index = node["index"]!.GetValue<int>();
                    var delta = node["delta"]!;
                    var block = _blocks[index];
                    switch (delta["type"]?.GetValue<string>())
                    {
                        case "text_delta":
                            var text = delta["text"]!.GetValue<string>();
                            block["text"] = (block["text"]?.GetValue<string>() ?? "") + text;
                            yield return new LlmTextDelta(text);
                            break;
                        case "input_json_delta":
                            _toolJson[index].Append(delta["partial_json"]?.GetValue<string>());
                            break;
                        case "thinking_delta":
                            block["thinking"] = (block["thinking"]?.GetValue<string>() ?? "") + delta["thinking"]!.GetValue<string>();
                            break;
                        case "signature_delta":
                            block["signature"] = delta["signature"]!.GetValue<string>();
                            break;
                    }
                    break;
                }

                case "content_block_stop":
                {
                    var index = node["index"]!.GetValue<int>();
                    if (_toolJson.TryGetValue(index, out var json))
                    {
                        // Input may be truncated (max_tokens) or invalid: keep a marker, the executor reports it.
                        try { _blocks[index]["input"] = json.Length == 0 ? new JsonObject() : JsonNode.Parse(json.ToString()); }
                        catch (JsonException) { _blocks[index]["input"] = new JsonObject { ["__invalid_json"] = json.ToString() }; }
                    }
                    break;
                }

                case "message_delta":
                    _stopReason = node["delta"]?["stop_reason"]?.GetValue<string>() ?? _stopReason;
                    _outputTokens = node["usage"]?["output_tokens"]?.GetValue<int>() ?? _outputTokens;
                    break;

                case "message_stop":
                    Completed = true;
                    var content = new JsonArray();
                    foreach (var block in _blocks.OrderBy(b => b.Key))
                        content.Add(block.Value);
                    yield return new LlmCompleted(content, _stopReason, _model, _inputTokens, _outputTokens);
                    break;

                case "error":
                    throw new LlmException("Dịch vụ AI tạm thời gặp lỗi, vui lòng thử lại sau.", 503);
            }
        }
    }
}
