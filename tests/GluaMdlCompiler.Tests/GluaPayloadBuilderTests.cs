using System.Text;

namespace GluaMdlCompiler.Tests;

public sealed class GluaPayloadBuilderTests
{
    [Fact]
    public void Build_EncodesLuaSourceIntoChunks()
    {
        var block = new GluaBlock("hello", "ply", "print(ply)\nreturn true\n", 1);

        var payload = GluaPayloadBuilder.Build([block], "\n", chunkSize: 8);

        Assert.Contains("\"gluamdl\"", payload);
        Assert.Contains("\"hello\"", payload);
        Assert.Contains("\"chunk_count\"", payload);
        Assert.Contains("\"chunk_001\"", payload);
        Assert.Contains("\"chunk_002\"", payload);
    }

    [Fact]
    public void Build_PreservesDecodableSourceAcrossChunks()
    {
        var block = new GluaBlock("hello", "ply", "return IsValid(ply)\n", 1);
        var payload = GluaPayloadBuilder.Build([block], "\n", chunkSize: 12);
        var chunks = ExtractChunkValues(payload);
        var source = Encoding.UTF8.GetString(Convert.FromBase64String(string.Concat(chunks)));

        Assert.Contains("return function(ply)", source);
        Assert.Contains("return IsValid(ply)", source);
        Assert.EndsWith("end", source);
    }

    private static IEnumerable<string> ExtractChunkValues(string payload)
    {
        foreach (var line in payload.Split('\n'))
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("\"chunk_0", StringComparison.Ordinal))
            {
                continue;
            }

            var parts = trimmed.Split('"', StringSplitOptions.RemoveEmptyEntries);
            yield return parts[2];
        }
    }
}
