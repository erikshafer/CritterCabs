namespace CritterCabs.Contracts;

/// <summary>
/// Why a ride is cancelled. Dispatch takes no other reason, and a release brings the reason to Fleet word for word.
/// </summary>
public static class CancelReasons
{
    public const string CustomerCancelled = "Customer cancelled";
    public const string NoShow = "No-show";

    /// <summary>Fleet sends a cab that is released with this one to the back of the line. With any other the cab keeps its place</summary>
    public const string CabCantCome = "Cab can't come";

    public static bool Has(string reason) => reason is CustomerCancelled or NoShow or CabCantCome;
}
