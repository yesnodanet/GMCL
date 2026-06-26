using System.Text;

namespace GluaMdlCompiler;

public sealed record GluaBlock(string Name, string Parameters, string Body, int StartLine)
{
    public string BuildLuaSource()
    {
        var builder = new StringBuilder();
        builder.Append("return function(");
        builder.Append(Parameters);
        builder.Append(")\n");
        builder.Append(Body);

        if (Body.Length > 0 && !Body.EndsWith('\n'))
        {
            builder.Append('\n');
        }

        builder.Append("end");
        return builder.ToString();
    }
}

public sealed record GluaParseResult(string CleanQc, IReadOnlyList<GluaBlock> Blocks);

public sealed class GluaQcException : Exception
{
    public GluaQcException(string message, int lineNumber)
        : base($"QC line {lineNumber}: {message}")
    {
        LineNumber = lineNumber;
    }

    public int LineNumber { get; }
}
