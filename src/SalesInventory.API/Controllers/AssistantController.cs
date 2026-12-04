using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SalesInventory.Api.Auth;
using SalesInventory.Application.Assistant;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Sales assistant (Week 9). Every endpoint needs login; chat endpoints are rate limited per user.</summary>
[ApiController]
[Authorize]
public class AssistantController(IChatService chat) : ControllerBase
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private AssistantCaller Caller => new(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
        User.IsInRole(AppRoles.Admin),
        User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.SalesStaff));

    /// <summary>Asks one question and returns the full answer (tool use + RAG). 400 if the question is too long.</summary>
    [HttpPost("api/assistant/ask")]
    [EnableRateLimiting(RateLimitPolicies.Chat)]
    public Task<AskResponseDto> Ask(AskRequestDto request, CancellationToken ct) => chat.AskAsync(Caller, request, ct);

    /// <summary>
    /// Streams the answer as Server-Sent Events: "start" {conversationId}, many "delta" {text},
    /// then "done" {conversationId, sources} or "error" {message}.
    /// </summary>
    [HttpPost("api/chat/stream")]
    [EnableRateLimiting(RateLimitPolicies.Chat)]
    public async Task Stream(ChatStreamRequestDto request, CancellationToken ct)
    {
        await using var events = chat.StreamAsync(Caller, request.ConversationId, request.Message, ct).GetAsyncEnumerator(ct);

        // Validation errors happen before the first event: let the middleware return a normal 400/404 ProblemDetails.
        if (!await events.MoveNextAsync())
            return;

        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no";
        try
        {
            do
            {
                var (name, payload) = events.Current switch
                {
                    AssistantStarted s => ("start", (object)new { conversationId = s.ConversationId }),
                    AssistantDelta d => ("delta", new { text = d.Text }),
                    AssistantDone x => ("done", new { conversationId = x.ConversationId, sources = x.Sources }),
                    _ => ("noop", new { })
                };
                await WriteEventAsync(name, payload, ct);
            } while (await events.MoveNextAsync());
        }
        catch (LlmException ex)
        {
            // Headers are already sent: report the error inside the stream.
            await WriteEventAsync("error", new { message = ex.Message }, CancellationToken.None);
        }
    }

    /// <summary>Messages of one of my conversations, oldest first (404 if missing or not mine).</summary>
    [HttpGet("api/chat/{conversationId:int}")]
    public Task<List<ChatMessageDto>> History(int conversationId, CancellationToken ct) =>
        chat.GetHistoryAsync(Caller.UserId, conversationId, ct);

    /// <summary>My recent conversations.</summary>
    [HttpGet("api/chat")]
    public Task<List<ChatConversationDto>> Conversations(CancellationToken ct) => chat.GetConversationsAsync(Caller.UserId, ct);

    /// <summary>Re-reads Knowledge/*.md|*.txt, chunks, embeds and stores them (Admin only).</summary>
    [HttpPost("api/assistant/ingest")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IngestionResultDto> Ingest(
        [FromServices] DocumentIngestionService ingestion, [FromServices] EmbeddingOptions options,
        [FromServices] IWebHostEnvironment env, CancellationToken ct) =>
        ingestion.IngestFolderAsync(Path.Combine(env.ContentRootPath, options.KnowledgeFolder), ct);

    private async Task WriteEventAsync(string name, object payload, CancellationToken ct)
    {
        await Response.WriteAsync($"event: {name}\ndata: {JsonSerializer.Serialize(payload, Json)}\n\n", ct);
        await Response.Body.FlushAsync(ct);
    }
}
