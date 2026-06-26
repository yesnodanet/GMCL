namespace GluaMdlCompiler;

public static class KeyValuesInjector
{
    private const string KeyValuesDirective = "$keyvalues";
    private const string GluaMdlKey = "gluamdl";

    public static string Inject(string qcText, string gluaPayload, string? newline = null)
    {
        ArgumentNullException.ThrowIfNull(qcText);
        ArgumentNullException.ThrowIfNull(gluaPayload);

        newline ??= DetectNewLine(qcText);
        var blocks = FindKeyValuesBlocks(qcText);

        foreach (var block in blocks)
        {
            if (ContainsTopLevelKey(qcText, block, GluaMdlKey))
            {
                throw new GluaQcException("Existing $keyvalues already contains a 'gluamdl' block.", GetLineNumber(qcText, block.OpenBrace));
            }
        }

        if (blocks.Count == 0)
        {
            var prefix = qcText.Length > 0 && !qcText.EndsWith(newline, StringComparison.Ordinal)
                ? newline
                : string.Empty;

            return qcText
                + prefix
                + KeyValuesDirective
                + newline
                + "{"
                + newline
                + Indent(gluaPayload, "    ", newline)
                + newline
                + "}"
                + newline;
        }

        var insertion = newline + Indent(gluaPayload, "    ", newline) + newline;
        return qcText.Insert(blocks[0].CloseBrace, insertion);
    }

    public static string DetectNewLine(string text)
    {
        return text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
    }

    internal static IReadOnlyList<QcKeyValuesBlock> FindKeyValuesBlocks(string qcText)
    {
        var blocks = new List<QcKeyValuesBlock>();

        for (var i = 0; i < qcText.Length; i++)
        {
            if (StartsLineComment(qcText, i))
            {
                i = SkipLineComment(qcText, i);
                continue;
            }

            if (StartsBlockComment(qcText, i))
            {
                i = SkipBlockComment(qcText, i);
                continue;
            }

            if (qcText[i] == '"')
            {
                i = SkipQuoted(qcText, i);
                continue;
            }

            if (!MatchesDirective(qcText, i, KeyValuesDirective))
            {
                continue;
            }

            var openBrace = FindNextOpenBrace(qcText, i + KeyValuesDirective.Length);
            var closeBrace = FindMatchingBrace(qcText, openBrace);
            blocks.Add(new QcKeyValuesBlock(i, openBrace, closeBrace));
            i = closeBrace;
        }

        return blocks;
    }

    private static bool ContainsTopLevelKey(string text, QcKeyValuesBlock block, string expectedKey)
    {
        var depth = 1;

        for (var i = block.OpenBrace + 1; i < block.CloseBrace; i++)
        {
            if (StartsLineComment(text, i))
            {
                i = SkipLineComment(text, i);
                continue;
            }

            if (StartsBlockComment(text, i))
            {
                i = SkipBlockComment(text, i);
                continue;
            }

            var current = text[i];
            if (current == '"')
            {
                var value = ReadQuoted(text, i, out var end);
                if (depth == 1 && string.Equals(value, expectedKey, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                i = end;
                continue;
            }

            if (current == '{')
            {
                depth++;
                continue;
            }

            if (current == '}')
            {
                depth--;
                continue;
            }

            if (depth == 1 && IsBareWordStart(current))
            {
                var value = ReadBareWord(text, i, out var end);
                if (string.Equals(value, expectedKey, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                i = end;
            }
        }

        return false;
    }

    private static int FindNextOpenBrace(string text, int start)
    {
        for (var i = start; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                continue;
            }

            if (StartsLineComment(text, i))
            {
                i = SkipLineComment(text, i);
                continue;
            }

            if (StartsBlockComment(text, i))
            {
                i = SkipBlockComment(text, i);
                continue;
            }

            if (text[i] == '{')
            {
                return i;
            }

            throw new GluaQcException("'$keyvalues' must be followed by an opening '{'.", GetLineNumber(text, i));
        }

        throw new GluaQcException("'$keyvalues' must be followed by an opening '{'.", GetLineNumber(text, start));
    }

    private static int FindMatchingBrace(string text, int openBrace)
    {
        var depth = 0;

        for (var i = openBrace; i < text.Length; i++)
        {
            if (StartsLineComment(text, i))
            {
                i = SkipLineComment(text, i);
                continue;
            }

            if (StartsBlockComment(text, i))
            {
                i = SkipBlockComment(text, i);
                continue;
            }

            if (text[i] == '"')
            {
                i = SkipQuoted(text, i);
                continue;
            }

            if (text[i] == '{')
            {
                depth++;
                continue;
            }

            if (text[i] != '}')
            {
                continue;
            }

            depth--;
            if (depth == 0)
            {
                return i;
            }
        }

        throw new GluaQcException("Unclosed '$keyvalues' block.", GetLineNumber(text, openBrace));
    }

    private static bool MatchesDirective(string text, int start, string directive)
    {
        if (start + directive.Length > text.Length)
        {
            return false;
        }

        if (!text.AsSpan(start, directive.Length).Equals(directive.AsSpan(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var next = start + directive.Length;
        return next == text.Length || !IsBareWordStart(text[next]);
    }

    private static bool StartsLineComment(string text, int start)
    {
        return start + 1 < text.Length && text[start] == '/' && text[start + 1] == '/';
    }

    private static bool StartsBlockComment(string text, int start)
    {
        return start + 1 < text.Length && text[start] == '/' && text[start + 1] == '*';
    }

    private static int SkipLineComment(string text, int start)
    {
        for (var i = start; i < text.Length; i++)
        {
            if (text[i] == '\n')
            {
                return i;
            }
        }

        return text.Length - 1;
    }

    private static int SkipBlockComment(string text, int start)
    {
        for (var i = start + 2; i + 1 < text.Length; i++)
        {
            if (text[i] == '*' && text[i + 1] == '/')
            {
                return i + 1;
            }
        }

        return text.Length - 1;
    }

    private static int SkipQuoted(string text, int start)
    {
        _ = ReadQuoted(text, start, out var end);
        return end;
    }

    private static string ReadQuoted(string text, int start, out int end)
    {
        var value = new System.Text.StringBuilder();

        for (var i = start + 1; i < text.Length; i++)
        {
            if (text[i] == '\\' && i + 1 < text.Length)
            {
                value.Append(text[i + 1]);
                i++;
                continue;
            }

            if (text[i] == '"')
            {
                end = i;
                return value.ToString();
            }

            value.Append(text[i]);
        }

        end = text.Length - 1;
        return value.ToString();
    }

    private static string ReadBareWord(string text, int start, out int end)
    {
        var i = start;
        while (i < text.Length && IsBareWordPart(text[i]))
        {
            i++;
        }

        end = i - 1;
        return text[start..i];
    }

    private static bool IsBareWordStart(char value)
    {
        return char.IsLetterOrDigit(value) || value == '_' || value == '$';
    }

    private static bool IsBareWordPart(char value)
    {
        return IsBareWordStart(value) || value == '-' || value == '.';
    }

    private static string Indent(string value, string indent, string newline)
    {
        return indent + value.Replace(newline, newline + indent, StringComparison.Ordinal);
    }

    private static int GetLineNumber(string text, int index)
    {
        var line = 1;
        var limit = Math.Clamp(index, 0, text.Length);

        for (var i = 0; i < limit; i++)
        {
            if (text[i] == '\n')
            {
                line++;
            }
        }

        return line;
    }
}

internal readonly record struct QcKeyValuesBlock(int DirectiveStart, int OpenBrace, int CloseBrace);
