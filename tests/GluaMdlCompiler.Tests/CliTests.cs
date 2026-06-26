using System.Text;

namespace GluaMdlCompiler.Tests;

public sealed class CliTests
{
    [Fact]
    public async Task Compile_InvokesStudioMdlWithGeneratedQcAndInstallsLoader()
    {
        using var temp = TempDirectory.Create();
        var qcPath = Path.Combine(temp.Path, "model.qc");
        var gamePath = Path.Combine(temp.Path, "garrysmod");
        var addonPath = Path.Combine(temp.Path, "addon");
        var fakeStudioMdl = Path.Combine(temp.Path, OperatingSystem.IsWindows() ? "studiomdl.exe" : "studiomdl");
        Directory.CreateDirectory(gamePath);
        File.WriteAllText(fakeStudioMdl, string.Empty);
        File.WriteAllText(qcPath, """
            $modelname "models/test_model.mdl"
            // glua:start hello(ply)
            print(ply)
            return true
            // glua:end
            """);

        var runner = new CapturingProcessRunner();
        var stdout = new StringWriter();
        var stderr = new StringWriter();

        var exitCode = await Cli.RunAsync(
            ["compile", qcPath, "--studiomdl", fakeStudioMdl, "--game", gamePath, "--addon", addonPath],
            stdout,
            stderr,
            runner);

        Assert.Equal(0, exitCode);
        var request = Assert.Single(runner.Requests);
        Assert.Equal(Path.GetFullPath(fakeStudioMdl), request.FileName);
        Assert.Equal(["-game", Path.GetFullPath(gamePath), runner.CompiledQcPath], request.Arguments);
        Assert.Contains("$keyvalues", runner.CompiledQcText);
        Assert.Contains("\"gluamdl\"", runner.CompiledQcText);
        Assert.DoesNotContain("glua:start", runner.CompiledQcText);
        Assert.True(File.Exists(Path.Combine(addonPath, "lua", "autorun", "glua_model.lua")));
        Assert.False(File.Exists(runner.CompiledQcPath));
    }

    private sealed class CapturingProcessRunner : IProcessRunner
    {
        public List<ProcessRequest> Requests { get; } = [];

        public string CompiledQcPath { get; private set; } = string.Empty;

        public string CompiledQcText { get; private set; } = string.Empty;

        public Task<int> RunAsync(ProcessRequest request, TextWriter stdout, TextWriter stderr, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            CompiledQcPath = request.Arguments[^1];
            CompiledQcText = File.ReadAllText(CompiledQcPath, Encoding.UTF8);
            return Task.FromResult(0);
        }
    }

    private sealed class TempDirectory : IDisposable
    {
        private TempDirectory(string path)
        {
            Path = path;
        }

        public string Path { get; }

        public static TempDirectory Create()
        {
            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "gluamdl-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return new TempDirectory(path);
        }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
