using System.Diagnostics;
using JasperFx.Core;
using Marten;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Marten;
using Wolverine.Runtime;

namespace Spike02;

public class Measures(string connection, TextWriter output)
{
    public static readonly string[] All = ["A", "B", "C", "C, key in the handler", "D", "D, inline"];
    private static readonly string[] Calling = ["A", "B", "C", "C, key in the handler"];
    private const string CallerSchema = "caller";
    private const string OtherSchema = "other";
    private readonly Ports _ports = Ports.Free();
    private IHost _caller = null!;

    public async Task RunAsync(int[] only)
    {
        bool Wanted(int no) => only.Length == 0 || only.Contains(no);
        var clock = Stopwatch.StartNew();
        Console.SetOut(TextWriter.Null); // Setting up the tables writes their SQL to the console
        await Trace.UseAsync(connection, create: true);

        // Measures 1, 3 to 6, 8 and 9 share one other service, and each measurement has a cab of its own
        using var other = Other.Build(connection, OtherSchema, _ports);
        _caller = Caller.Build(connection, CallerSchema, _ports);
        await Task.WhenAll(other.StartAsync(), _caller.StartAsync());

        // Measure 1 is about times, so nothing else runs beside it, and only the shapes of one repeat do
        if (Wanted(1)) await PrintAsync(EachAsync(1, 3, All, NothingFailsAsync, atOnce: 6));

        List<Task<string[]>> running = [];
        if (Wanted(2)) running.Add(GroupsAsync(2, 3, 3, ServiceDownAsync));
        if (Wanted(3)) running.Add(EachAsync(3, 3, Calling, ReplyLostAsync, atOnce: 12));
        if (Wanted(4)) running.Add(EachAsync(4, 3, All, SaveFailsAsync, atOnce: 18));
        if (Wanted(8)) running.Add(EachAsync(8, 3, All, RefusedAsync, atOnce: 18));
        if (Wanted(9)) running.Add(EachAsync(9, 3, All[1..], InOrderAsync, atOnce: 5));
        if (Wanted(10)) running.Add(ModesAsync());
        await Task.WhenAll(running);

        // The kills start many processes, so they come last, a few at a time
        if (Wanted(5)) running.Add(GroupsAsync(5, 5, 3, repeat => CallerKilledAsync(5, repeat, "saved", All[1..])));
        if (Wanted(6)) running.Add(GroupsAsync(6, 5, 3, repeat => CallerKilledAsync(6, repeat, "replied", Calling)));
        if (Wanted(7)) running.Add(GroupsAsync(7, 5, 3, OtherKilledAsync));
        foreach (var lines in (await Task.WhenAll(running)).OrderBy(x => int.Parse(x[0].Split(' ')[0])))
        foreach (var line in lines) output.WriteLine(line);

        await Task.WhenAll(_caller.StopAsync(), other.StopAsync());
        output.WriteLine($"done in {clock.Elapsed.TotalSeconds:0} s, without the container's start");
    }

    private async Task PrintAsync(Task<string[]> lines)
    {
        foreach (var line in await lines) output.WriteLine(line);
    }

    private static async Task<T[]> SomeAtOnceAsync<T>(int atOnce, IEnumerable<Func<Task<T>>> work)
    {
        using var places = new SemaphoreSlim(atOnce);
        return await Task.WhenAll(work.Select(async one =>
        {
            await places.WaitAsync();
            try
            {
                return await one();
            }
            finally
            {
                places.Release();
            }
        }));
    }

    private static Task<string[]> EachAsync(int no, int repeats, string[] shapes, Func<string, Task<string>> measure, int atOnce) =>
        SomeAtOnceAsync(atOnce, Enumerable.Range(1, repeats).SelectMany(repeat => shapes.Select(shape =>
            (Func<Task<string>>)(async () => $"{no} | {shape} | {repeat} | {await measure(shape)}"))));

    // For the measures whose shapes share one outage or one kill
    private static async Task<string[]> GroupsAsync(int no, int repeats, int atOnce, Func<int, Task<(string Shape, string Line)[]>> measure)
    {
        var groups = await SomeAtOnceAsync(atOnce, Enumerable.Range(1, repeats).Select(repeat => (Func<Task<string[]>>)(async () =>
            (await measure(repeat)).Select(x => $"{no} | {x.Shape} | {repeat} | {x.Line}").ToArray())));
        return groups.SelectMany(x => x).ToArray();
    }

    private async Task<string> NothingFailsAsync(string shape)
    {
        var cab = Guid.NewGuid();
        await AskAsync(_caller, cab, 1, shape, new DoWork { TakeMs = 500 });
        await SendAsync(_caller, new Nudge(cab));
        var steps = await UntilAsync(cab, x => Has(x, "learned") && Has(x, "nudged"));
        return $"{await RowsAsync(OtherSchema, cab)}; the cab learned '{await LearnedAsync(CallerSchema, cab)}' at {Ms(steps, "cab entered", "learned")} ms; its next message was handled at {Ms(steps, "cab entered", "nudged")} ms";
    }

    private async Task<(string, string)[]> ServiceDownAsync(int repeat)
    {
        var ports = Ports.Free();
        var (callerSchema, otherSchema) = ($"down_caller{repeat}", $"down_other{repeat}");
        // Started once and stopped, so that its tables are there and it comes back quickly
        using (var before = Other.Build(connection, otherSchema, ports))
        {
            await before.StartAsync();
            await before.StopAsync();
        }

        using var caller = Caller.Build(connection, callerSchema, ports);
        await caller.StartAsync();
        var cabs = All.Select(shape => (Shape: shape, Cab: Guid.NewGuid())).ToArray();
        foreach (var (shape, cab) in cabs) await AskAsync(caller, cab, 1, shape, new DoWork());
        foreach (var (_, cab) in cabs) await UntilAsync(cab, x => Has(x, "cab entered"));
        using var other = Other.Build(connection, otherSchema, ports);
        await Task.Delay(2700);
        await other.StartAsync();
        var back = DateTime.UtcNow;
        var lines = await Task.WhenAll(cabs.Select(async x =>
        {
            var steps = await UntilAsync(x.Cab, s => Has(s, "learned"), 15);
            var down = (back - steps.First(s => s.What == "cab entered").At.ToUniversalTime()).TotalMilliseconds;
            var saved = Has(steps, "saved") ? $"saved at {Ms(steps, "cab entered", "saved")} ms" : "not saved";
            return (x.Shape, $"the service was back at {down:0} ms; {await RowsAsync(otherSchema, x.Cab)}; calls {Count(steps, "calling")}; {Saw(steps)}; the cab's handler ran {Count(steps, "cab entered")} times; its event was {saved}; the cab learned '{await LearnedAsync(callerSchema, x.Cab)}'{At(steps, "learned")}{await DeadLettersAsync(callerSchema, x.Cab)}");
        }));
        await Task.WhenAll(caller.StopAsync(), other.StopAsync());
        return lines;
    }

    private async Task<string> ReplyLostAsync(string shape)
    {
        var cab = Guid.NewGuid();
        await AskAsync(_caller, cab, 1, shape, new DoWork { LoseReply = true });
        var steps = await UntilAsync(cab, x => Has(x, "learned"));
        return $"replies lost {Count(steps, "reply lost")}; calls {Count(steps, "calling")}; {Saw(steps)}; {await RowsAsync(OtherSchema, cab)}; the cab learned '{await LearnedAsync(CallerSchema, cab)}'";
    }

    private async Task<string> SaveFailsAsync(string shape)
    {
        var cab = Guid.NewGuid();
        await AskAsync(_caller, cab, 1, shape, new DoWork(), failSave: true);
        var steps = await UntilAsync(cab, x => Has(x, "learned"));
        return $"saves failed {Count(steps, "save failed")}; the cab's handler ran {Count(steps, "cab entered")} times; its event saved {await EventsAsync(CallerSchema, cab, "asked")} times; {await RowsAsync(OtherSchema, cab)}; the cab learned '{await LearnedAsync(CallerSchema, cab)}'";
    }

    private async Task<(string, string)[]> CallerKilledAsync(int no, int repeat, string when, string[] shapes)
    {
        var schema = $"killed{no}_{repeat}";
        var cabs = shapes.Select(shape => (Shape: shape, Cab: Guid.NewGuid())).ToArray();
        Dictionary<Guid, string> before = [];
        await using (var first = await Child.StartAsync("caller", connection, schema, when, _ports, cabs.Select(x => $"{Array.IndexOf(All, x.Shape)}:{x.Cab}").ToArray()))
        {
            foreach (var (shape, cab) in cabs)
                if (!Has(await UntilAsync(cab, x => Has(x, when)), when)) throw new InvalidOperationException($"{shape} never got to '{when}'");
            first.Kill();
        }

        foreach (var (_, cab) in cabs) before[cab] = $"events {await EventsAsync(schema, cab, "asked")}, {await RowsAsync(OtherSchema, cab, 0)}";
        await using var second = await Child.StartAsync("caller", connection, schema, null, _ports);
        return await Task.WhenAll(cabs.Select(async x =>
        {
            // Shape D is given 8 seconds to come back, and the others longer than their retries take
            var steps = await UntilAsync(x.Cab, s => Has(s, "learned"), x.Shape.StartsWith('D') ? 8 : 20);
            return (x.Shape, $"at the kill: {before[x.Cab]}; after the restart: events {await EventsAsync(schema, x.Cab, "asked")}, {await RowsAsync(OtherSchema, x.Cab)}; calls {Count(steps, "calling")}; {Saw(steps)}; the cab learned '{await LearnedAsync(schema, x.Cab)}'");
        }));
    }

    private async Task<(string, string)[]> OtherKilledAsync(int repeat)
    {
        var ports = Ports.Free();
        var (callerSchema, otherSchema) = ($"claim_caller{repeat}", $"claim_other{repeat}");
        var cabs = All.Where(x => x.StartsWith('C')).Select(shape => (Shape: shape, Cab: Guid.NewGuid())).ToArray();
        using var caller = Caller.Build(connection, callerSchema, ports);
        Dictionary<Guid, string> before = [];
        await using (var first = await Child.StartAsync("other", connection, otherSchema, "working", ports))
        {
            await caller.StartAsync();
            foreach (var (shape, cab) in cabs) await AskAsync(caller, cab, 1, shape, new DoWork());
            foreach (var (shape, cab) in cabs)
                if (!Has(await UntilAsync(cab, x => Has(x, "working")), "working")) throw new InvalidOperationException($"{shape}: the work never began");
            first.Kill();
            foreach (var (_, cab) in cabs) before[cab] = $"claims {await ClaimsAsync(otherSchema, callerSchema, cab)}, {await RowsAsync(otherSchema, cab, 0)}";
        }

        await using var second = await Child.StartAsync("other", connection, otherSchema, null, ports);
        var lines = await Task.WhenAll(cabs.Select(async x =>
        {
            var steps = await UntilAsync(x.Cab, s => Has(s, "learned"));
            return (x.Shape, $"at the kill: {before[x.Cab]}; after the restart: {await RowsAsync(otherSchema, x.Cab)}; calls {Count(steps, "calling")}; {Saw(steps)}; the work was begun {Count(steps, "work entered")} times; the cab learned '{await LearnedAsync(callerSchema, x.Cab)}'{await DeadLettersAsync(callerSchema, x.Cab)}");
        }));
        await caller.StopAsync();
        return lines;
    }

    private async Task<string> RefusedAsync(string shape)
    {
        var cab = Guid.NewGuid();
        await AskAsync(_caller, cab, 1, shape, new DoWork { Refuse = true });
        var steps = await UntilAsync(cab, x => Has(x, "learned"), 5);
        return $"calls {Count(steps, "calling")}; {Saw(steps)}; the work was tried {Count(steps, "work entered")} times; {await RowsAsync(OtherSchema, cab)}; the cab's event saved {await EventsAsync(CallerSchema, cab, "asked")} times; the cab learned '{await LearnedAsync(CallerSchema, cab)}'{await DeadLettersAsync(CallerSchema, cab)}{await DeadLettersAsync(OtherSchema, cab, "the other service")}";
    }

    private async Task<string> InOrderAsync(string shape)
    {
        var cab = Guid.NewGuid();
        await SendAsync(_caller, new StartShift(cab));
        await SendAsync(_caller, new AskTwenty(cab, shape, 20));
        var steps = await UntilAsync(cab, x => Count(x, "learned") >= 20);
        var order = steps.Where(x => x.What == "work entered").Select(x => x.No).ToArray();
        return $"the work was done {Order(order)}; {await RowsAsync(OtherSchema, cab)}";
    }

    private static string Order(int[] order) =>
        order.SequenceEqual(order.Order()) ? "in order" : "out of order (" + string.Join(" ", order) + ")";

    // Asks for each mode at each end, and reads back the mode the endpoint has once the host has started
    private async Task<string[]> ModesAsync()
    {
        (string Name, Action<WolverineOptions, int> Ask)[] cases =
        [
            ("sender, nothing asked", (o, p) => o.PublishMessage<WorkOrder>().ToGrpcEndpoint("localhost", p)),
            ("sender, inline", (o, p) => o.PublishMessage<WorkOrder>().ToGrpcEndpoint("localhost", p).SendInline()),
            ("sender, buffered", (o, p) => o.PublishMessage<WorkOrder>().ToGrpcEndpoint("localhost", p).BufferedInMemory()),
            ("sender, durable", (o, p) => o.PublishMessage<WorkOrder>().ToGrpcEndpoint("localhost", p).UseDurableOutbox()),
            ("sender, durable by policy", (o, p) =>
            {
                o.PublishMessage<WorkOrder>().ToGrpcEndpoint("localhost", p);
                o.Policies.UseDurableOutboxOnAllSendingEndpoints();
            }),
            ("listener, nothing asked", (o, p) => o.ListenAtGrpcPort(p)),
            ("listener, inline", (o, p) => o.ListenAtGrpcPort(p).ProcessInline()),
            ("listener, buffered", (o, p) => o.ListenAtGrpcPort(p).BufferedInMemory()),
            ("listener, durable", (o, p) => o.ListenAtGrpcPort(p).UseDurableInbox()),
            ("listener, durable by policy", (o, p) =>
            {
                o.ListenAtGrpcPort(p);
                o.Policies.UseDurableInboxOnAllListeners();
            })
        ];
        return await SomeAtOnceAsync(4, cases.Select((x, i) => (Func<Task<string>>)(async () => $"10 | D, {x.Name} | 1 | {await ModeAsync(i, x.Ask)}")));
    }

    private async Task<string> ModeAsync(int i, Action<WolverineOptions, int> ask)
    {
        var port = Net.FreePort();
        try
        {
            using var host = Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(Net.Quiet).UseWolverine(opts =>
            {
                opts.Durability.Mode = DurabilityMode.Solo;
                opts.Discovery.DisableConventionalDiscovery();
                opts.Services.AddMarten(m =>
                {
                    m.Connection(connection);
                    m.DatabaseSchemaName = $"modes{i}";
                    m.DisableNpgsqlLogging = true;
                }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = $"modes{i}");
                ask(opts, port);
            }).Build();
            await host.StartAsync();
            var endpoint = host.Services.GetRequiredService<IWolverineRuntime>().Options.Transports.AllEndpoints().Single(x => x.Uri == new Uri($"grpc://localhost:{port}"));
            var mode = endpoint.Mode;
            await host.StopAsync();
            return $"accepted, and the endpoint is {mode}";
        }
        catch (Exception e)
        {
            return $"refused at startup with {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}";
        }
    }

    public static async Task AskAsync(IHost caller, Guid cab, int no, string shape, DoWork work, bool failSave = false)
    {
        (work.CabId, work.No) = (cab, no);
        if (no == 1) await SendAsync(caller, new StartShift(cab));
        await SendAsync(caller, shape == "A" ? new AskInside(cab, no, work, failSave) : new Ask(cab, no, shape, work, failSave));
    }

    private static async Task SendAsync(IHost host, object message)
    {
        await using var scope = host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(message);
    }

    private static bool Has(List<Step> steps, string what) => steps.Any(x => x.What == what);

    private static int Count(List<Step> steps, string what) => steps.Count(x => x.What == what);

    private static string Saw(List<Step> steps)
    {
        var saw = steps.Where(x => x.What.StartsWith("saw ")).GroupBy(x => x.What[4..]).Select(x => $"{x.Count()} x {x.Key}").ToArray();
        return saw.Length == 0 ? "the caller saw no failure" : "the caller saw " + string.Join(", ", saw);
    }

    private static string Ms(List<Step> steps, string from, string to) =>
        Has(steps, to) ? $"{(steps.First(x => x.What == to).At - steps.First(x => x.What == from).At).TotalMilliseconds:0}" : "?";

    private static string At(List<Step> steps, string what) => Has(steps, what) ? $" at {Ms(steps, "cab entered", what)} ms" : "";

    private static async Task<List<Step>> UntilAsync(Guid cab, Func<List<Step>, bool> done, int seconds = 20)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var steps = await Trace.OfAsync(cab);
            if (done(steps) || clock.Elapsed.TotalSeconds > seconds) return steps;
            await Task.Delay(25);
        }
    }

    // Waits a little first, so that a late or second row is seen
    private static async Task<string> RowsAsync(string schema, Guid cab, int wait = 1000)
    {
        await Task.Delay(wait);
        return $"rows {(await Trace.QueryAsync($"select 1 from {schema}.mt_doc_work where data->>'CabId' = $1::text", cab, _ => 1)).Count}";
    }

    private static async Task<int> EventsAsync(string schema, Guid cab, string type) =>
        (await Trace.QueryAsync($"select 1 from {schema}.mt_events where stream_id = $1 and type = '{type}'", cab, _ => 1)).Count;

    private static async Task<string> LearnedAsync(string schema, Guid cab)
    {
        var learned = await Trace.QueryAsync($"select data->>'Outcome' from {schema}.mt_events where stream_id = $1 and type = 'learned' order by version", cab, r => r.GetString(0));
        return learned.Count == 0 ? "nothing" : string.Join("', then '", learned);
    }

    // The key is the id of the message that makes the call, which is still in the caller's inbox while it is retried
    private static async Task<int> ClaimsAsync(string schema, string callerSchema, Guid cab) =>
        (await Trace.QueryAsync($"select 1 from {schema}.wolverine_deduplication_hashed d join {callerSchema}.wolverine_incoming_envelopes i on d.deduplication_id = i.id::text where position(convert_to($1::text, 'UTF8') in i.body) > 0", cab, _ => 1)).Count;

    private static async Task<string> DeadLettersAsync(string schema, Guid cab, string where = "the caller")
    {
        var letters = await Trace.QueryAsync($"select message_type || ', ' || exception_type from {schema}.wolverine_dead_letters where position(convert_to($1::text, 'UTF8') in body) > 0", cab, r => r.GetString(0));
        return letters.Count == 0 ? "" : $"; dead letters at {where}: {string.Join(" and ", letters)}";
    }
}
