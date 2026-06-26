using System.Text;

namespace GluaMdlCompiler.Tests;

public sealed class GluaBlockParserTests
{
    [Fact]
    public void Parse_ExtractsSingleBlockAndCleansQc()
    {
        const string qc = """
            $modelname "models/test.mdl"
            // glua:start hello(ply, value)
            print("Hello", ply, value)
            return true
            // glua:end
            $surfaceprop "metal"
            """;

        var result = GluaBlockParser.Parse(qc);

        Assert.Single(result.Blocks);
        Assert.Equal("hello", result.Blocks[0].Name);
        Assert.Equal("ply, value", result.Blocks[0].Parameters);
        Assert.Contains("return true", result.Blocks[0].Body);
        Assert.DoesNotContain("glua:start", result.CleanQc);
        Assert.DoesNotContain("print(\"Hello\"", result.CleanQc);
        Assert.Contains("$surfaceprop", result.CleanQc);
    }

    [Fact]
    public void Parse_ExtractsMultipleBlocks()
    {
        const string qc = """
            // glua:start first()
            return 1
            // glua:end
            // glua:start second(...)
            return ...
            // glua:end
            """;

        var result = GluaBlockParser.Parse(qc);

        Assert.Collection(
            result.Blocks,
            first => Assert.Equal("first", first.Name),
            second =>
            {
                Assert.Equal("second", second.Name);
                Assert.Equal("...", second.Parameters);
            });
    }

    [Fact]
    public void Parse_ThrowsForUnclosedBlock()
    {
        const string qc = """
            // glua:start hello()
            return true
            """;

        var exception = Assert.Throws<GluaQcException>(() => GluaBlockParser.Parse(qc));
        Assert.Contains("not closed", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsForNestedBlock()
    {
        const string qc = """
            // glua:start hello()
            // glua:start inner()
            return true
            // glua:end
            """;

        var exception = Assert.Throws<GluaQcException>(() => GluaBlockParser.Parse(qc));
        Assert.Contains("Nested", exception.Message);
    }

    [Fact]
    public void BuildLuaSource_WrapsBodyInFunction()
    {
        var block = new GluaBlock("hello", "ply", "return IsValid(ply)", 1);

        var source = block.BuildLuaSource();

        Assert.Equal("""
            return function(ply)
            return IsValid(ply)
            end
            """.TrimEnd(), source);
    }
}
