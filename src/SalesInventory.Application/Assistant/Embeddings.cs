using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace SalesInventory.Application.Assistant;

/// <summary>Turns text into a vector. Provider is chosen by configuration (Embeddings:Provider).</summary>
public interface IEmbeddingService
{
    /// <summary>Identifies provider + model; vectors from different providers must not be compared.</summary>
    string ProviderName { get; }
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
}

/// <summary>
/// Offline default: hashed bag-of-words (unigrams + bigrams, Vietnamese diacritics kept and also folded),
/// L2-normalised. No API key, deterministic, good enough for keyword-heavy policy questions.
/// Anthropic has no embeddings endpoint; for semantic search configure the "voyage" provider instead.
/// </summary>
public class LocalHashEmbeddingService : IEmbeddingService
{
    public const int Dimensions = 1024;

    public string ProviderName => "local-hash-v1";

    public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        var vector = new float[Dimensions];
        var tokens = Tokenize(text);
        for (var i = 0; i < tokens.Count; i++)
        {
            Add(vector, tokens[i], 1f);
            Add(vector, Fold(tokens[i]), 0.5f);
            if (i + 1 < tokens.Count) Add(vector, tokens[i] + " " + tokens[i + 1], 1.5f);
        }
        Normalize(vector);
        return Task.FromResult(vector);
    }

    private static List<string> Tokenize(string text)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        foreach (var ch in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch)) { current.Append(ch); continue; }
            if (current.Length > 1) tokens.Add(current.ToString());
            current.Clear();
        }
        if (current.Length > 1) tokens.Add(current.ToString());
        return tokens;
    }

    // "bảo hành" and "bao hanh" should still meet.
    private static string Fold(string token)
    {
        var normalized = token.Replace('đ', 'd').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString();
    }

    private static void Add(float[] vector, string token, float weight)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(token));
        var index = (int)(BitConverter.ToUInt32(hash, 0) % Dimensions);
        var sign = (hash[4] & 1) == 0 ? 1f : -1f;
        vector[index] += sign * weight;
    }

    internal static void Normalize(float[] vector)
    {
        var norm = MathF.Sqrt(vector.Sum(v => v * v));
        if (norm == 0) return;
        for (var i = 0; i < vector.Length; i++) vector[i] /= norm;
    }
}

public static class VectorMath
{
    public static byte[] ToBytes(float[] vector)
    {
        var bytes = new byte[vector.Length * sizeof(float)];
        Buffer.BlockCopy(vector, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    public static float[] FromBytes(byte[] bytes)
    {
        var vector = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, vector, 0, bytes.Length);
        return vector;
    }

    public static float Cosine(float[] a, float[] b)
    {
        if (a.Length != b.Length) return 0;
        float dot = 0, na = 0, nb = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }
        return na == 0 || nb == 0 ? 0 : dot / (MathF.Sqrt(na) * MathF.Sqrt(nb));
    }
}
