using System.Reflection;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Spike08.Run;

// Measure 3: the ways in a Wolverine host, and two first calls at the same instant
public partial class Measures
{
    private void AddInside()
    {
        foreach (var way in new[] { Ways.Today, Ways.Ping1, Ways.Ping5, Ways.Redial, Ways.Beside })
        {
            Add(3, way, "a message that asks once, one copy still for 20 s", 1, 60, () => SendAsync(way, number => new Ask(number)));
            Add(3, way, "a message that is sent until it arrives, one copy still for 20 s", 1, 60, () => SendAsync(way, number => new Tell(number)));
            if (way != Ways.Today) Add(3, way, "200 new clients, two first calls at once", 1, 20, () => TwoAtOnceAsync(() => Ways.Handler(way), 200));
        }

        // Whether 200 are enough to meet the issue, and that it is there
        Add(3, "a plain SocketsHttpHandler", "200 new clients, two first calls at once", 1, 20, () => TwoAtOnceAsync(() => new SocketsHttpHandler(), 200));
        Add(3, "a plain SocketsHttpHandler", "300,000 handlers, two channels made at once from each", 1, 20, () => TwoChannelsAtOnceAsync(300_000));
    }

    // Ten messages a second, from 3 seconds before one copy stands still until 7 after it goes on
    private static async Task<string> SendAsync<T>(string way, Func<int, T> message) where T : notnull
    {
        await using var a = await Child.StartAsync("A");
        await using var b = await Child.StartAsync("B");
        await using var relay = new Relay([a, b], asks: false);
        var journal = new Journal();
        using var host = await Dispatch.StartAsync(way, relay.Port, journal);
        foreach (var copy in new[] { a, b }) await WarmAsync(copy);

        var sent = new Dictionary<int, DateTimeOffset>();
        await SendOneAsync(1);
        await EndedAsync(10);
        var held = a.Ran.Any(x => x.Number == 1) ? a : b;

        var sending = Task.Run(async () =>
        {
            var start = DateTimeOffset.UtcNow;
            for (var number = 10; number < 310; number++)
            {
                if (start.AddMilliseconds((number - 10) * 100) - DateTimeOffset.UtcNow is { Ticks: > 0 } wait) await Task.Delay(wait);
                await SendOneAsync(number);
            }
        });
        await Task.Delay(2950);
        var from = DateTimeOffset.UtcNow;
        held.Hang("still");
        await Task.Delay(20000);
        var until = DateTimeOffset.UtcNow;
        held.GoOn();
        await sending;
        await EndedAsync(40);
        await Task.Delay(1000);
        await host.StopAsync();

        var meanwhile = sent.Where(x => x.Value >= from && x.Value < until).Select(x => x.Key).ToArray();
        var took = meanwhile.Where(journal.Ended.ContainsKey).Select(x => (journal.Ended[x].At - sent[x]).TotalSeconds).Order().ToArray();
        var ran = a.Ran.Concat(b.Ran).GroupBy(x => x.Number).ToArray();
        var again = ran.Where(x => x.Count() > 1).ToArray();
        var failures = journal.Failures.Where(x => meanwhile.Contains(x.Number)).ToArray();

        var line = $"{meanwhile.Length} messages sent meanwhile, {meanwhile.Count(x => journal.Ended.TryGetValue(x, out var ended) && ended.Answered)} answered, {meanwhile.Count(x => !journal.Ended.ContainsKey(x))} never ended";
        line += $"; from the message to its end {took[took.Length / 2]:0.00} s as the median, {took[^1]:0.00} at most, {took.Count(x => x > 0.5)} over 0.5 s";
        line += failures.Length == 0 ? "; the handler saw no failure" : $"; the handler saw {string.Join(", ", failures.CountBy(x => x.Error).Select(x => $"{x.Value} {x.Key}"))}, at most {failures.CountBy(x => x.Number).Max(x => x.Value)} for one message";
        line += $"; {again.Length} messages ran in Fleet more than once, {again.Count(x => x.DistinctBy(y => y.CorrelationId).Count() == 1)} of them with one correlation id";
        return line + $"; {ran.Length} messages had {ran.SelectMany(x => x).DistinctBy(x => x.CorrelationId).Count()} ids";

        async Task SendOneAsync(int number)
        {
            using var scope = host.Services.CreateScope();
            sent[number] = DateTimeOffset.UtcNow;
            await scope.ServiceProvider.GetRequiredService<IMessageBus>().PublishAsync(message(number));
        }

        async Task EndedAsync(int seconds)
        {
            for (var tries = 0; tries < seconds * 10 && journal.Ended.Count < sent.Count; tries++) await Task.Delay(100);
        }
    }

    private static async Task<string> TwoAtOnceAsync(Func<HttpMessageHandler>? handler, int clients)
    {
        await using var a = await Child.StartAsync("A");
        await using var b = await Child.StartAsync("B");
        await using var relay = new Relay([a, b], asks: false);
        foreach (var copy in new[] { a, b }) await WarmAsync(copy);

        var (failed, dead, errors) = (0, 0, new HashSet<string>());
        for (var client = 0; client < clients; client++)
        {
            var services = new ServiceCollection().AddLogging();
            services.AddFleet(relay.Port, handler);
            await using var provider = services.BuildServiceProvider();

            using var together = new Barrier(2);
            var first = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Factory.StartNew(() =>
            {
                using var scope = provider.CreateScope();
                together.SignalAndWait();
                return CallAsync(scope);
            }, TaskCreationOptions.LongRunning).Unwrap()));
            if (first.All(x => x)) continue;

            failed++;
            await Task.Delay(200);
            using var later = provider.CreateScope();
            if (!await CallAsync(later)) dead++;

            async Task<bool> CallAsync(IServiceScope scope)
            {
                try
                {
                    await scope.ServiceProvider.GetRequiredService<FleetCalls.FleetCallsClient>().AskAsync(new Question { Number = 1 }, deadline: DateTime.UtcNow.AddSeconds(5));
                    return true;
                }
                catch (Exception e)
                {
                    lock (errors) errors.Add((e as Grpc.Core.RpcException)?.Status.DebugException?.GetBaseException().GetType().Name ?? e.GetType().Name);
                    return false;
                }
            }
        }

        return $"{failed} of {clients} had a first call that failed, and {dead} of them still failed 0.2 s later" + (errors.Count > 0 ? $" ({string.Join(", ", errors)})" : "");
    }

    // Makes the channels and no call, since each call would take a port of this PC for two minutes. Only a channel that the issue
    // has hit gets one: Grpc.Net.Client then takes its handler for one of a kind that it doesn't know
    private static async Task<string> TwoChannelsAtOnceAsync(int handlers)
    {
        await using var copy = await Child.StartAsync("A");
        var kind = typeof(GrpcChannel).GetProperty("HttpHandlerType", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var (hit, failed, errors) = (0, 0, new HashSet<string>());
        var channels = new GrpcChannel[2];
        var handler = new SocketsHttpHandler();
        using var together = new Barrier(3);
        for (var thread = 0; thread < 2; thread++)
        {
            var no = thread;
            _ = Task.Factory.StartNew(() =>
            {
                for (var made = 0; made < handlers; made++)
                {
                    together.SignalAndWait();
                    channels[no] = GrpcChannel.ForAddress($"http://127.0.0.1:{copy.Port}", new GrpcChannelOptions { HttpHandler = handler });
                    together.SignalAndWait();
                }
            }, TaskCreationOptions.LongRunning);
        }

        for (var made = 0; made < handlers; made++)
        {
            handler = new SocketsHttpHandler();
            together.SignalAndWait();
            together.SignalAndWait();
            foreach (var channel in channels.Where(x => $"{kind.GetValue(x)}" == "Custom"))
            {
                hit++;
                try
                {
                    await new FleetCalls.FleetCallsClient(channel).AskAsync(new Question(), deadline: DateTime.UtcNow.AddSeconds(5));
                }
                catch (Grpc.Core.RpcException e)
                {
                    failed++;
                    errors.Add(e.Status.DebugException?.GetBaseException().GetType().Name ?? $"{e.StatusCode}");
                }
            }
        }

        return $"{hit} of {2 * handlers} channels were hit, and {failed} of them could not call ({string.Join(", ", errors)})";
    }
}
