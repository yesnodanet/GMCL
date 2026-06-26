namespace GluaMdlCompiler.Tests;

public sealed class KeyValuesInjectorTests
{
    [Fact]
    public void Inject_AppendsKeyValuesWhenNoneExists()
    {
        const string qc = "$modelname \"models/test.mdl\"\n";
        const string payload = """
            "gluamdl"
            {
                "version" "1"
            }
            """;

        var result = KeyValuesInjector.Inject(qc, payload, "\n");

        Assert.Contains("$keyvalues", result);
        Assert.Contains("\"gluamdl\"", result);
    }

    [Fact]
    public void Inject_MergesIntoExistingKeyValues()
    {
        const string qc = """
            $modelname "models/test.mdl"
            $keyvalues
            {
                "prop_data"
                {
                    "base" "Metal.Small"
                }
            }
            """;
        const string payload = """
            "gluamdl"
            {
                "version" "1"
            }
            """;

        var result = KeyValuesInjector.Inject(qc, payload, "\n");

        Assert.Contains("\"prop_data\"", result);
        Assert.Contains("\"gluamdl\"", result);
        Assert.Equal(1, result.Split("$keyvalues").Length - 1);
    }

    [Fact]
    public void Inject_ThrowsWhenGluaMdlAlreadyExists()
    {
        const string qc = """
            $keyvalues
            {
                "gluamdl"
                {
                    "version" "1"
                }
            }
            """;

        var exception = Assert.Throws<GluaQcException>(() => KeyValuesInjector.Inject(qc, "\"gluamdl\"\n{\n}", "\n"));
        Assert.Contains("already contains", exception.Message);
    }
}
