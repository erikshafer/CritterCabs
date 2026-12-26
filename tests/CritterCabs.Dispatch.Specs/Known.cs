namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// The rides, offers and cabs of the specs, with the ids they have in the Event Model.
/// </summary>
public static class Known
{
    public static readonly Guid Ride1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a1");
    public static readonly Guid Ride99 = Guid.Parse("01a2dfb6-5c00-7000-8000-000000000a99");
    public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
    public static readonly Guid Offer4 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f4");
    public static readonly Guid Offer7 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f7");
    public static readonly Guid Cab7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000c7");
    public static readonly Guid Cab12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c12");

    public static DateTimeOffset Jan(int day, int hour, int minute, int second = 0) =>
        new(2027, 1, day, hour, minute, second, TimeSpan.Zero);
}
