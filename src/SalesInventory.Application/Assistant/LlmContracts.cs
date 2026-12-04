using System.Text.Json.Nodes;

namespace SalesInventory.Application.Assistant;

/// <summary>Events produced while streaming one model call.</summary>
public abstract record LlmEvent;

/// <summary>A piece of visible answer text.</summary>
public record LlmTextDelta(string Text) : LlmEvent;

/// <summary>
/// The call finished. <see cref="Content"/> holds every content block exactly as the API produced it
/// (text, thinking, tool_use, ...) so it can be sent back unchanged in the next turn.
/// </summary>
public record LlmCompleted(JsonArray Content, string? StopReason, string? Model, int InputTokens, int OutputTokens) : LlmEvent;

/// <summary>Streams one Messages API call. Implemented in Infrastructure; the request body is built by the caller.</summary>
public interface ILlmClient
{
    IAsyncEnumerable<LlmEvent> StreamAsync(JsonObject request, bool useRefusalFallback, CancellationToken ct = default);
}

/// <summary>The LLM provider failed (network, 4xx/5xx, overloaded). Message is safe to show; never contains secrets.</summary>
public class LlmException(string message, int? statusCode = null) : Exception(message)
{
    public int? StatusCode { get; } = statusCode;
}
