namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// The parts of the city. A cab says where it is by naming one.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
