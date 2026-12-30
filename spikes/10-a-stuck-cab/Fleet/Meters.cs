using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Spike10.Fleet;

// What an exporter would get of Wolverine's instruments and of its traces
public sealed class Meters
{
    private readonly ConcurrentDictionary<string, double> _values = new();
    private readonly ConcurrentDictionary<string, long> _spans = new();
    private readonly ConcurrentDictionary<string, string> _open = new();
    private readonly MeterListener _meters = new();

    public Meters()
    {
        _meters.InstrumentPublished = (instrument, listener) =>
        {
            if (!instrument.Meter.Name.StartsWith("Wolverine")) return;
            _values.TryAdd($"{instrument.Name} (published)", 1);
            listener.EnableMeasurementEvents(instrument);
        };
        _meters.SetMeasurementEventCallback<int>((x, value, tags, _) => Take(x, value, tags));
        _meters.SetMeasurementEventCallback<long>((x, value, tags, _) => Take(x, value, tags));
        _meters.SetMeasurementEventCallback<double>((x, value, tags, _) => Take(x, value, tags));
        _meters.Start();

        ActivitySource.AddActivityListener(new ActivityListener
        {
            ShouldListenTo = source => source.Name == "Wolverine",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStarted = x => _open[x.Id!] = x.OperationName,
            ActivityStopped = x =>
            {
                _open.TryRemove(x.Id!, out _);
                _spans.AddOrUpdate($"{x.OperationName}{(x.GetTagItem("wolverine.actor.id") is { } id ? $" of {id}" : "")}", 1, (_, count) => count + 1);
            }
        });
    }

    // A counter's sum, a histogram's count and highest, a gauge's newest
    private void Take(Instrument instrument, double value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        var name = instrument.Name;
        foreach (var (key, tag) in tags)
            if (key is not "source" and not "wolverine.actor.alias" and not "wolverine.actor.topology") name += $" {key.Split('.')[^1]}={tag}";
        if (instrument.GetType().Name.StartsWith("Observable")) _values[name] = value;
        else if (instrument.GetType().Name.StartsWith("Histogram"))
        {
            _values.AddOrUpdate($"{name} (count)", 1, (_, old) => old + 1);
            _values.AddOrUpdate($"{name} (highest)", value, (_, old) => Math.Max(old, value));
        }
        else _values.AddOrUpdate(name, value, (_, old) => old + value);
    }

    public object Read()
    {
        _meters.RecordObservableInstruments();
        return new { Values = _values.ToDictionary(), Spans = _spans.ToDictionary(), Open = _open.Values.CountBy(x => x).ToDictionary() };
    }
}

// Keeps what a console would be told of the steps
public class Observer : Wolverine.Actors.IActorProgressObserver
{
    public ValueTask OnProgressAsync(Wolverine.Actors.ActorProgress progress)
    {
        Out.Tell($"STEP {progress.Transition}, expects progress within {progress.ExpectedProgressWithin?.TotalSeconds.ToString() ?? "-"} s");
        return ValueTask.CompletedTask;
    }
}
