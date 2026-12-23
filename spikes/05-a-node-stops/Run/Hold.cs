using System.Text.Json;

namespace Spike05.Run;

// One stage held open on Wolverine's own timings, so that a person or a browser can look at the console's pages.
// It reads commands from standard input: clean or kill stops the leader, end ends it all
public static class Hold
{
    public static async Task RunAsync(string server)
    {
        await using var stage = await Stage.SetAsync(server, "hold", "own");
        var stopped = stage.NodeOf(stage.Watcher.Now.Leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var (moves, stays) = (stage.CabOn(stopped), stage.CabOn(survivor));
        survivor.Tell($"send 1 100 {moves} {stays}");
        Console.WriteLine($"http://127.0.0.1:{stage.ConsolePort} the cab that moves: {moves}, in slot {stage.SlotOf(moves) + 1}; the node that stops: {stopped.Number}");

        while (await Console.In.ReadLineAsync() is { } line and not "end")
        {
            var stop = DateTimeOffset.UtcNow;
            if (line == "clean") stopped.Tell("stop");
            else if (line == "kill") stopped.Kill();
            else continue;
            Console.WriteLine($"{line} at {stop:HH:mm:ss.f} UTC");
            _ = Task.Run(async () =>
            {
                var last = "";
                while (true)
                {
                    var now = stage.Watcher.Now;
                    var text = $"nodes {string.Join(",", now.Nodes)} leader {now.Leader} slots {JsonSerializer.Serialize(now.Slots)}";
                    if (text != last) Console.WriteLine($"{(DateTimeOffset.UtcNow - stop).TotalSeconds:+0.0} s: {text}");
                    last = text;
                    await Task.Delay(200);
                }
            });
        }
    }
}
