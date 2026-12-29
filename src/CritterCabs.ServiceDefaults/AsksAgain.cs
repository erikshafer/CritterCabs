using System.Threading.RateLimiting;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// Calls a service that runs in several copies behind one address. By itself a gRPC client keeps one connection for as long as it
/// lasts, and so stays with a copy that hangs. Here a call that has no answer after a second goes out again over a new connection,
/// which can end at another copy, and the tries before it go on. The first answer counts, and later calls take its connection.
/// <para>
/// So the service can get a call twice, and each call through here has to change nothing the second time.
/// </para>
/// </summary>
public sealed class AsksAgain : HttpMessageHandler
{
    /// <summary>The service answers in milliseconds. One that needs longer is slow, or hangs</summary>
    public static readonly TimeSpan Patience = TimeSpan.FromSeconds(1);

    // Without a limit, more tries can keep a service down that is only overloaded (spikes/08-leave-a-hung-copy/FINDINGS.md). A copy
    // that hangs needs one for each call of its first second or two, and a few more
    private readonly TokenBucketRateLimiter _moreTries = new(new()
    {
        TokenLimit = 20, TokensPerPeriod = 2, ReplenishmentPeriod = TimeSpan.FromSeconds(1), AutoReplenishment = true
    });

    private readonly Lock _lock = new();
    private Connection _current = new(0);
    private int _opened;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        await call.Content!.LoadIntoBufferAsync(token); // Each try sends it once more

        using var over = CancellationTokenSource.CreateLinkedTokenSource(token);
        Dictionary<Task<HttpResponseMessage>, Connection> open = [];
        List<Connection> tried = [];
        try
        {
            while (true)
            {
                // Another call may have found a connection that answers. If not, this one opens its own
                var connection = tried.Contains(_current) ? new Connection(Interlocked.Increment(ref _opened)) : _current;
                tried.Add(connection);
                open.Add(SendOverAsync(connection), connection);

                var patience = Task.Delay(Patience, over.Token);
                while (true)
                {
                    var first = await Task.WhenAny([patience, .. open.Keys]);
                    token.ThrowIfCancellationRequested();

                    if (first is not Task<HttpResponseMessage> answer)
                    {
                        if (_moreTries.AttemptAcquire().IsAcquired) break;
                        patience = Task.Delay(Patience, over.Token);
                    }
                    else if (answer.IsCompletedSuccessfully)
                    {
                        KeepNewest(open[answer]);
                        return await answer;
                    }
                    else
                    {
                        // The call fails as it would without all this, unless another call has just given that connection up
                        open.Remove(answer);
                        if (open.Count > 0) continue;
                        if (tried.Contains(_current)) return await answer;
                        break;
                    }
                }
            }
        }
        finally
        {
            await over.CancelAsync();
            foreach (var connection in tried)
                if (connection != _current) connection.Calls.Dispose();
        }

        // Async, so that a connection that is given up at this instant fails in the task, as one that breaks does
        async Task<HttpResponseMessage> SendOverAsync(Connection connection)
        {
            var copy = new HttpRequestMessage(call.Method, call.RequestUri) { Version = call.Version, VersionPolicy = call.VersionPolicy, Content = call.Content };
            foreach (var (name, values) in call.Headers) copy.Headers.TryAddWithoutValidation(name, values);
            return await connection.Calls.SendAsync(copy, over.Token);
        }
    }

    private void KeepNewest(Connection answered)
    {
        Connection before;
        lock (_lock)
        {
            if (answered.Number <= _current.Number) return;
            (before, _current) = (_current, answered);
        }

        before.Calls.Dispose();
    }

    protected override void Dispose(bool disposing)
    {
        _current.Calls.Dispose();
        _moreTries.Dispose();
    }

    /// <summary>
    /// One connection to the service. Disposed of, it takes no new call, and closes once the calls on it have ended. Grpc.Net.Client
    /// doesn't see the handler in it, and so can't break it as in grpc/grpc-dotnet issue 2777
    /// </summary>
    private sealed record Connection(int Number)
    {
        public HttpMessageInvoker Calls { get; } = new(new SocketsHttpHandler());
    }
}
