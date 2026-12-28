using System.Diagnostics;
using System.Runtime.InteropServices;
using Spike08.Run;

// dotnet run [-- only <measures>] [at-once <how many runs side by side>] [ways <names>] [repeats <how many>]
string[] After(string name) => [.. args.SkipWhile(x => x != name).Skip(1).TakeWhile(x => x is not ("only" or "at-once" or "ways" or "repeats"))];
int[] Numbers(string name) => [.. After(name).Select(int.Parse)];

// Ctrl+C ends the program by the same way out as its last line, where what stands still goes on
using var interrupted = PosixSignalRegistration.Create(PosixSignal.SIGINT, Leave);
using var terminated = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Leave);

ThreadPool.SetMinThreads(200, 200); // Many runs share this program, and none may wait for a thread
Connections.Watch();
await BuildAsync(Path.Combine(Child.Spike, "Fleet"));

var measures = new Measures(Console.Out, After("ways"), Numbers("repeats") is [var repeats] ? repeats : null);
return await measures.RunAsync(Numbers("only"), Numbers("at-once") is [var atOnce] ? atOnce : 20) ? 0 : 1;

static void Leave(PosixSignalContext signal)
{
    signal.Cancel = true;
    Company.StopAll();
    Environment.Exit(2);
}

static async Task BuildAsync(string project)
{
    using var build = Process.Start(new ProcessStartInfo("dotnet", ["build", project, "--nologo", "-v", "q"]) { RedirectStandardOutput = true })!;
    var output = await build.StandardOutput.ReadToEndAsync();
    await build.WaitForExitAsync();
    if (build.ExitCode != 0) throw new InvalidOperationException($"{project} did not build: {output}");
}
