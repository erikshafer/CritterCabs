using Marten;
using Npgsql;

namespace Spike10.Fleet;

// The ways in which a handler never returns, until this copy is told to let go
public class Trouble(Settings settings)
{
    public const int LockOfAnother = 10; // The advisory lock that the measuring program holds, for Queues
    private readonly TaskCompletionSource _letGo = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly ManualResetEventSlim _letGoThreads = new();
    private long _counted;

    // Also for whatever comes later
    public void LetGo()
    {
        _letGo.TrySetResult();
        _letGoThreads.Set();
    }

    public async Task<WasStuck> GetIntoAsync(string way, string? onlyAt, Guid cab, int no, int attempt, IDocumentSession session, CancellationToken token)
    {
        if (onlyAt == null || onlyAt == settings.Copy)
        {
            Out.Tell($"STUCK {cab} {no} {attempt}");
            var told = 0;
            void TellOfToken()
            {
                if (Interlocked.Exchange(ref told, 1) == 0) Out.Tell($"TOKEN {cab} {no} {attempt}");
            }

            await using var cancelled = token.Register(TellOfToken);
            try
            {
                await WaitAsync(way, session, token);
            }
            catch (Exception e)
            {
                if (token.IsCancellationRequested) TellOfToken(); // The way may have heard of it first
                Out.Tell($"THREW {cab} {no} {attempt} {e.GetType().Name}");
                throw;
            }

            if (token.IsCancellationRequested) TellOfToken();
            Out.Tell($"LEFT {cab} {no} {attempt}");
        }

        return new WasStuck(no, settings.Copy, DateTimeOffset.UtcNow);
    }

    private async Task WaitAsync(string way, IDocumentSession session, CancellationToken token)
    {
        switch (way)
        {
            case "Heeds":
                await _letGo.Task.WaitAsync(token);
                break;
            case "Returns": // Heeds it as well, but ends as if all was well
                try { await _letGo.Task.WaitAsync(token); }
                catch (OperationCanceledException) { }
                break;
            case "Deaf":
                await _letGo.Task;
                break;
            case "Blocks":
                _letGoThreads.Wait(CancellationToken.None);
                break;
            case "Spins":
                while (!_letGoThreads.IsSet) _counted++;
                break;
            case "Holds": // The session keeps the transaction, and its connection, until the cab's events are saved
                await session.BeginTransactionAsync(token);
                await using (var command = new NpgsqlCommand("select 1")) // Npgsql begins it in PostgreSQL only with the first command
                await using (await session.ExecuteReaderAsync(command, token)) { }
                await _letGo.Task;
                break;
            case "Queues":
                await using (var command = new NpgsqlCommand($"select pg_advisory_xact_lock({LockOfAnother})"))
                await using (await session.ExecuteReaderAsync(command, token)) { }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(way), way, null);
        }
    }
}
