namespace GluaMdlCompiler;

public static class RuntimeLoaderInstaller
{
    private static readonly string[] LoaderSegments = ["runtime", "lua", "autorun", "glua_model.lua"];

    public static string Install(string addonPath)
    {
        var root = Path.GetFullPath(addonPath);
        var source = FindLoaderSource();
        var destination = Path.Combine(root, "lua", "autorun", "glua_model.lua");

        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(source, destination, overwrite: true);
        return destination;
    }

    private static string FindLoaderSource()
    {
        foreach (var root in CandidateRoots())
        {
            var candidate = Path.Combine([root, .. LoaderSegments]);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new CliException("Could not find bundled runtime/lua/autorun/glua_model.lua.", exitCode: 1);
    }

    private static IEnumerable<string> CandidateRoots()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var directory = new DirectoryInfo(start);
            while (directory is not null)
            {
                yield return directory.FullName;
                directory = directory.Parent;
            }
        }
    }
}
