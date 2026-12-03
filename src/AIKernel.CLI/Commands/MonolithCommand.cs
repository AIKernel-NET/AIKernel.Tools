using System.ComponentModel;
using System.Diagnostics;

namespace AIKernel.CLI.Commands;

internal static class MonolithCommand
{
    internal static int Run(string[] args)
    {
        if (args.FirstOrDefault() != "config")
        {
            Console.Error.WriteLine("Usage: aik monolith config <show|plan|apply|set|unset|rollback> [options]");
            return 2;
        }

        string? path = Environment.GetEnvironmentVariable("AIKERNEL_MONOLITH_EXECUTABLE");
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) || !File.Exists(path) ||
            !string.Equals(Path.GetFileNameWithoutExtension(path), "AIKernel.Monolith", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Set AIKERNEL_MONOLITH_EXECUTABLE to the absolute path of the Monolith preview executable.");
            return 2;
        }

        var start = new ProcessStartInfo(path) { UseShellExecute = false };
        foreach (string argument in args) start.ArgumentList.Add(argument);
        try
        {
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Monolith did not start.");
            process.WaitForExit();
            return process.ExitCode;
        }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        {
            Console.Error.WriteLine($"Cannot run Monolith settings. {error.Message}");
            return 2;
        }
    }
}
