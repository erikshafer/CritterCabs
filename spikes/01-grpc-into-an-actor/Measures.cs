using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Grpc.Core;
using Grpc.Net.Client;
using Npgsql;
using ProtoBuf.Grpc.Client;
using Wolverine;

namespace Spike01;

public class Measures(string connection)
{
    private const string Schema = "spike";
    private IServiceProvider _services = null!;
    private Client _client = null!;

    public async Task RunAsync(int[] only)
    {
        bool Wanted(int no) => only.Length == 0 || only.Contains(no);
        var clock = Stopwatch.StartNew();

        var port = FreePort();
        await using var host = CabHost.Build(connection, Schema, port);
        await host.StartQuietlyAsync();
        _services = host.Services;
        _client = new Client(port);

        if (Wanted(1)) await ControlAsync();
        string[] shapes = ["A", "B", "C"];
        if (Wanted(2)) await EachAsync(2, 3, ["A", "A, no reply from the cab", "B", "C"], ReplyTimeAsync);
        if (Wanted(3)) await EachAsync(3, 3, shapes, DuringAnotherAsync, atOnce: 9);
        if (Wanted(4)) await EachAsync(4, 3, shapes, OneByOneAsync);
        if (Wanted(5)) await EachAsync(5, 3, shapes, AtOnceAsync);
        if (Wanted(6)) await EachAsync(6, 3, shapes, ThrowingAsync);
        if (Wanted(7)) await EachAsync(7, 3, shapes, UnknownCabAsync);

        await host.StopAsync();
        if (Wanted(8)) await EachAsync(8, 5, ["B, killed on the reply", "B, killed in the handler", "C, killed on the reply", "C, killed in the handler"], KilledAsync, atOnce: 6);
        Console.WriteLine($"done in {clock.Elapsed.TotalSeconds:0} s, without the container's start");
    }

    // Each measurement is on a cab of its own. The shapes of one repeat run side by side, and where a measurement mostly
    // waits, so do some of the repeats
    private static async Task EachAsync(int no, int repeats, string[] shapes, Func<string, int, Task<string>> measure, int? atOnce = null)
    {
        using var places = new SemaphoreSlim(atOnce ?? shapes.Length);
        var lines = Enumerable.Range(1, repeats).SelectMany(repeat => shapes.Select(shape => (repeat, shape))).Select(async x =>
        {
            await places.WaitAsync();
            try
            {
                return $"{no} | {x.shape} | {x.repeat} | {await measure(x.shape, x.repeat)}";
            }
            finally
            {
                places.Release();
            }
        }).ToArray();
        foreach (var line in lines) Console.WriteLine(await line);
    }

    private async Task ControlAsync()
    {
        for (var repeat = 1; repeat <= 3; repeat++)
        {
            var cab = await StartCabAsync();
            for (var no = 1; no <= 20; no++) await SendAsync(new Move { CabId = cab, No = no, TakeMs = 20 });
            await UntilAsync(() => Trace.Of(cab).Count(x => x.Left > 0) >= 20);
            Console.WriteLine($"1 | bus | {repeat} | {Runs(cab)}, {Order(cab)}; {await StreamAsync(cab, 20)}");
        }
    }

    private async Task<string> ReplyTimeAsync(string shape, int repeat)
    {
        var cab = await StartCabAsync();
        var start = Stopwatch.GetTimestamp();
        var seen = await _client.CallAsync(shape, new Move { CabId = cab, No = 1, TakeMs = 500, Reply = shape == "A" });
        var replied = Stopwatch.GetTimestamp();
        await UntilAsync(() => Trace.Of(cab).Any(x => x.Left > 0));
        var run = Trace.Of(cab).First();
        return $"reply at {Ms(start, replied)} ms; handler entered at {Ms(start, run.Entered)} ms, left at {Ms(start, run.Left)} ms; caller saw {seen}; {await StreamAsync(cab, 1)}";
    }

    private async Task<string> DuringAnotherAsync(string shape, int repeat)
    {
        var cab = await StartCabAsync();
        await SendAsync(new Move { CabId = cab, No = 1, TakeMs = 2000 });
        await UntilAsync(() => Trace.Of(cab).Length > 0);
        var seen = await _client.CallAsync(shape, new Move { CabId = cab, No = 2, TakeMs = 100, Reply = shape == "A" });
        await UntilAsync(() => Trace.Of(cab).Any(x => x.No == 2 && x.Left > 0) && Trace.Of(cab).Any(x => x.No == 1 && x.Left > 0));
        var stream = await StreamAsync(cab, 2);
        var runs = Trace.Of(cab);
        var first = runs.First(x => x.No == 1);
        var second = runs.First(x => x.No == 2);
        return $"call's message entered {(second.Entered < first.Left ? "before" : "after")} the first left ({Ms(first.Entered, second.Entered)} ms after the first entered); runs of the first {runs.Count(x => x.No == 1)}, of the call's {runs.Count(x => x.No == 2)}; caller saw {seen}; {stream}";
    }

    private async Task<string> OneByOneAsync(string shape, int repeat)
    {
        var cab = await StartCabAsync();
        var seen = new List<string>();
        for (var no = 1; no <= 20; no++)
            seen.Add(await _client.CallAsync(shape, new Move { CabId = cab, No = no, TakeMs = 10, Reply = shape == "A" }));
        await UntilAsync(() => Trace.Of(cab).Count(x => x.Left > 0) >= 20);
        return $"{Runs(cab)}, {Order(cab)}; callers saw {Tally(seen)}; {await StreamAsync(cab, 20)}";
    }

    private async Task<string> AtOnceAsync(string shape, int repeat)
    {
        var cab = await StartCabAsync();
        var seen = await Task.WhenAll(Enumerable.Range(1, 20).Select(no =>
            _client.CallAsync(shape, new Move { CabId = cab, No = no, TakeMs = 50, Reply = shape == "A" })));
        if (shape != "A") await UntilAsync(() => Trace.Of(cab).Count(x => x.Left > 0) >= 20);
        return $"{Runs(cab)}; callers saw {Tally(seen)}; {await StreamAsync(cab, 20)}";
    }

    private async Task<string> ThrowingAsync(string shape, int repeat)
    {
        var cab = await StartCabAsync();
        var seen = await _client.CallAsync(shape, new Move { CabId = cab, No = 1, Throw = true, Reply = shape == "A" });
        await UntilAsync(() => Trace.Of(cab).Any(x => x.Left > 0));
        var stream = await StreamAsync(cab, 0);
        return $"caller saw {seen}; runs {Trace.Of(cab).Length}; {await DeadLettersAsync(cab)}; {stream}";
    }

    private async Task<string> UnknownCabAsync(string shape, int repeat)
    {
        var cab = Guid.NewGuid();
        var seen = await _client.CallAsync(shape, new Move { CabId = cab, No = 1, Reply = shape == "A" });
        var stream = await StreamAsync(cab, 0);
        return $"caller saw {seen}; runs {Trace.Of(cab).Length}; {await DeadLettersAsync(cab)}; {stream}";
    }

    private async Task<string> KilledAsync(string shape, int repeat)
    {
        var inHandler = shape.EndsWith("in the handler");
        var schema = $"killed_{shape[..1].ToLowerInvariant()}{repeat}{(inHandler ? "_in" : "")}";
        var cab = Guid.NewGuid();
        string before, seen;
        int lived;
        await using (var first = await Child.StartAsync(connection, schema, cab))
        {
            await UntilAsync(async () => await CountAsync(schema, cab, "shift_started") == 1);
            seen = await first.Client.CallAsync(shape, new Move { CabId = cab, No = 1, TakeMs = 1500 });
            if (inHandler && !await UntilAsync(() => first.HasEntered(cab))) throw new InvalidOperationException("The handler never entered");
            first.Kill();
            before = first.HasEntered(cab) ? "had entered" : "had not entered";
            lived = await CountAsync(schema, cab, "moved");
        }

        await using var second = await Child.StartAsync(connection, schema, null);
        var handled = await UntilAsync(async () => await CountAsync(schema, cab, "moved") > 0);
        await Task.Delay(1000);
        return $"caller saw {seen}; at the kill the handler {before}, with {lived} events saved; after the restart it was {(handled ? "handled" : "not handled in 20 s")}; events in the stream {await CountAsync(schema, cab, "moved")}";
    }

    private async Task<Guid> StartCabAsync()
    {
        var cab = Guid.NewGuid();
        await SendAsync(new StartShift(cab));
        await UntilAsync(async () => await CountAsync(Schema, cab, "shift_started") == 1);
        return cab;
    }

    private async Task SendAsync(object message)
    {
        await using var scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(message);
    }

    private static string Runs(Guid cab)
    {
        var runs = Trace.Of(cab).OrderBy(x => x.Entered).ToArray();
        var overlapping = runs.Where((x, i) => runs.Where((y, j) => j != i && y.Entered < x.Left && x.Entered < y.Left).Any()).Count();
        return $"runs {runs.Length}, of them retries {runs.Length - runs.DistinctBy(x => x.No).Count()}, overlapping {overlapping}, placed on the slot {runs.Count(x => x.ActorId != null)}";
    }

    private static string Order(Guid cab)
    {
        var order = Trace.Of(cab).OrderBy(x => x.Entered).Select(x => x.No).Distinct().ToArray();
        return order.SequenceEqual(order.Order()) ? "handled in order" : "handled out of order: " + string.Join(" ", order);
    }

    // Waits a little longer than it has to, so that a late or second event is seen
    private async Task<string> StreamAsync(Guid cab, int expected)
    {
        await UntilAsync(async () => await CountAsync(Schema, cab, "moved") >= expected, expected == 0 ? 0 : 3);
        await Task.Delay(700);
        var events = await QueryAsync($"select (data->>'No')::int from {Schema}.mt_events where stream_id = @cab and type = 'moved' order by version", cab);
        var order = events.Select(Convert.ToInt32).ToArray();
        var twice = order.GroupBy(x => x).Count(x => x.Count() > 1);
        return $"events {order.Length} of {expected}, twice {twice}{(order.Length is > 1 and < 20 ? ", saved in the order " + string.Join(" ", order) : "")}";
    }

    private async Task<string> DeadLettersAsync(Guid cab)
    {
        var letters = await QueryAsync($"select exception_type from {Schema}.wolverine_dead_letters where position(convert_to(@text, 'UTF8') in body) > 0", cab);
        return letters.Length == 0 ? "dead letters 0" : $"dead letters {letters.Length} ({string.Join(", ", letters.Distinct())})";
    }

    private async Task<int> CountAsync(string schema, Guid cab, string type) =>
        (await QueryAsync($"select 1 from {schema}.mt_events where stream_id = @cab and type = '{type}'", cab)).Length;

    private async Task<object[]> QueryAsync(string sql, Guid cab)
    {
        await using var conn = new NpgsqlConnection(connection);
        await conn.OpenAsync();
        await using var command = new NpgsqlCommand(sql, conn);
        if (sql.Contains("@cab")) command.Parameters.AddWithValue("cab", cab);
        if (sql.Contains("@text")) command.Parameters.AddWithValue("text", cab.ToString());
        var rows = new List<object>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) rows.Add(reader.GetValue(0));
        return [.. rows];
    }

    private static Task<bool> UntilAsync(Func<bool> done, int seconds = 20) => UntilAsync(() => Task.FromResult(done()), seconds);

    private static async Task<bool> UntilAsync(Func<Task<bool>> done, int seconds = 20)
    {
        var clock = Stopwatch.StartNew();
        while (!await done())
        {
            if (clock.Elapsed.TotalSeconds > seconds) return false;
            await Task.Delay(10);
        }

        return true;
    }

    private static long Ms(long from, long to) => (long)Stopwatch.GetElapsedTime(from, to).TotalMilliseconds;

    private static string Tally(IEnumerable<string> seen) =>
        string.Join(", ", seen.Select(x => x.Contains(" no ") ? "a reply" : x).GroupBy(x => x).Select(x => $"{x.Count()} x {x.Key}"));

    public static int FreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}

// A real client, over HTTP/2 on localhost
public sealed class Client(int port) : IDisposable
{
    private readonly GrpcChannel _channel = GrpcChannel.ForAddress($"http://localhost:{port}");

    public async Task<string> CallAsync(string shape, Move move)
    {
        try
        {
            var reply = shape[0] switch
            {
                'A' => await _channel.CreateGrpcService<IForwardCalls>().Forward(move),
                'B' => await _channel.CreateGrpcService<ISendCalls>().Send(move),
                _ => await _channel.CreateGrpcService<IHandOverCalls>().HandOver(new HandOver { Move = move })
            };
            return reply == null ? "no reply" : $"a reply with no {reply.No} from '{reply.From}'";
        }
        catch (RpcException e)
        {
            return $"{e.StatusCode} ({e.Status.Detail.ReplaceLineEndings(" ")})";
        }
    }

    public void Dispose() => _channel.Dispose();
}
