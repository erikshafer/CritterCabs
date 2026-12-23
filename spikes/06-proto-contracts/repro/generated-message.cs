// What is left of a class generated from a .proto file after Wolverine's default serializer. In this folder: dotnet run --file generated-message.cs
#:property PublishAot=false
#:project Protos
#:package WolverineFx
#:package WolverineFx.RuntimeCompilation

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Repro;
using Wolverine;
using Wolverine.Tracking;
using Wolverine.Transports.Tcp;

using var host = await Host.CreateDefaultBuilder()
    .UseEnvironment("Development")
    .ConfigureLogging(x => x.ClearProviders())
    .UseWolverine(opts =>
    {
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(ParcelHandler));
        opts.PublishMessage<Parcel>().ToPort(5463);
        opts.ListenAtPort(5463);
    })
    .StartAsync();

await SendAsync(new Parcel { Tags = { "a", "b" }, Rating = 5, Street = "Main" });
await SendAsync(new Parcel());

async Task SendAsync(Parcel parcel)
{
    Console.WriteLine($"sent:     {ParcelHandler.Says(parcel)}");
    var session = await host.TrackActivity().IncludeExternalTransports().SendMessageAndWaitAsync(parcel);
    Console.WriteLine($"          errors: {session.AllExceptions().Count}");
}

public class ParcelHandler
{
    public static void Handle(Parcel parcel) => Console.WriteLine($"received: {Says(parcel)}");

    public static string Says(Parcel x) =>
        $"tags [{string.Join(", ", x.Tags)}], rating {(x.HasRating ? x.Rating : "not set")}, place {x.PlaceCase} '{(x.HasStreet ? x.Street : x.HasStand ? x.Stand : "")}'";
}
