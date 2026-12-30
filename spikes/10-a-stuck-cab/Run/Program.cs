using System.Diagnostics;
using Spike10.Run;

// dotnet run [-- only <measures>] [at-once <how many runs side by side>] [cases <words that a run's title has>] [repeats <how many>]
string[] After(string name) => [.. args.SkipWhile(x => x != name).Skip(1).TakeWhile(x => x is not ("only" or "at-once" or "cases" or "repeats"))];
int[] Numbers(string name) => [.. After(name).Select(int.Parse)];

ThreadPool.SetMinThreads(200, 200); // Many runs share this program, and none may wait for a thread
await BuildAsync(Path.Combine(Child.Spike, "Fleet"));

var measures = new Measures(Console.Out, After("cases"), Numbers("repeats") is [var repeats] ? repeats : null);
return await measures.RunAsync(Numbers("only"), Numbers("at-once") is [var atOnce] ? atOnce : 24) ? 0 : 1;

static async Task BuildAsync(string project)
{
    using var build = Process.Start(new ProcessStartInfo("dotnet", ["build", project, "--nologo", "-v", "q"]) { RedirectStandardOutput = true })!;
    var output = await build.StandardOutput.ReadToEndAsync();
    await build.WaitForExitAsync();
    if (build.ExitCode != 0) throw new InvalidOperationException($"{project} did not build: {output}");
}
