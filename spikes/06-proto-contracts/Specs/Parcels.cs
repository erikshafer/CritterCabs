using System.Collections.Concurrent;
using System.Text;
using Bobcat;
using Bobcat.TUnit;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.Runtime;
using Wolverine.Runtime.Serialization;

namespace Spike06.Specs;

// Measure 5. A class of the .proto file as a Wolverine message of its own, on Wolverine's default serializer
[BobcatFeature("A generated class as a message"), BobcatScenario]
[ClassDataSource<WithParcels>(Shared = SharedType.None)]
public class Parcels(WithParcels pair) : PairSpec(pair)
{
    private static readonly Timestamp At = Timestamp.FromDateTimeOffset(new DateTimeOffset(2026, 12, 23, 9, 30, 0, TimeSpan.Zero).AddTicks(1_234_567));

    [Test]
    [Arguments("a rating of 0, two tags and a street", "postgresql://parcels"), Arguments("a rating of 0, two tags and a street", "local://parcels")]
    [Arguments("no rating, no tags and a stand", "postgresql://parcels"), Arguments("no rating, no tags and a stand", "local://parcels")]
    [Arguments("only a text", "postgresql://parcels"), Arguments("only a text", "local://parcels")]
    public async Task a_parcel_is_sent(string what, string queue)
    {
        DeadLettersFailTheAct = false;
        var parcel = what switch
        {
            "a rating of 0, two tags and a street" => new Parcel { Text = "Ann's", At = At, Rating = 0, Tags = { "a", "b" }, Street = "Main" },
            "no rating, no tags and a stand" => new Parcel { Text = "Bo's", At = At, Stand = 4 },
            _ => new Parcel { Text = "Cy's" }
        };
        await WhenTracked("a parcel is sent", async bus => await bus.EndpointFor(new Uri(queue)).SendAsync(parcel));

        var got = Pair.Caller.Services.GetRequiredService<GotParcels>().All.SingleOrDefault();
        var shape = $"{(queue.StartsWith("local") ? "A durable local queue" : "A PostgreSQL queue")}, {what}";
        Line("5", shape, "1", $"sent {Say(parcel)}; the handler got {(got == null ? "nothing" : $"{(ReferenceEquals(got.Parcel, parcel) ? "the same object" : "a copy")} {Say(got.Parcel)}")}; "
            + (got?.Stored is { } stored ? $"the stored body, read back: {Say(stored)}; the stored body: {got.Body}; " : "") + $"error: {LastAct.Error?.GetType().Name ?? "none"}");
    }

    public static string Say(Parcel x) =>
        $"[text \"{x.Text}\", at {x.At?.ToDateTimeOffset().ToString("O") ?? "not set"}, rating {(x.HasRating ? x.Rating : "not set")}, tags {(x.Tags.Count == 0 ? "none" : string.Join("+", x.Tags))}, place {x.PlaceCase switch
        {
            Parcel.PlaceOneofCase.Street => $"street \"{x.Street}\"",
            Parcel.PlaceOneofCase.Stand => $"stand {x.Stand}",
            _ => "not set"
        }}]";
}

public record GotParcel(Parcel Parcel, string? Body, Parcel? Stored);

public class GotParcels
{
    public ConcurrentQueue<GotParcel> All { get; } = [];
}

public static class ParcelHandler
{
    public static async Task Handle(Parcel parcel, Envelope envelope, GotParcels got, IWolverineRuntime runtime, IConfiguration configuration)
    {
        if (envelope.Destination?.Scheme != "local")
        {
            got.All.Enqueue(new(parcel, null, null));
            return;
        }

        // What Wolverine would read if the process had stopped here
        await using var connection = new NpgsqlConnection(configuration.GetConnectionString("postgres"));
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("select body from caller.wolverine_incoming_envelopes where id = @id", connection);
        command.Parameters.AddWithValue("id", envelope.Id);
        var stored = EnvelopeSerializer.Deserialize((byte[])(await command.ExecuteScalarAsync())!);
        got.All.Enqueue(new(parcel, Encoding.UTF8.GetString(stored.Data!), (Parcel)runtime.Options.DefaultSerializer.ReadFromData(typeof(Parcel), stored)));
    }
}

public class WithParcels : InMemory
{
    protected override void AlsoConfigure(IServiceCollection services)
    {
        services.AddSingleton<GotParcels>();
        services.ConfigureWolverine(opts =>
        {
            // Both services are given this, and only the caller has the PostgreSQL queues
            if (opts.ServiceName != "caller") return;
            opts.Discovery.IncludeType(typeof(ParcelHandler));
            opts.ListenToPostgresqlQueue("parcels");
            opts.LocalQueue("parcels").UseDurableInbox();
        });
    }
}
