using System.Text;

namespace GluaMdlCompiler;

public static class Cli
{
    public static async Task<int> RunAsync(
        string[] args,
        TextWriter stdout,
        TextWriter stderr,
        IProcessRunner? processRunner = null,
        CancellationToken cancellationToken = default)
    {
        processRunner ??= new SystemProcessRunner();

        try
        {
            if (args.Length == 0)
            {
                PrintHelp(stderr);
                return 1;
            }

            if (args is ["--help"] or ["-h"])
            {
                PrintHelp(stdout);
                return 0;
            }

            var command = args[0];
            if (!string.Equals(command, "compile", StringComparison.OrdinalIgnoreCase))
            {
                throw new CliException($"Unknown command '{command}'. Expected 'compile'.");
            }

            var options = CompileOptions.Parse(args[1..]);
            var compileCommand = new CompileCommand(processRunner);
            return await compileCommand.ExecuteAsync(options, stdout, stderr, cancellationToken);
        }
        catch (CliException ex)
        {
            await stderr.WriteLineAsync($"gluamdl: {ex.Message}");
            return ex.ExitCode;
        }
        catch (GluaQcException ex)
        {
            await stderr.WriteLineAsync($"gluamdl: {ex.Message}");
            return 2;
        }
        catch (Exception ex)
        {
            await stderr.WriteLineAsync($"gluamdl: {ex.Message}");
            return 1;
        }
    }

    private static void PrintHelp(TextWriter writer)
    {
        writer.WriteLine("""
            GLua-in-MDL compiler for Garry's Mod.

            Usage:
              gluamdl compile <model.qc> --game <garrysmod path> [--studiomdl <studiomdl.exe>] [--addon <addon path>] [--keep-temp]

            Options:
              --studiomdl <path>  Path to studiomdl. If omitted, STUDIOMDL_PATH and PATH are checked.
              --game <path>       Garry's Mod game folder passed to studiomdl with -game.
              --addon <path>      Optional addon root. Installs lua/autorun/glua_model.lua there.
              --keep-temp         Keep the generated .gluamdl.*.qc file next to the source QC.
              --help              Show this help.
            """);
    }
}

public sealed class CliException : Exception
{
    public CliException(string message, int exitCode = 2)
        : base(message)
    {
        ExitCode = exitCode;
    }

    public int ExitCode { get; }
}

public sealed record CompileOptions(
    string QcPath,
    string GamePath,
    string? StudioMdlPath,
    string? AddonPath,
    bool KeepTemp)
{
    public static CompileOptions Parse(string[] args)
    {
        string? qcPath = null;
        string? gamePath = null;
        string? studioMdlPath = null;
        string? addonPath = null;
        var keepTemp = false;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];

            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                if (qcPath is not null)
                {
                    throw new CliException($"Unexpected positional argument '{arg}'.");
                }

                qcPath = arg;
                continue;
            }

            switch (arg)
            {
                case "--help":
                case "-h":
                    throw new CliException("Use 'gluamdl --help' to show top-level help.", 0);
                case "--keep-temp":
                    keepTemp = true;
                    break;
                case "--studiomdl":
                    studioMdlPath = ReadValue(args, ref i, arg);
                    break;
                case "--game":
                    gamePath = ReadValue(args, ref i, arg);
                    break;
                case "--addon":
                    addonPath = ReadValue(args, ref i, arg);
                    break;
                default:
                    throw new CliException($"Unknown option '{arg}'.");
            }
        }

        if (string.IsNullOrWhiteSpace(qcPath))
        {
            throw new CliException("Missing QC path.");
        }

        if (string.IsNullOrWhiteSpace(gamePath))
        {
            throw new CliException("Missing required --game path.");
        }

        return new CompileOptions(qcPath, gamePath, studioMdlPath, addonPath, keepTemp);
    }

    private static string ReadValue(string[] args, ref int index, string optionName)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
        {
            throw new CliException($"Option '{optionName}' requires a value.");
        }

        index++;
        return args[index];
    }
}
