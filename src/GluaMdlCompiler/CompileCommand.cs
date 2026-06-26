using System.Text;

namespace GluaMdlCompiler;

public sealed class CompileCommand(IProcessRunner processRunner)
{
    public async Task<int> ExecuteAsync(
        CompileOptions options,
        TextWriter stdout,
        TextWriter stderr,
        CancellationToken cancellationToken)
    {
        var qcPath = Path.GetFullPath(options.QcPath);
        if (!File.Exists(qcPath))
        {
            throw new CliException($"QC file was not found: {qcPath}");
        }

        var gamePath = Path.GetFullPath(options.GamePath);
        if (!Directory.Exists(gamePath))
        {
            throw new CliException($"Game folder was not found: {gamePath}");
        }

        var studioMdlPath = StudioMdlLocator.Resolve(options.StudioMdlPath);
        var qcDirectory = Path.GetDirectoryName(qcPath) ?? Directory.GetCurrentDirectory();
        var qcText = await File.ReadAllTextAsync(qcPath, Encoding.UTF8, cancellationToken);
        var parseResult = GluaBlockParser.Parse(qcText);

        string? generatedQcPath = null;
        var qcForStudioMdl = qcPath;

        try
        {
            if (parseResult.Blocks.Count > 0)
            {
                var newline = KeyValuesInjector.DetectNewLine(qcText);
                var payload = GluaPayloadBuilder.Build(parseResult.Blocks, newline);
                var generatedQc = KeyValuesInjector.Inject(parseResult.CleanQc, payload, newline);

                generatedQcPath = CreateGeneratedQcPath(qcPath);
                await File.WriteAllTextAsync(generatedQcPath, generatedQc, Encoding.UTF8, cancellationToken);
                qcForStudioMdl = generatedQcPath;

                await stdout.WriteLineAsync($"Embedded {parseResult.Blocks.Count} GLua function(s) into $keyvalues.");
                if (options.KeepTemp)
                {
                    await stdout.WriteLineAsync($"Generated QC: {generatedQcPath}");
                }
            }
            else
            {
                await stdout.WriteLineAsync("No GLua blocks found; compiling the source QC unchanged.");
            }

            if (!string.IsNullOrWhiteSpace(options.AddonPath))
            {
                var installedPath = RuntimeLoaderInstaller.Install(options.AddonPath);
                await stdout.WriteLineAsync($"Installed GLua runtime loader: {installedPath}");
            }

            var request = new ProcessRequest(
                studioMdlPath,
                ["-game", gamePath, qcForStudioMdl],
                qcDirectory);

            var exitCode = await processRunner.RunAsync(request, stdout, stderr, cancellationToken);
            return exitCode;
        }
        finally
        {
            if (generatedQcPath is not null && !options.KeepTemp && File.Exists(generatedQcPath))
            {
                File.Delete(generatedQcPath);
            }
        }
    }

    private static string CreateGeneratedQcPath(string qcPath)
    {
        var directory = Path.GetDirectoryName(qcPath) ?? Directory.GetCurrentDirectory();
        var fileName = Path.GetFileNameWithoutExtension(qcPath);
        var unique = Guid.NewGuid().ToString("N");
        return Path.Combine(directory, $"{fileName}.gluamdl.{unique}.qc");
    }
}
