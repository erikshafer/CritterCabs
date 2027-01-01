using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.RegularExpressions;
using CritterCabs.Contracts;

namespace CritterCabs.Simulator;

/// <summary>What the drivers and the customers have seen, for the lines on the console and for the verdict at the end.</summary>
public partial class Tally
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ConcurrentDictionary<Guid, Ride> _rides = new();
    private readonly ConcurrentDictionary<string, int> _cabOf = new();
    private readonly ConcurrentDictionary<int, TimeSpan> _saidYes = new();
    private readonly ConcurrentQueue<TimeSpan> _untilConfirmed = new();
    private readonly ConcurrentDictionary<string, int> _refusals = new();
    private readonly ConcurrentDictionary<string, byte> _droppedOff = new();
    private readonly int[] _answers = new int[3];
    private int _streams;
    private int _wrong;

    /// <summary>A ride as its customer sees it, and how long they waited until a cab was on its way</summary>
    private record Ride(string Status, TimeSpan AskedAt, TimeSpan? Waited = null);

    public ICollection<Guid> Rides => _rides.Keys;

    public static bool IsOver(string status) => status is "Dropped off" or "Cancelled" or "No cab found";

    public bool WasDroppedOff(Guid rideId) => _droppedOff.ContainsKey($"{rideId}");

    public void Say(string line) => Console.WriteLine($"{_clock.Elapsed:hh\\:mm\\:ss}  {line}");

    /// <summary>Said at once, since a day without a time has no verdict</summary>
    public void IsWrong(string what)
    {
        Interlocked.Increment(ref _wrong);
        Say($"WRONG: {what}");
    }

    public void StreamOpened() => Interlocked.Increment(ref _streams);

    public void Asked(Guid rideId) => _rides[rideId] = new Ride("Looking for a cab", _clock.Elapsed);

    public void Saw(Guid rideId, string status)
    {
        var was = _rides[rideId];
        _rides[rideId] = was with { Status = status, Waited = was.Waited ?? (status is "On the way" or "On board" ? _clock.Elapsed - was.AskedAt : null) };
    }

    public void Answered(int cab, ScreenShown screen, int answer)
    {
        Interlocked.Increment(ref _answers[answer]);
        if (answer == 0) _saidYes[cab] = _clock.Elapsed;
        Say($"Cab {cab} {answer switch { 0 => "says yes", 1 => "says no", _ => "does not answer" }}: a ride from {screen.Zone}");
    }

    public void OnTheWay(int cab, ScreenShown screen)
    {
        if (_saidYes.TryRemove(cab, out var yes)) _untilConfirmed.Enqueue(_clock.Elapsed - yes);
        Say($"Cab {cab} is on the way to {screen.Address}");
    }

    public void OnBoard(int cab, ScreenShown screen)
    {
        if (_cabOf.GetOrAdd(screen.RideId, cab) is var other && other != cab) IsWrong($"Ride {screen.RideId} is in cab {other} and in cab {cab}");
        Say($"Cab {cab} has its customer on board");
    }

    public void DroppedOff(int cab, ScreenShown screen)
    {
        _droppedOff[screen.RideId] = 0;
        Say($"Cab {cab} has dropped its customer off");
    }

    public void LostRide(int cab, ScreenShown screen) => Say($"Cab {cab} is free again: {screen.Notice}");

    public void Refused(string reason) => _refusals.AddOrUpdate(Number().Replace(reason, "N"), 1, (_, times) => times + 1);

    public void SayHowItGoes()
    {
        var by = _rides.Values.CountBy(ride => ride.Status).ToDictionary();
        int Of(string status) => by.GetValueOrDefault(status);
        Say($"== {_rides.Count} rides: {Of("Looking for a cab")} looking for a cab, {Of("On the way")} on the way, {Of("On board")} on board, " +
            $"{Of("Dropped off")} dropped off, {Of("Cancelled")} cancelled, {Of("No cab found")} with no cab found. " +
            $"The drivers: {_answers[0]} yes, {_answers[1]} no, {_answers[2]} no answer. {_streams} streams opened");
    }

    /// <summary>The last lines, and whether all was well</summary>
    public bool Verdict()
    {
        // Rides can all end without a cab, and a day like that is no good one
        if (_rides.Values.All(ride => ride.Status != "Dropped off")) IsWrong("No customer has been driven anywhere");

        SayHowItGoes();
        Say($"== From the request to a cab: {Times(_rides.Values.Select(ride => ride.Waited).OfType<TimeSpan>())}");
        Say($"== From the yes to the address: {Times(_untilConfirmed)}");
        foreach (var (reason, times) in _refusals) Say($"== Refused {times} times: {reason}");
        return Ends("All is well: every ride has ended, and every driver is home");

        static string Times(IEnumerable<TimeSpan> all) =>
            all.Select(time => time.TotalSeconds).Order().ToArray() is { Length: > 0 } sorted
                ? $"{sorted[sorted.Length / 2]:0.0} seconds as the median, {sorted[^1]:0.0} at most"
                : "never";
    }

    /// <summary>The last lines of a day that someone stopped, and whether nothing wrong was seen until then</summary>
    public bool Stopped()
    {
        SayHowItGoes();
        return Ends("Stopped. Nothing wrong was seen, and the open rides stay open");
    }

    private bool Ends(string well)
    {
        Say(_wrong == 0 ? well : $"Not all is well. Lines above that say WRONG: {_wrong}");
        return _wrong == 0;
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex Number();
}
