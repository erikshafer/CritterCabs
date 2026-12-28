using System.Net;
using System.Net.Sockets;
using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.Client.Balancer;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Spike08.Run;

// How Dispatch calls Fleet. All but Both have one address, which is the relay's
public static class Ways
{
    public const string Today = "today", Ping1 = "ping 1 s", Ping5 = "ping 5 s", Redial = "redial", Beside = "beside", Both = "both", Hedged = "both, hedged", Front = "front";
    public static readonly string[] All = [Today, Ping1, Ping5, Redial, Beside, Both, Hedged, Front];

    public static bool KnowsBoth(string way) => way is Both or Hedged;

    // What goes into the client in Calls.cs
    public static HttpMessageHandler Handler(string way) => way switch
    {
        Today or Front => new HttpClientHandler(),
        Ping1 => Pinging(1),
        Ping5 => Pinging(5),
        Redial => new RedialHandler(),
        Beside => new BesideHandler(),
        _ => throw new ArgumentException(way)
    };

    public static GrpcChannel Channel(string way, int relay, int[] copies) => KnowsBoth(way)
        ? GrpcChannel.ForAddress("static:///fleet", new GrpcChannelOptions
        {
            Credentials = ChannelCredentials.Insecure,
            DisposeHttpClient = true,
            // No ConnectCallback here, since the balancer needs its own
            HttpHandler = new SocketsHttpHandler { EnableMultipleHttp2Connections = true, KeepAlivePingDelay = TimeSpan.FromSeconds(1), KeepAlivePingTimeout = TimeSpan.FromSeconds(1) },
            ServiceProvider = new ServiceCollection()
                .AddSingleton<ResolverFactory>(new StaticResolverFactory(_ => [.. copies.Select(port => new BalancerAddress("127.0.0.1", port))]))
                .BuildServiceProvider(),
            ServiceConfig = Balanced(way == Hedged)
        })
        : GrpcChannel.ForAddress($"http://127.0.0.1:{relay}", new GrpcChannelOptions { HttpHandler = Handler(way), DisposeHttpClient = true });

    private static ServiceConfig Balanced(bool hedged)
    {
        var config = new ServiceConfig { LoadBalancingConfigs = { new RoundRobinConfig() } };
        if (hedged)
            config.MethodConfigs.Add(new MethodConfig
            {
                Names = { MethodName.Default },
                HedgingPolicy = new HedgingPolicy { MaxAttempts = 2, HedgingDelay = TimeSpan.FromSeconds(0.5), NonFatalStatusCodes = { StatusCode.Unavailable } }
            });
        return config;
    }

    private static SocketsHttpHandler Pinging(int seconds)
    {
        var handler = Line.Plain();
        handler.KeepAlivePingDelay = handler.KeepAlivePingTimeout = TimeSpan.FromSeconds(seconds);
        return handler;
    }
}

// One connection to Fleet, as it is after the first call
public sealed class Line(int number) : IDisposable
{
    private readonly HttpMessageInvoker _calls = new(Plain());

    public int Number => number;

    // Async, so that a line that another call has just given up fails in the task, as one that breaks does
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token) => await _calls.SendAsync(call, token);

    // Takes no new call. The connection closes once the calls on it have ended
    public void Dispose() => _calls.Dispose();

    // With a ConnectCallback of its own, Grpc.Net.Client leaves the handler alone (grpc/grpc-dotnet issue 2777)
    public static SocketsHttpHandler Plain() => new()
    {
        ConnectCallback = async (context, token) =>
        {
            var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            try
            {
                await socket.ConnectAsync(context.DnsEndPoint, token);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }
    };

    // The same call once more. What a try has sent can't be sent again, so each has a request of its own
    public static async Task<Func<HttpRequestMessage>> CopiesOfAsync(HttpRequestMessage call, CancellationToken token)
    {
        var body = await call.Content!.ReadAsByteArrayAsync(token);
        return () =>
        {
            var copy = new HttpRequestMessage(call.Method, call.RequestUri) { Version = call.Version, VersionPolicy = call.VersionPolicy, Content = new ByteArrayContent(body) };
            foreach (var header in call.Headers) copy.Headers.TryAddWithoutValidation(header.Key, header.Value);
            foreach (var header in call.Content.Headers) copy.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            return copy;
        };
    }
}

// Redial: after a second without an answer the try is broken off, its connection is given up, and the call goes out again over a
// new one. The deadline that the caller gave ends it. A connection that breaks is given up at once
public sealed class RedialHandler : HttpMessageHandler
{
    private readonly Lock _lock = new();
    private Line _current = new(0);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        var copy = await Line.CopiesOfAsync(call, token);
        while (true)
        {
            var line = _current;
            var patience = CancellationTokenSource.CreateLinkedTokenSource(token);
            patience.CancelAfter(TimeSpan.FromSeconds(1));
            try
            {
                var answer = await line.SendAsync(copy(), patience.Token);
                patience.CancelAfter(Timeout.Infinite);
                return answer;
            }
            catch (Exception) when (!token.IsCancellationRequested)
            {
                GiveUp(line);
                if (!patience.IsCancellationRequested) await Task.Delay(100, token); // It broke, and the next can break as fast
            }
        }
    }

    private void GiveUp(Line line)
    {
        lock (_lock)
        {
            if (_current != line) return;
            _current = new Line(line.Number + 1);
        }

        line.Dispose();
    }

    protected override void Dispose(bool disposing) => _current.Dispose();
}

// Beside: after a second without an answer the call goes out once more over a new connection, and the tries before it go on. The
// first answer counts, and its connection is the one that later calls take
public sealed class BesideHandler : HttpMessageHandler
{
    private readonly Lock _lock = new();
    private Line _current = new(0);
    private int _lines;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        var copy = await Line.CopiesOfAsync(call, token);
        var over = CancellationTokenSource.CreateLinkedTokenSource(token);
        List<(Task<HttpResponseMessage> Answer, Line Line, CancellationTokenSource Stop)> tries = [];
        HashSet<Line> tried = [], own = [];
        try
        {
            while (true)
            {
                // Another call may have found a connection that answers. If not, this one opens its own
                var line = _current;
                if (!tried.Add(line))
                {
                    line = new Line(Interlocked.Increment(ref _lines));
                    tried.Add(line);
                    own.Add(line);
                }

                var stop = CancellationTokenSource.CreateLinkedTokenSource(over.Token);
                tries.Add((line.SendAsync(copy(), stop.Token), line, stop));

                var next = Task.Delay(TimeSpan.FromSeconds(1), over.Token);
                while (true)
                {
                    var first = await Task.WhenAny([next, .. tries.Select(x => x.Answer)]);
                    token.ThrowIfCancellationRequested();
                    if (first == next) break;

                    var done = tries.Single(x => x.Answer == first);
                    tries.Remove(done);
                    if (done.Answer.IsCompletedSuccessfully)
                    {
                        Answered(done.Line, own);
                        foreach (var other in tries) other.Stop.Cancel();
                        return await done.Answer;
                    }

                    next = Task.Delay(100, over.Token); // It broke, and the next can break as fast
                }
            }
        }
        catch
        {
            over.Cancel();
            foreach (var line in own) line.Dispose();
            throw;
        }
        finally
        {
            foreach (var other in tries) _ = other.Answer.ContinueWith(x => x.Exception, TaskContinuationOptions.OnlyOnFaulted); // Nobody waits for it
        }
    }

    private void Answered(Line line, HashSet<Line> own)
    {
        Line? before = null;
        lock (_lock)
            if (line.Number > _current.Number) (before, _current) = (_current, line);

        before?.Dispose();
        foreach (var other in own)
            if (other != _current) other.Dispose();
    }

    protected override void Dispose(bool disposing) => _current.Dispose();
}
