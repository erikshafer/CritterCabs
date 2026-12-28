using System.Collections.Concurrent;
using System.Diagnostics.Tracing;

namespace Spike08.Run;

// Each connection that this program starts to make, by the port it goes to. .NET says so itself, so it counts the same for all ways
public sealed class Connections : EventListener
{
    private static readonly ConcurrentQueue<(int Port, DateTimeOffset At)> All = new();
    private static readonly Connections Listener = new();

    public static void Watch() => GC.KeepAlive(Listener);

    public static DateTimeOffset[] To(params int[] ports) => [.. All.Where(x => ports.Contains(x.Port)).Select(x => x.At)];

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "System.Net.Sockets") EnableEvents(source, EventLevel.Informational);
    }

    // The address comes as "InterNetwork:16:{156,64,127,0,0,1,...}", with the port in the first two numbers
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName != "ConnectStart" || e.Payload?[0] is not string address) return;
        var bytes = address[(address.IndexOf('{') + 1)..].Split(',', 3);
        All.Enqueue((int.Parse(bytes[0]) * 256 + int.Parse(bytes[1]), DateTimeOffset.UtcNow));
    }
}
