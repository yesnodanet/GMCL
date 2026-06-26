namespace GluaMdlCompiler;

public static class StudioMdlLocator
{
    public static string Resolve(string? explicitPath)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath))
        {
            return ResolveExplicitPath(explicitPath);
        }

        var envPath = Environment.GetEnvironmentVariable("STUDIOMDL_PATH");
        if (!string.IsNullOrWhiteSpace(envPath))
        {
            return ResolveExplicitPath(envPath);
        }

        var fromPath = FindOnPath();
        if (fromPath is not null)
        {
            return fromPath;
        }

        throw new CliException("studiomdl was not found. Pass --studiomdl, set STUDIOMDL_PATH, or add studiomdl.exe to PATH.");
    }

    private static string ResolveExplicitPath(string rawPath)
    {
        var path = rawPath.Trim().Trim('"');
        var fullPath = Path.GetFullPath(path);

        if (!File.Exists(fullPath))
        {
            throw new CliException($"studiomdl was not found: {fullPath}");
        }

        return fullPath;
    }

    private static string? FindOnPath()
    {
        var pathValue = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(pathValue))
        {
            return null;
        }

        foreach (var directory in pathValue.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var fileName in CandidateFileNames())
            {
                var candidate = Path.Combine(directory.Trim(), fileName);
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }
            }
        }

        return null;
    }

    private static IEnumerable<string> CandidateFileNames()
    {
        yield return "studiomdl.exe";
        yield return "studiomdl";

        if (OperatingSystem.IsWindows())
        {
            yield return "studiomdl.cmd";
            yield return "studiomdl.bat";
        }
    }
}
