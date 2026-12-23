using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Spike05.Run;

// The two programs that this one builds and starts
public static class Programs
{
    private static readonly string Folder = Path.GetFullPath(Path.Combine(Here(), ".."));

    public static readonly string Cab = Path.Combine(Folder, "Cab", "bin", "Debug", "net11.0", "Cab.dll");
    public static readonly string Console = Path.Combine(Folder, "Console", "bin", "Debug", "net11.0", "CabConsole.dll");

    public static Task BuildAsync() => Task.WhenAll(BuildAsync("Cab"), BuildAsync("Console"));

    private static async Task BuildAsync(string project)
    {
        var info = new ProcessStartInfo("dotnet", ["build", Path.Combine(Folder, project), "--nologo", "-v", "q"]) { RedirectStandardOutput = true };
        using var build = Process.Start(info)!;
        var output = await build.StandardOutput.ReadToEndAsync();
        await build.WaitForExitAsync();
        if (build.ExitCode != 0) throw new InvalidOperationException($"{project} did not build: {output}");
    }

    private static string Here([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}
