using System.Text;

namespace GluaMdlCompiler;

public static class GluaPayloadBuilder
{
    public const int DefaultChunkSize = 768;

    public static string Build(
        IReadOnlyList<GluaBlock> blocks,
        string newline,
        int chunkSize = DefaultChunkSize)
    {
        ArgumentNullException.ThrowIfNull(blocks);

        if (blocks.Count == 0)
        {
            throw new ArgumentException("At least one GLua block is required.", nameof(blocks));
        }

        if (chunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSize), "Chunk size must be positive.");
        }

        var builder = new StringBuilder();

        AppendKey(builder, 0, "gluamdl", newline);
        AppendOpen(builder, 0, newline);
        AppendPair(builder, 1, "version", "1", newline);
        AppendKey(builder, 1, "functions", newline);
        AppendOpen(builder, 1, newline);

        foreach (var block in blocks)
        {
            var key = block.Name.ToLowerInvariant();
            var source = block.BuildLuaSource();
            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(source));
            var chunks = SplitChunks(encoded, chunkSize).ToArray();

            AppendKey(builder, 2, key, newline);
            AppendOpen(builder, 2, newline);
            AppendPair(builder, 3, "name", block.Name, newline);
            AppendPair(builder, 3, "realm", "shared", newline);
            AppendPair(builder, 3, "params", block.Parameters, newline);
            AppendPair(builder, 3, "chunk_count", chunks.Length.ToString(), newline);

            for (var i = 0; i < chunks.Length; i++)
            {
                AppendPair(builder, 3, $"chunk_{i + 1:000}", chunks[i], newline);
            }

            AppendClose(builder, 2, newline);
        }

        AppendClose(builder, 1, newline);
        AppendClose(builder, 0, newline: null);

        return builder.ToString();
    }

    private static IEnumerable<string> SplitChunks(string value, int chunkSize)
    {
        for (var offset = 0; offset < value.Length; offset += chunkSize)
        {
            var length = Math.Min(chunkSize, value.Length - offset);
            yield return value.Substring(offset, length);
        }
    }

    private static void AppendKey(StringBuilder builder, int depth, string key, string newline)
    {
        AppendIndent(builder, depth);
        builder.Append('"');
        builder.Append(Escape(key));
        builder.Append('"');
        builder.Append(newline);
    }

    private static void AppendPair(StringBuilder builder, int depth, string key, string value, string newline)
    {
        AppendIndent(builder, depth);
        builder.Append('"');
        builder.Append(Escape(key));
        builder.Append("\" \"");
        builder.Append(Escape(value));
        builder.Append('"');
        builder.Append(newline);
    }

    private static void AppendOpen(StringBuilder builder, int depth, string newline)
    {
        AppendIndent(builder, depth);
        builder.Append('{');
        builder.Append(newline);
    }

    private static void AppendClose(StringBuilder builder, int depth, string? newline)
    {
        AppendIndent(builder, depth);
        builder.Append('}');

        if (newline is not null)
        {
            builder.Append(newline);
        }
    }

    private static void AppendIndent(StringBuilder builder, int depth)
    {
        builder.Append(' ', depth * 4);
    }

    private static string Escape(string value)
    {
        return value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal);
    }
}
