namespace CritterCabs.Fleet.Specs;

/// <summary>
/// The cabs, drivers, terminals and shifts of the specs, with the ids they have in the Event Model.
/// </summary>
public static class Known
{
    public static readonly Guid Cab12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c12");
    public static readonly Guid Cab7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000c7");
    public static readonly Guid Cab99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c99");
    public static readonly Guid Driver4 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000d4");
    public static readonly Guid Driver9 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000d9");
    public static readonly Guid Driver99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000d99");
    public static readonly Guid Shift1 = Guid.Parse("01a2df48-7f00-7000-8000-000000000001");
    public static readonly Guid Shift2 = Guid.Parse("01a2e46e-db00-7000-8000-000000000002");
    public static readonly Guid Shift3 = Guid.Parse("01a2df3f-5740-7000-8000-000000000003");
    public static readonly Guid Ride1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a1");
    public static readonly Guid Ride2 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a2");
    public static readonly Guid Ride3 = Guid.Parse("01a2df9a-e4c0-7000-8000-0000000000a3");
    public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
    public static readonly Guid Offer2 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f2");
    public static readonly Guid Offer3 = Guid.Parse("01a2df9a-e4c0-7000-8000-0000000000f3");
    public static readonly Guid Offer4 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f4");
    public static readonly Guid TerminalE12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e12");
    public static readonly Guid TerminalE13 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e13");
    public static readonly Guid TerminalE7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000e7");
    public static readonly Guid TerminalE99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e99");

    public static DateTimeOffset Jan(int day, int hour, int minute, int second = 0) =>
        new(2027, 1, day, hour, minute, second, TimeSpan.Zero);
}
