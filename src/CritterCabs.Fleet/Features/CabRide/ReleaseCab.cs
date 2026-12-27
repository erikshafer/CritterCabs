using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ReleaseCab.
/// </summary>
public record ReleaseCab(Guid CabId, Guid OfferId, Guid RideId, string Reason, DateTimeOffset SentAt);

/// <summary>
/// emitted by ReleaseCab.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record CabReleased(Guid CabId, Guid RideId, string Reason, DateTimeOffset ReleasedAt);

/// <summary>
/// Sends Dispatch's word on to the cab, which decides. The call is answered once that message is saved, and does not wait for
/// the cab.
/// </summary>
public static class CabReleaseHandler
{
    public static void Validate(CabRelease release)
    {
        Calls.CheckIds(release.CabId, release.OfferId, release.RideId);
        if (release.Reason.Length == 0) throw new ArgumentException("The reason is missing");
        if (release.SentAt is null) throw new ArgumentException("The sent time is missing");
    }

    public static async Task<(Empty, ReleaseCab)> Handle(CabRelease release, IDocumentSession session, CancellationToken token)
    {
        var command = new ReleaseCab(Guid.Parse(release.CabId), Guid.Parse(release.OfferId),
            Guid.Parse(release.RideId), release.Reason, release.SentAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Cab>(command.CabId, token)) throw new KeyNotFoundException("There is no such cab");
        return (new Empty(), command);
    }
}
