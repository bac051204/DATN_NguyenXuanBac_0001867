namespace SalesInventory.Domain.Entities;

/// <summary>A chunk of a knowledge document with its embedding vector (RAG).</summary>
public class KnowledgeChunk
{
    public int Id { get; set; }
    public string SourceTitle { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    /// <summary>float32 vector serialized as bytes.</summary>
    public byte[] Embedding { get; set; } = [];
    /// <summary>Provider/model that produced the vector; vectors of different providers are not comparable.</summary>
    public string EmbeddingProvider { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>One chat thread between a user and the sales assistant.</summary>
public class ChatConversation
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ChatMessage> Messages { get; set; } = new();
}

public class ChatMessage
{
    public const string UserRole = "user";
    public const string AssistantRole = "assistant";

    public int Id { get; set; }
    public int ConversationId { get; set; }
    public ChatConversation? Conversation { get; set; }
    /// <summary>"user" or "assistant".</summary>
    public string Role { get; set; } = UserRole;
    public string Content { get; set; } = string.Empty;
    public int? InputTokens { get; set; }
    public int? OutputTokens { get; set; }
    public DateTime CreatedAt { get; set; }
}
