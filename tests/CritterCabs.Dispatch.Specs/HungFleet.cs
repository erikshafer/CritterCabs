using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Dispatch's calls leave a copy of Fleet that hangs, and don't make it worse for a Fleet that is only slow. No slice says so, so
/// these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class HungFleet(DispatchHost dispatch)
{
    private static readonly TimeSpan Never = Timeout.InfiniteTimeSpan;

    /// <summary>No answer: the connection breaks as soon as the call is there, as when a copy is killed</summary>
    private static readonly TimeSpan Breaks = TimeSpan.MinValue;

    // With the client as Dispatch sets it up. The second call shows that it stays with the copy that answered
    [Test]
    public async Task A_call_leaves_a_copy_that_hangs()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection == 1 ? Never : TimeSpan.Zero);
        var handler = dispatch.Host.Services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(typeof(FleetCalls.FleetCallsClient).FullName!);
        using var channel = GrpcChannel.ForAddress(fleet.Address, new() { HttpHandler = handler });

        await Assert.That(await AskAsync(channel)).IsEqualTo(2);
        var clock = Stopwatch.StartNew();
        await Assert.That(await AskAsync(channel)).IsEqualTo(2);

        await Assert.That(clock.Elapsed).IsLessThan(AsksAgain.Patience);
    }

    // New connections go to a copy at random, so the second can hang too. Those that came to nothing are closed
    [Test]
    public async Task A_call_goes_on_until_a_copy_answers()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection < 4 ? Never : TimeSpan.Zero);
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(4);
        await Assert.That(() => fleet.Open).Eventually(open => open.IsEqualTo(1), TimeSpan.FromSeconds(5));
    }

    // The first try goes on, or a slow Fleet would never answer
    [Test]
    public async Task A_slow_Fleet_answers_the_first_try()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => TimeSpan.FromSeconds(1.5));
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(fleet.Tries).IsEqualTo(4);
    }

    // Else an overloaded Fleet gets all the more to do for each call that waits. Each of these would be sent five times
    [Test]
    public async Task The_calls_that_go_out_again_have_a_limit()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => Never);
        using var channel = To(fleet.Address);

        var calls = Enumerable.Range(0, 40).Select(_ => AskAsync(channel)).ToArray();

        foreach (var call in calls) await Assert.That(async () => await call).Throws<RpcException>().And.Member(e => e.StatusCode, code => code.IsEqualTo(StatusCode.DeadlineExceeded));
        await Assert.That(fleet.Tries).IsBetween(40 + 20, 40 + 20 + 2 * 5);
    }

    // What fails is no copy that hangs. The caller hears of it at once, as before
    [Test]
    public async Task A_call_that_fails_is_not_sent_again()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => Breaks);
        using var channel = To(fleet.Address);

        await Assert.That(async () => await AskAsync(channel)).Throws<RpcException>().And.Member(e => e.StatusCode, code => code.IsEqualTo(StatusCode.Unavailable));
        await Assert.That(fleet.Tries).IsEqualTo(1);
    }

    // The try beside it can still be answered. Windows takes 2 seconds to refuse a connection, so there this comes up by itself
    [Test]
    public async Task A_try_that_fails_leaves_the_others_open()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection == 1 ? TimeSpan.FromSeconds(1.5) : Breaks);
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(fleet.Tries).IsEqualTo(2);
    }

    private static GrpcChannel To(string address) => GrpcChannel.ForAddress(address, new() { HttpHandler = new AsksAgain(), DisposeHttpClient = true });

    /// <summary>Gives the number of the connection over which the answer came</summary>
    private static async Task<int> AskAsync(GrpcChannel channel) =>
        (await new FleetCalls.FleetCallsClient(channel).FindFreeCabAsync(new CabWanted { Zone = "Harbour" }, deadline: DateTime.UtcNow + Calls.LongestWait)).Cab.CabNumber;

    /// <summary>
    /// Fleet's copies behind one address. Which one a call gets to goes by its connection, and so does how long the answer takes
    /// </summary>
    private class TwoCopies(Func<int, TimeSpan> takes) : FleetCalls.FleetCallsBase, IAsyncDisposable
    {
        private readonly List<string> _connections = [];
        private readonly ConcurrentDictionary<string, Action> _breaks = [];
        private WebApplication? _app;
        private int _tries, _open;

        public string Address => _app!.Urls.Single();
        public int Tries => _tries;

        /// <summary>How many connections are open</summary>
        public int Open => _open;

        public static async Task<TwoCopies> StartAsync(Func<int, TimeSpan> takes)
        {
            var fleet = new TwoCopies(takes);
            var builder = WebApplication.CreateSlimBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port =>
            {
                port.Protocols = HttpProtocols.Http2;
                port.Use(next => async connection =>
                {
                    fleet._breaks[connection.ConnectionId] = connection.Abort;
                    Interlocked.Increment(ref fleet._open);
                    try { await next(connection); }
                    finally { Interlocked.Decrement(ref fleet._open); }
                });
            }));
            builder.Services.AddGrpc();
            builder.Services.AddSingleton(fleet);
            fleet._app = builder.Build();
            fleet._app.MapGrpcService<TwoCopies>();
            await fleet._app.StartAsync();
            return fleet;
        }

        public override async Task<CabAnswer> FindFreeCab(CabWanted wanted, ServerCallContext context)
        {
            Interlocked.Increment(ref _tries);
            var connection = context.GetHttpContext().Connection.Id;
            var number = NumberOf(connection);
            if (takes(number) == Breaks) _breaks[connection]();
            await Task.Delay(takes(number) == Breaks ? Never : takes(number), context.CancellationToken);
            return new CabAnswer { Cab = new FoundCab { CabNumber = number } };
        }

        private int NumberOf(string connection)
        {
            lock (_connections)
            {
                if (!_connections.Contains(connection)) _connections.Add(connection);
                return _connections.IndexOf(connection) + 1;
            }
        }

        public async ValueTask DisposeAsync() => await _app!.DisposeAsync();
    }
}
