namespace SalesInventory.Application.Assistant;

/// <summary>
/// Configuration section "Anthropic". ApiKey comes from user-secrets / environment only, never appsettings.json.
/// Model IDs live ONLY in <see cref="Models"/> (appsettings.json); code refers to tiers ("haiku", "sonnet", "opus").
/// </summary>
public class AssistantOptions
{
    public string? ApiKey { get; set; }
    public string BaseUrl { get; set; } = "https://api.anthropic.com/";
    public string ApiVersion { get; set; } = "2026-10-21";

    /// <summary>Default tier for answers.</summary>
    public string ModelTier { get; set; } = "sonnet";
    /// <summary>Optional cheaper tier for short questions; null = always use ModelTier.</summary>
    public string? ShortQuestionTier { get; set; }
    public int ShortQuestionMaxChars { get; set; } = 60;
    public Dictionary<string, ModelTierOptions> Models { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Upper bound of output tokens per model call (includes thinking).</summary>
    public int MaxTokens { get; set; } = 2048;
    /// <summary>Effort level sent in output_config; "low" suits short chat answers.</summary>
    public string Effort { get; set; } = "low";
    public int MaxQuestionLength { get; set; } = 2000;
    public int MaxToolRounds { get; set; } = 5;
    public int HistoryMessages { get; set; } = 10;
    public int RagTopK { get; set; } = 4;
    public int TimeoutSeconds { get; set; } = 120;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);

    public ModelTierOptions ResolveTier(string tier) =>
        Models.TryGetValue(tier, out var model) && !string.IsNullOrWhiteSpace(model.Id)
            ? model
            : throw new InvalidOperationException($"Model tier '{tier}' is not configured in Anthropic:Models.");
}

public class ModelTierOptions
{
    /// <summary>Exact model ID, see https://docs.claude.com for current names.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Send the server-side refusal fallback (fallbacks: "default") for this model.</summary>
    public bool UseRefusalFallback { get; set; }
}

/// <summary>Configuration section "Embeddings".</summary>
public class EmbeddingOptions
{
    /// <summary>"local" (offline hashed bag-of-words, default) or "voyage".</summary>
    public string Provider { get; set; } = "local";
    public string? VoyageApiKey { get; set; }
    public string VoyageModel { get; set; } = "voyage-3.5";
    /// <summary>Folder (relative to the API content root) with .md/.txt knowledge files.</summary>
    public string KnowledgeFolder { get; set; } = "Knowledge";
    public int ChunkSize { get; set; } = 500;
    public int ChunkOverlap { get; set; } = 100;
}
