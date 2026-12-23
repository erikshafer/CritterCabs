using System.Runtime.Serialization;
using System.ServiceModel;
using ProtoBuf.Grpc;

namespace Spike04;

// What the caller asks of the other service
[ServiceContract]
public interface IRideCalls
{
    Task<CabAccepted> Assign(AssignCab request, CallContext context = default);
}

[DataContract]
public class AssignCab
{
    [DataMember(Order = 1)] public string Key { get; set; } = "";
    [DataMember(Order = 2)] public Guid RideId { get; set; }
    [DataMember(Order = 3)] public Guid CabId { get; set; }
}

[DataContract]
public class CabAccepted
{
    [DataMember(Order = 1)] public string Customer { get; set; } = "";
    [DataMember(Order = 2)] public string Driver { get; set; } = "";
}

// What the other service asks of the caller
[ServiceContract]
public interface ICabCalls
{
    // A question, answered from the cab's events
    Task<Driver> WhoDrives(WhoDrives request, CallContext context = default);

    // News for the cab, acknowledged at once and sent on to its mailbox
    Task<Acknowledged> RideCancelled(CabsRideCancelled request, CallContext context = default);
}

[DataContract]
public class WhoDrives
{
    [DataMember(Order = 1)] public Guid CabId { get; set; }
}

[DataContract]
public class Driver
{
    [DataMember(Order = 1)] public string Name { get; set; } = "";
}

[DataContract]
public class CabsRideCancelled
{
    [DataMember(Order = 1)] public Guid CabId { get; set; }
    [DataMember(Order = 2)] public Guid RideId { get; set; }
}

[DataContract]
public class Acknowledged;
