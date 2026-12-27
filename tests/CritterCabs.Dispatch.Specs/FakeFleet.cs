using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Fleet as Dispatch sees it: it says which cab is free, and takes each offer, confirmation and release. The tests that run both services hold that the
/// real one hears the same calls.
/// </summary>
public class FakeFleet : FleetCalls.FleetCallsClient
{
    /// <summary>The cab that is free. None, unless a spec says so</summary>
    public FoundCab? FreeCab { get; set; }

    public List<CabWanted> Searches { get; } = [];
    public List<RideOffer> Offers { get; } = [];
    public List<RideConfirmation> Confirmations { get; } = [];
    public List<CabRelease> Releases { get; } = [];

    /// <summary>Why Fleet refuses each offer. It takes them, unless a spec says so</summary>
    public string? Refuses { get; set; }

    /// <summary>What the next confirmation or release fails with. None, unless a test says so</summary>
    public Exception? Fails { get; set; }

    public void Forget()
    {
        (FreeCab, Refuses, Fails) = (null, null, null);
        Searches.Clear();
        Offers.Clear();
        Confirmations.Clear();
        Releases.Clear();
    }

    public override AsyncUnaryCall<CabAnswer> FindFreeCabAsync(CabWanted request, CallOptions options)
    {
        Searches.Add(request);
        return Answer(new CabAnswer { Cab = FreeCab });
    }

    public override AsyncUnaryCall<OfferAnswer> OfferRideAsync(RideOffer request, CallOptions options)
    {
        Offers.Add(request);
        return Answer(Refuses is null ? new OfferAnswer() : new OfferAnswer { Refusal = Refuses });
    }

    public override AsyncUnaryCall<Empty> ConfirmRideAsync(RideConfirmation request, CallOptions options) => Take(request, Confirmations);

    public override AsyncUnaryCall<Empty> ReleaseCabAsync(CabRelease request, CallOptions options) => Take(request, Releases);

    private AsyncUnaryCall<Empty> Take<T>(T request, List<T> heard)
    {
        if (Fails is not { } failure)
        {
            heard.Add(request);
            return Answer(new Empty());
        }

        Fails = null;
        return Answer(Task.FromException<Empty>(failure));
    }

    private static AsyncUnaryCall<T> Answer<T>(T answer) => Answer(Task.FromResult(answer));

    private static AsyncUnaryCall<T> Answer<T>(Task<T> answer) =>
        new(answer, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
}
