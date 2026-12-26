using CritterCabs.Contracts;
using Grpc.Core;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Fleet as Dispatch sees it: it says which cab is free, and takes each offer. The tests that run both services hold that the
/// real one hears the same calls.
/// </summary>
public class FakeFleet : FleetCalls.FleetCallsClient
{
    /// <summary>The cab that is free. None, unless a spec says so</summary>
    public FoundCab? FreeCab { get; set; }

    public List<CabWanted> Searches { get; } = [];
    public List<RideOffer> Offers { get; } = [];

    public void Forget()
    {
        FreeCab = null;
        Searches.Clear();
        Offers.Clear();
    }

    public override AsyncUnaryCall<CabAnswer> FindFreeCabAsync(CabWanted request, CallOptions options)
    {
        Searches.Add(request);
        return Answer(new CabAnswer { Cab = FreeCab });
    }

    public override AsyncUnaryCall<OfferAnswer> OfferRideAsync(RideOffer request, CallOptions options)
    {
        Offers.Add(request);
        return Answer(new OfferAnswer());
    }

    private static AsyncUnaryCall<T> Answer<T>(T answer) =>
        new(Task.FromResult(answer), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
}
