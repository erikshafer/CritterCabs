namespace CritterCabs.Contracts;

/// <summary>
/// The parts of the city. A cab says where it is by naming one, and a customer says where the ride starts. Dispatch and
/// Fleet have this one list between them.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
