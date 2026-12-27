using System.Net;
using System.Net.Http.Json;
using CritterCabs.Dispatch.CabRide;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Whoever asks for a ride makes its id. What that takes beside the specs of the Event Model is tested here: many calls at
/// once, an id that nobody made, and an id that Dispatch never got.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
public class RideIds(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task One_request_sent_eight_times_at_once_is_one_ride()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        // In a step, which waits for the ride's first look for a cab too. That could still run in the next spec, and fail it
        HttpResponseMessage[] answers = [];
        await WhenTracked("one request is posted eight times at once", async () => answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => http.PostAsJsonAsync("/rides", new RequestRide(Ride1, "Harbour", "1 Quay Street")))));

        foreach (var answer in answers)
        {
            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.Created);
            await Assert.That(answer.Headers.Location?.ToString()).IsEqualTo($"/rides/{Ride1}");
        }

        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        await Assert.That(await session.Events.QueryRawEventDataOnly<RideRequested>().CountAsync()).IsEqualTo(1);
    }

    // The eight above only sometimes meet at the same instant. Here the other call always saves the ride after this one has
    // looked for it
    [Test]
    public async Task The_second_of_two_at_the_same_instant_gets_the_same_answer()
    {
        GivenTheTimeIs(Jan(4, 8, 0));
        WhileActingOn<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenNothingCaused();
    }

    [Test]
    public async Task An_id_of_all_zeros_is_refused()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        using var answer = await http.PostAsJsonAsync("/rides", new RequestRide(Guid.Empty, "Harbour", "1 Quay Street"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("A ride needs an id");
    }

    [Test]
    public async Task A_ride_that_nobody_asked_for_is_not_found()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        using var answer = await http.GetAsync($"/rides/{Ride99}");

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("There is no such ride");
    }
}
