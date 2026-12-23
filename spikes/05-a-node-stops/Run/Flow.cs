namespace Spike05.Run;

// What became of the numbered messages of one cab, read from its stream
public class Flow(List<Moved> handled, int sent, DateTimeOffset stop, Stage stage)
{
    // A message that was handled after one with a higher number
    public record Late(Moved Message, int Places);

    public List<Moved> Handled { get; } = handled;
    public int Lost { get; } = Enumerable.Range(1, sent).Except(handled.Select(x => x.No)).Count();
    public int Twice { get; } = handled.GroupBy(x => x.No).Count(x => x.Count() > 1);
    public Late[] LateOnes { get; } = FindLate(handled);

    private static Late[] FindLate(List<Moved> handled)
    {
        List<Late> late = [];
        for (var i = 0; i < handled.Count; i++)
        {
            var places = handled.Take(i).Count(x => x.No > handled[i].No);
            if (places > 0) late.Add(new Late(handled[i], places));
        }

        return [.. late];
    }

    private double After(DateTimeOffset at) => (at - stop).TotalSeconds;

    // The longest time between two handled messages, and when it began
    public string Silence(DateTimeOffset? from = null, DateTimeOffset? to = null)
    {
        var times = Handled.Select(x => x.At).Where(x => (from == null || x >= from) && (to == null || x <= to)).Order().ToArray();
        if (times.Length < 2) return "?";
        var (gap, start) = times.Zip(times.Skip(1), (a, b) => (Gap: b - a, Start: a)).MaxBy(x => x.Gap);
        return $"{gap.TotalSeconds:0.0} s, from {After(start):+0.0;-0.0} s";
    }

    public DateTimeOffset? FirstOn(string node) => Handled.Where(x => x.Node == node).Select(x => (DateTimeOffset?)x.At).Min();

    // The moment the last message that had waited for more than a second was handled
    public DateTimeOffset? CaughtUp => Handled.Where(x => x.At > stop && x.At - x.SentAt > TimeSpan.FromSeconds(1)).Select(x => (DateTimeOffset?)x.At).Max();

    public string Fate(string stoppedInbox)
    {
        var text = $"sent {sent}, handled {Handled.Select(x => x.No).Distinct().Count()}, lost {Lost}, handled twice {Twice}, late {LateOnes.Length}";
        if (LateOnes.Length == 0) return text;
        var waits = LateOnes.Select(x => (x.Message.At - x.Message.SentAt).TotalSeconds).ToArray();
        var worst = LateOnes.MaxBy(x => x.Places)!;
        var where = LateOnes.GroupBy(x => Where(x.Message, stoppedInbox)).OrderBy(x => x.Key).Select(x => $"{x.Count()} {x.Key}");
        return $"{text}, by up to {worst.Places} places (message {worst.Message.No} came after {Handled.TakeWhile(x => x != worst.Message).Max(x => x.No)}), after waiting {waits.Min():0.0} to {waits.Max():0.0} s; at the stop: {string.Join(", ", where)}";
    }

    private string Where(Moved message, string stoppedInbox)
    {
        var places = stage.Watcher.Places.GetValueOrDefault(message.MessageId, []);
        if (message.SentAt > stop) return places.Any(x => x.Where == "queue") ? "not yet sent, and then waited in the queue" : "not yet sent, and never seen in the queue";
        return stage.Watcher.WhereAt(message.MessageId, stop) switch
        {
            "queue" when places.Any(x => x.Where == stoppedInbox) => "in the queue, and then taken in by the node as it stopped",
            "queue" => "in the queue",
            { } place when place == stoppedInbox => "taken in by the node that stopped",
            { } place => place,
            null => "not seen anywhere"
        };
    }
}
