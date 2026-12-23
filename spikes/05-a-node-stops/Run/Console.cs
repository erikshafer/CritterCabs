using System.Globalization;
using System.Text.Json;

namespace Spike05.Run;

// What CritterWatch says at one moment, from the console's own store
public record Shown(DateTimeOffset At, int[] Nodes, int? Leader, int?[] Slots);

// What CritterWatch says when it asks the service itself, or why it got no answer
public record Counted(DateTimeOffset AskedAt, DateTimeOffset At, string? Failure, int?[] Slots, int Unowned, string ByNode);

// Reads CritterWatch's HTTP API, once a second or as often as it answers. It presses nothing
public sealed class ConsoleReader : IAsyncDisposable
{
    private const string Service = "services/cabs";
    private readonly HttpClient _http;
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _loops;

    public List<Shown> Shown { get; } = [];
    public List<Counted> Counted { get; } = [];
    public Dictionary<string, DateTimeOffset> Alerts { get; } = [];
    public List<string> Raw { get; } = [];

    public ConsoleReader(int port)
    {
        _http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}/api/critterwatch/"), Timeout = TimeSpan.FromSeconds(30) };
        // The counts ask the service, and can take seconds, so they have a loop of their own
        _loops = Task.WhenAll(EachSecondAsync(ShownAsync), EachSecondAsync(CountedAsync), EachSecondAsync(AlertsAsync));
    }

    private Task EachSecondAsync(Func<Task> read) => Task.Run(async () =>
    {
        while (!_stop.IsCancellationRequested)
        {
            var next = Task.Delay(1000);
            await read();
            await next;
        }
    });

    private async Task<JsonElement> GetAsync(string path)
    {
        using var document = JsonDocument.Parse(await _http.GetStringAsync(path));
        return document.RootElement.Clone();
    }

    public async Task ShownAsync()
    {
        var service = await GetAsync(Service);
        var roster = (await GetAsync($"{Service}/agents")).GetProperty("agents").EnumerateObject()
            .ToDictionary(x => x.Name.TrimEnd('/'), x => NodeOf(x.Value, "nodeNumber"));
        var nodes = service.GetProperty("nodes").EnumerateObject().Select(x => int.Parse(x.Name)).Order().ToArray();
        var shown = new Shown(DateTimeOffset.UtcNow, nodes, roster.GetValueOrDefault("wolverine://leader"),
            [.. Enumerable.Range(1, Stage.Slots).Select(x => roster.GetValueOrDefault($"wolverine-listener://postgresql/cabs{x}"))]);
        lock (Raw) Raw.Add($"{shown.At:HH:mm:ss.f} nodes {service.GetProperty("nodes")}");
        Shown.Add(shown);
    }

    private static int? NodeOf(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.GetInt32() > 0 ? value.GetInt32() : null;

    private async Task CountedAsync()
    {
        var asked = DateTimeOffset.UtcNow;
        string? failure;
        try
        {
            var answer = await GetAsync($"{Service}/actors/summary");
            if (answer.GetProperty("value") is { ValueKind: JsonValueKind.Object } value)
            {
                var slots = new int?[Stage.Slots];
                foreach (var slot in value.GetProperty("slots").EnumerateArray()) slots[slot.GetProperty("slot").GetInt32()] = NodeOf(slot, "owningNode");
                var byNode = string.Join(", ", value.GetProperty("nodes").EnumerateArray().Select(x => $"{NodeOf(x, "node")?.ToString() ?? "no node"}: {x.GetProperty("total")}"));
                Counted.Add(new Counted(asked, DateTimeOffset.UtcNow, null, slots, value.GetProperty("unownedSlots").GetInt32(), byNode));
                return;
            }

            failure = answer.GetProperty("failure").ToString();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            failure = e.Message;
        }

        Counted.Add(new Counted(asked, DateTimeOffset.UtcNow, failure, [], 0, ""));
    }

    private async Task AlertsAsync()
    {
        foreach (var alert in (await GetAsync("alerts")).EnumerateArray())
        {
            var text = alert.ToString();
            var id = alert.TryGetProperty("id", out var value) ? value.ToString() : text;
            if (Alerts.TryAdd(id, DateTimeOffset.UtcNow))
                lock (Raw) Raw.Add($"alert {text}");
        }
    }

    // The timeline's titles after a moment, oldest first
    public async Task<(DateTimeOffset At, string Category, string Title, string Subject)[]> TimelineAsync(DateTimeOffset after) =>
        [.. (await GetAsync("timeline?service=cabs&limit=500")).EnumerateArray()
            .Select(x => (At: DateTimeOffset.Parse(x.GetProperty("timestamp").GetString()!, CultureInfo.InvariantCulture),
                x.GetProperty("category").GetString()!, x.GetProperty("title").GetString()!, x.GetProperty("subjectUri").GetString() ?? ""))
            .Where(x => x.At >= after).OrderBy(x => x.At)];

    public Task<JsonElement> HistoryAsync(Guid cab) => GetAsync($"{Service}/actors/history?uri=actor://cab/{cab}");

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        try
        {
            await _loops;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // The console went first
        }

        _http.Dispose();
        _stop.Dispose();
    }
}
