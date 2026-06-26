using System.Text;
using System.Text.RegularExpressions;

namespace GluaMdlCompiler;

public static class GluaBlockParser
{
    private static readonly Regex StartMarker = new(
        @"^\s*//\s*glua:start\s+(?<signature>.+?)\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex EndMarker = new(
        @"^\s*//\s*glua:end\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex Signature = new(
        @"^\s*(?<name>[A-Za-z_][A-Za-z0-9_]*)\s*\((?<params>[^)]*)\)\s*$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex Parameter = new(
        @"^(?:[A-Za-z_][A-Za-z0-9_]*|\.\.\.)$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static GluaParseResult Parse(string qcText)
    {
        ArgumentNullException.ThrowIfNull(qcText);

        var cleanQc = new StringBuilder(qcText.Length);
        var blocks = new List<GluaBlock>();
        StringBuilder? body = null;
        string? currentName = null;
        string? currentParameters = null;
        var blockStartLine = 0;
        var lineNumber = 0;

        foreach (var line in EnumerateLines(qcText))
        {
            lineNumber++;
            var content = TrimLineEnding(line);

            var startMatch = StartMarker.Match(content);
            var endMatch = EndMarker.Match(content);

            if (body is null)
            {
                if (endMatch.Success)
                {
                    throw new GluaQcException("Found '// glua:end' without a matching '// glua:start'.", lineNumber);
                }

                if (startMatch.Success)
                {
                    var signature = ParseSignature(startMatch.Groups["signature"].Value, lineNumber);
                    currentName = signature.Name;
                    currentParameters = signature.Parameters;
                    body = new StringBuilder();
                    blockStartLine = lineNumber;
                    continue;
                }

                cleanQc.Append(line);
                continue;
            }

            if (startMatch.Success)
            {
                throw new GluaQcException("Nested GLua blocks are not supported.", lineNumber);
            }

            if (endMatch.Success)
            {
                blocks.Add(new GluaBlock(currentName!, currentParameters!, body.ToString(), blockStartLine));
                body = null;
                currentName = null;
                currentParameters = null;
                continue;
            }

            body.Append(line);
        }

        if (body is not null)
        {
            throw new GluaQcException("GLua block was not closed with '// glua:end'.", blockStartLine);
        }

        EnsureUniqueNames(blocks);
        return new GluaParseResult(cleanQc.ToString(), blocks);
    }

    private static (string Name, string Parameters) ParseSignature(string signature, int lineNumber)
    {
        var match = Signature.Match(signature);
        if (!match.Success)
        {
            throw new GluaQcException("Invalid GLua signature. Expected '// glua:start name(arg1, arg2)'.", lineNumber);
        }

        var parameters = NormalizeParameters(match.Groups["params"].Value, lineNumber);
        return (match.Groups["name"].Value, parameters);
    }

    private static string NormalizeParameters(string rawParameters, int lineNumber)
    {
        if (string.IsNullOrWhiteSpace(rawParameters))
        {
            return string.Empty;
        }

        var parts = rawParameters.Split(',', StringSplitOptions.None)
            .Select(part => part.Trim())
            .ToArray();

        for (var i = 0; i < parts.Length; i++)
        {
            var parameter = parts[i];
            if (parameter.Length == 0 || !Parameter.IsMatch(parameter))
            {
                throw new GluaQcException($"Invalid Lua parameter '{parameter}'.", lineNumber);
            }

            if (parameter == "..." && i != parts.Length - 1)
            {
                throw new GluaQcException("Lua varargs parameter '...' must be last.", lineNumber);
            }
        }

        return string.Join(", ", parts);
    }

    private static void EnsureUniqueNames(IEnumerable<GluaBlock> blocks)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var block in blocks)
        {
            if (!seen.Add(block.Name))
            {
                throw new GluaQcException($"Duplicate GLua function name '{block.Name}'.", block.StartLine);
            }
        }
    }

    private static IEnumerable<string> EnumerateLines(string text)
    {
        if (text.Length == 0)
        {
            yield break;
        }

        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var current = text[i];
            if (current != '\r' && current != '\n')
            {
                continue;
            }

            var end = i + 1;
            if (current == '\r' && end < text.Length && text[end] == '\n')
            {
                end++;
            }

            yield return text[start..end];
            start = end;
            i = end - 1;
        }

        if (start < text.Length)
        {
            yield return text[start..];
        }
    }

    private static string TrimLineEnding(string line)
    {
        return line.TrimEnd('\r', '\n');
    }
}
