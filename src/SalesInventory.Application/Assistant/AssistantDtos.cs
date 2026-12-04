namespace SalesInventory.Application.Assistant;

public record AskRequestDto(string Question, int? ConversationId = null);

public record KnowledgeSourceDto(string SourceTitle, float Score);

public record AskResponseDto(string Answer, int ConversationId, List<KnowledgeSourceDto> Sources);

public record ChatStreamRequestDto(int? ConversationId, string Message);

public record ChatMessageDto(string Role, string Content, DateTime CreatedAt);

public record ChatConversationDto(int Id, string Title, DateTime UpdatedAt);

/// <summary>Events sent to the chat UI.</summary>
public abstract record AssistantEvent;
public record AssistantStarted(int ConversationId) : AssistantEvent;
public record AssistantDelta(string Text) : AssistantEvent;
public record AssistantDone(int ConversationId, List<KnowledgeSourceDto> Sources) : AssistantEvent;
