namespace Spike07.Run;

// What a terminal got, beside what its cab recorded
public class Received(Arrival[] arrivals, List<OfferMade> recorded, DateTimeOffset from)
{
    // Those that the cab recorded once the terminal was there
    public int Recorded { get; } = recorded.Count;
    public int Got { get; } = arrivals.Select(x => x.Offer.No).Distinct().Count();
    public int[] Lost { get; } = [.. recorded.Select(x => x.No).Except(arrivals.Select(x => x.Offer.No))];
    public int Twice { get; } = arrivals.GroupBy(x => x.Offer.No).Count(x => x.Count() > 1);

    // The offers, each at its first arrival, are in the order in which the cab recorded them
    public bool InOrder { get; } = arrivals.Select(x => x.Offer.No).Distinct().SequenceEqual(recorded.Select(x => x.No).Where(arrivals.Select(x => x.Offer.No).ToHashSet().Contains));

    public string Text
    {
        get
        {
            var text = $"recorded {Recorded}, got {Got}, lost {Lost.Length}, twice {Twice}, {(InOrder ? "in the cab's order" : "NOT in the cab's order")}";
            if (Got == 0) return text;
            var late = arrivals.Select(x => (x.At - x.Offer.RecordedAt.ToDateTimeOffset()).TotalMilliseconds).Order().ToArray();
            return $"{text}, late {Ms(Median(late))}, at most {Ms(late[^1])}, silent for {Silence([.. arrivals.Select(x => x.At)], from)}";
        }
    }

    public static double Median(double[] sorted) => sorted.Length % 2 == 1 ? sorted[sorted.Length / 2] : (sorted[sorted.Length / 2 - 1] + sorted[sorted.Length / 2]) / 2;

    public static string Ms(double ms) => ms < 1000 ? $"{ms:0} ms" : $"{ms / 1000:0.0} s";

    // The longest time between two, and when it began, counted from the stop
    public static string Silence(DateTimeOffset[] times, DateTimeOffset from)
    {
        if (times.Length < 2) return "?";
        var sorted = times.Order().ToArray();
        var (gap, start) = sorted.Zip(sorted.Skip(1), (a, b) => (Gap: b - a, Start: a)).MaxBy(x => x.Gap);
        return $"{gap.TotalSeconds:0.0} s from {(start - from).TotalSeconds:+0.0;-0.0} s";
    }

    // The cab recorded an offer after a later one
    public static int OutOfOrder(List<OfferMade> recorded)
    {
        var (late, highest) = (0, 0);
        foreach (var offer in recorded)
        {
            if (offer.No < highest) late++;
            highest = Math.Max(highest, offer.No);
        }

        return late;
    }
}
