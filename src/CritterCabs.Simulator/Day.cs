namespace CritterCabs.Simulator;

/// <summary>
/// A working day: the drivers come, the customers ask, and at the end every ride is seen to its end and the drivers go home.
/// </summary>
public class Day(Company company, int cabs, int customers)
{
    /// <summary>
    /// How long the open rides have at the end. Dispatch looks for a cab for 10 minutes, and with few cabs a ride needs them all. An
    /// offer, a drive and a copy of Fleet that dies can still come after that. What takes longer than this is stuck
    /// </summary>
    private static readonly TimeSpan ForTheRides = TimeSpan.FromMinutes(13);

    /// <summary>How long the drivers then have to get home</summary>
    private static readonly TimeSpan ForTheShifts = TimeSpan.FromMinutes(5);

    private readonly Tally _tally = new();

    /// <summary>Whether all was well</summary>
    public async Task<bool> RunAsync(TimeSpan time, CancellationToken stop)
    {
        using var over = CancellationTokenSource.CreateLinkedTokenSource(stop);
        using var closed = CancellationTokenSource.CreateLinkedTokenSource(over.Token);
        using var home = CancellationTokenSource.CreateLinkedTokenSource(over.Token);

        _tally.Say($"{cabs} drivers and {customers} customers");
        var drivers = AllAsync(cabs, number => new Driver(company, _tally, number).WorkAsync(home.Token, over.Token));
        var asking = AllAsync(customers, _ => new Customer(company, _tally).AskForRidesAsync(closed.Token, over.Token));
        var reporting = ReportAsync(over.Token);

        // Neither ends before its time, unless it fails
        await Task.WhenAny(drivers, asking, Task.Delay(time, stop));
        stop.ThrowIfCancellationRequested();

        _tally.Say("Nobody asks for a ride any more. The open ones go on to their end");
        await closed.CancelAsync();
        await EndsInTimeAsync(asking, "A ride", ForTheRides);
        await home.CancelAsync();
        await EndsInTimeAsync(drivers, "A shift", ForTheShifts);
        await CompareAsync(stop);

        await over.CancelAsync();
        await reporting;
        return _tally.Verdict();

        // One that fails ends the day for all, and not only once the others are done
        async Task AllAsync(int count, Func<int, Task> work) => await Task.WhenAll(Enumerable.Range(1, count).Select(async number =>
        {
            try { await work(number); }
            catch (OperationCanceledException) when (over.IsCancellationRequested) { }
            catch (Exception e)
            {
                _tally.IsWrong($"{e}");
                await over.CancelAsync();
            }
        }));
    }

    /// <summary>For a day that was stopped. Whether nothing wrong was seen until then</summary>
    public bool Stopped() => _tally.Stopped();

    private async Task EndsInTimeAsync(Task work, string what, TimeSpan patience)
    {
        try { await work.WaitAsync(patience); }
        catch (TimeoutException) { _tally.IsWrong($"{what} had not ended after {patience.TotalMinutes} minutes"); }
    }

    /// <summary>
    /// What Dispatch says of each ride has to be what its driver did. A ride can have been driven after its cancel, when that crossed
    /// the pick-up, and the word of a drop-off can take a few seconds to get to Dispatch.
    /// </summary>
    private async Task CompareAsync(CancellationToken stop)
    {
        var until = DateTime.UtcNow + TimeSpan.FromSeconds(10);
        foreach (var rideId in _tally.Rides)
        {
            while (true)
            {
                var (status, driven) = (await company.StatusOfAsync(rideId, stop), _tally.WasDroppedOff(rideId));
                _tally.Saw(rideId, status);
                if (Tally.IsOver(status) && driven == (status == "Dropped off")) break;

                if (DateTime.UtcNow > until)
                {
                    _tally.IsWrong($"Dispatch says \"{status}\" of ride {rideId}, and {(driven ? "a" : "no")} driver has dropped its customer off");
                    break;
                }
                await Task.Delay(TimeSpan.FromSeconds(0.5), stop);
            }
        }
    }

    private async Task ReportAsync(CancellationToken over)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        try { while (await timer.WaitForNextTickAsync(over)) _tally.SayHowItGoes(); }
        catch (OperationCanceledException) { }
    }
}
