using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Dispatch as Fleet sees it: it takes what a cab says. The tests that run both services hold that the real one hears the same
/// calls.
/// </summary>
public class FakeDispatch : DispatchCalls.DispatchCallsClient
{
    public List<CabYes> Yeses { get; } = [];
    public List<CabNo> Nos { get; } = [];
    public List<CabPickUp> PickUps { get; } = [];
    public List<CabDropOff> DropOffs { get; } = [];

    /// <summary>What the next call fails with. None, unless a test says so</summary>
    public Exception? Fails { get; set; }

    public void Forget()
    {
        Yeses.Clear();
        Nos.Clear();
        PickUps.Clear();
        DropOffs.Clear();
        Fails = null;
    }

    public override AsyncUnaryCall<Empty> TakeYesAsync(CabYes request, CallOptions options) => Take(request, options, Yeses);

    public override AsyncUnaryCall<Empty> TakeNoAsync(CabNo request, CallOptions options) => Take(request, options, Nos);

    public override AsyncUnaryCall<Empty> TakePickUpAsync(CabPickUp request, CallOptions options) => Take(request, options, PickUps);

    public override AsyncUnaryCall<Empty> TakeDropOffAsync(CabDropOff request, CallOptions options) => Take(request, options, DropOffs);

    private AsyncUnaryCall<Empty> Take<T>(T request, CallOptions options, List<T> heard)
    {
        // Without one, a Dispatch that hangs would hold the message for a minute
        if (options.Deadline is null) throw new InvalidOperationException("The call has no deadline");

        var answer = Task.FromResult(new Empty());
        if (Fails is { } failure) answer = Task.FromException<Empty>(failure);
        else heard.Add(request);

        Fails = null;
        return new(answer, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
    }
}
