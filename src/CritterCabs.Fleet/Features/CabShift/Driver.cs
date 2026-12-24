namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// A person who takes the company's cabs out, known by a number and no name.
/// </summary>
public class Driver
{
    public Guid Id { get; set; }
    public int DriverNumber { get; set; }

    public void Apply(DriverOnboarded e) => DriverNumber = e.DriverNumber;
}
