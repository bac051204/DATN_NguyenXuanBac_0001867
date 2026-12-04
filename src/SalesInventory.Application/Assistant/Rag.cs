using System.Text;
using Microsoft.Extensions.Logging;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Assistant;

public record KnowledgeSearchResult(string SourceTitle, string Content, float Score);

public record IngestionResultDto(int Documents, int Chunks, string Provider);

/// <summary>Reads Knowledge/*.md|*.txt, splits into overlapping chunks, embeds and stores them.</summary>
public class DocumentIngestionService(
    IRepository<KnowledgeChunk> chunks,
    IEmbeddingService embeddings,
    EmbeddingOptions options,
    TimeProvider clock,
    ILogger<DocumentIngestionService> logger)
{
    /// <summary>Idempotent: chunks of a document are replaced each time it is ingested.</summary>
    public async Task<IngestionResultDto> IngestFolderAsync(string folder, CancellationToken ct = default)
    {
        if (!Directory.Exists(folder))
            throw new Common.InvalidInputException($"Không tìm thấy thư mục tài liệu '{Path.GetFileName(folder)}'.");

        var files = Directory.EnumerateFiles(folder)
            .Where(f => f.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f)
            .ToList();

        var total = 0;
        foreach (var file in files)
        {
            var title = Path.GetFileNameWithoutExtension(file);
            var text = await File.ReadAllTextAsync(file, Encoding.UTF8, ct);
            foreach (var old in await chunks.ListAsync(c => c.SourceTitle == title, ct))
                chunks.Delete(old);

            foreach (var piece in Split(text, options.ChunkSize, options.ChunkOverlap))
            {
                await chunks.AddAsync(new KnowledgeChunk
                {
                    SourceTitle = title,
                    Content = piece,
                    Embedding = VectorMath.ToBytes(await embeddings.EmbedAsync(piece, ct)),
                    EmbeddingProvider = embeddings.ProviderName,
                    CreatedAt = clock.GetUtcNow().UtcDateTime
                }, ct);
                total++;
            }
        }
        await chunks.SaveChangesAsync(ct);
        logger.LogInformation("Ingested {Documents} documents into {Chunks} chunks with {Provider}", files.Count, total, embeddings.ProviderName);
        return new IngestionResultDto(files.Count, total, embeddings.ProviderName);
    }

    /// <summary>~size characters per chunk, cut at a paragraph/sentence/space boundary, with overlap.</summary>
    public static List<string> Split(string text, int size, int overlap)
    {
        var clean = text.Replace("\r\n", "\n").Trim();
        var result = new List<string>();
        var start = 0;
        while (start < clean.Length)
        {
            var end = Math.Min(start + size, clean.Length);
            if (end < clean.Length)
            {
                var window = clean[start..end];
                var cut = new[] { window.LastIndexOf("\n\n", StringComparison.Ordinal), window.LastIndexOf(". ", StringComparison.Ordinal), window.LastIndexOf(' ') }
                    .FirstOrDefault(i => i > size / 2);
                if (cut > 0) end = start + cut + 1;
            }
            var piece = clean[start..end].Trim();
            if (piece.Length > 0) result.Add(piece);
            if (end >= clean.Length) break;
            start = Math.Max(end - overlap, start + 1);
            // Do not start in the middle of a word.
            while (start < clean.Length && start > 0 && !char.IsWhiteSpace(clean[start - 1])) start++;
        }
        return result;
    }
}

/// <summary>Finds the chunks most similar to a question (cosine similarity, in memory: the corpus is small).</summary>
public class RagRetriever(IRepository<KnowledgeChunk> chunks, IEmbeddingService embeddings)
{
    public const float MinScore = 0.05f;

    public async Task<List<KnowledgeSearchResult>> SearchAsync(string query, int topK, CancellationToken ct = default)
    {
        var all = await chunks.ListAsync(c => c.EmbeddingProvider == embeddings.ProviderName, ct);
        if (all.Count == 0) return [];
        var q = await embeddings.EmbedAsync(query, ct);
        return all
            .Select(c => new KnowledgeSearchResult(c.SourceTitle, c.Content, VectorMath.Cosine(q, VectorMath.FromBytes(c.Embedding))))
            .Where(r => r.Score >= MinScore)
            .OrderByDescending(r => r.Score)
            .Take(topK)
            .ToList();
    }
}
