namespace CritterCabs.Simulator;

/// <summary>What nobody plans: how long something takes, where somebody is, and what they feel like.</summary>
public static class Chance
{
    private static readonly string[] Zones = ["Harbour", "Old Town", "Station", "Airport"];

    public static TimeSpan Seconds(double from, double to) => TimeSpan.FromSeconds(from + Random.Shared.NextDouble() * (to - from));

    public static string Zone() => Zones[Random.Shared.Next(Zones.Length)];

    public static int Of(params ReadOnlySpan<int> percents)
    {
        var rest = Random.Shared.Next(100);
        for (var i = 0; i < percents.Length; i++)
            if ((rest -= percents[i]) < 0) return i;
        return percents.Length;
    }
}
