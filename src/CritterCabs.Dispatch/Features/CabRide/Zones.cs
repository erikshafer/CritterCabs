namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// The parts of the city. A customer says where the ride starts by naming one, and Fleet has the same list.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
