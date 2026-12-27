using System.Net;
using System.Net.Http.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Net.Client;
using TUnit.Core.Interfaces;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// The whole company as Aspire starts it, with no service's settings given here. It is the settings in the AppHost that are
/// tested: what the services do is held by the other tests.
/// </summary>
[ClassDataSource<Company>(Shared = SharedType.PerTestSession)]
public class WholeCompany(Company company)
{
    [Test]
    public async Task Dispatch_takes_a_ride()
    {
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        var ride = Guid.CreateVersion7();

        var answer = await dispatch.PostAsJsonAsync("/rides", new RequestRide(ride, "Harbour", "Pier 7"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.Created);
        await Assert.That((await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status).IsEqualTo("Looking for a cab");
    }

    [Test]
    public async Task Fleet_answers_over_both_its_ports()
    {
        using var office = company.App.CreateHttpClient("fleet", "http");
        using var channel = GrpcChannel.ForAddress(company.App.GetEndpoint("fleet", "grpc"));

        await Assert.That(await office.GetStringAsync("/cabs/on-shift")).IsEqualTo("[]");
        await Assert.That((await new FleetCalls.FleetCallsClient(channel).FindFreeCabAsync(new CabWanted { Zone = "Harbour" })).Cab).IsNull();
    }

    /// <summary>
    /// A shift and a ride, from the start of the one to its end. The office puts a cab on shift, Dispatch finds it for a ride, and
    /// its driver says yes, picks the customer up, drops them off and goes home. So each of the two has the other's right address.
    /// The last of the tests here, since the others count on a company with no cab
    /// </summary>
    [Test]
    [DependsOn(nameof(Dispatch_takes_a_ride))]
    [DependsOn(nameof(Fleet_answers_over_both_its_ports))]
    public async Task A_shift_and_a_ride_run_from_end_to_end()
    {
        using var fleet = company.App.CreateHttpClient("fleet", "http");
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        var now = DateTimeOffset.UtcNow;
        var terminal = Guid.CreateVersion7();
        var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(12, now)));
        var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(4, now)));
        (await fleet.PutAsJsonAsync($"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now))).EnsureSuccessStatusCode();

        // A cab takes its first message some 13 seconds after a start of Fleet. Until then it has no terminal to start a shift with
        var shift = new StartShift(cab, Guid.CreateVersion7(), driver, terminal, "Harbour", now);
        await Assert.That(async () => (await fleet.PostAsJsonAsync($"/cabs/{cab}/shifts", shift)).StatusCode)
            .Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));
        await Assert.That(async () => (await fleet.GetFromJsonAsync<CabOnShift[]>("/cabs/on-shift"))!.Length)
            .Eventually(cabs => cabs.IsEqualTo(1), TimeSpan.FromSeconds(10));

        await dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"));
        Task<TerminalScreen?> Screen() => fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen");
        async Task<string> StatusOf(Guid? asked) => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{asked}"))!.Status;

        // The driver has only what the cab's terminal shows. The offer can be for the ride of another test here
        TerminalScreen screen = null!;
        await Assert.That(async () => (screen = (await Screen())!).Status)
            .Eventually(status => status.IsEqualTo("Offer"), TimeSpan.FromSeconds(10));
        var (offer, ride) = (screen.OfferId!.Value, screen.RideId);
        (await fleet.PostAsJsonAsync($"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();

        await Assert.That(async () => (screen = (await Screen())!).Status)
            .Eventually(status => status.IsEqualTo("On the way"), TimeSpan.FromSeconds(10));
        var customer = (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!;
        await Assert.That(customer.Status).IsEqualTo("On the way");
        await Assert.That(screen).IsEqualTo(new TerminalScreen(cab, "On the way", RideId: ride, Zone: "Harbour", Address: customer.Address));

        (await fleet.PostAsJsonAsync($"/cabs/{cab}/rides/{ride}/pick-up", new PickUpCustomer(cab, ride!.Value, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();

        await Assert.That(() => StatusOf(ride)).Eventually(status => status.IsEqualTo("On board"), TimeSpan.FromSeconds(10));

        (await fleet.PostAsJsonAsync($"/cabs/{cab}/rides/{ride}/drop-off", new DropOffCustomer(cab, ride.Value, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();

        await Assert.That(() => StatusOf(ride)).Eventually(status => status.IsEqualTo("Dropped off"), TimeSpan.FromSeconds(10));

        // The cab can have its next offer by now, for the other ride here. The end of the shift ends that too
        (await fleet.PostAsJsonAsync($"/cabs/{cab}/shifts/{shift.ShiftId}/end", new EndShift(cab, shift.ShiftId, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
        await Assert.That(async () => (await Screen())!.Status).Eventually(status => status.IsEqualTo("Off shift"), TimeSpan.FromSeconds(10));
    }

    private static async Task<Guid> IdOf(Task<HttpResponseMessage> created) => await (await created).Content.ReadFromJsonAsync<Guid>();

    /// <summary>
    /// The console asks each service about the messages it has given up on. It has to have heard from the service to ask, and the
    /// service has to hear the question
    /// </summary>
    [Test]
    public async Task CritterWatch_and_both_services_hear_each_other()
    {
        using var console = company.App.CreateHttpClient("critterwatch", "http");

        await Assert.That(async () => (await console.GetFromJsonAsync<Answers>("/api/critterwatch/dlq/groups"))!.Services
                .Where(service => service.DatabasesAnswered == 1).Select(service => service.ServiceName))
            .Eventually(services => services.IsEquivalentTo(["Dispatch", "Fleet"]), TimeSpan.FromSeconds(30));
    }

    private record Answers(Answer[] Services);

    private record Answer(string ServiceName, int DatabasesAnswered);
}

public class Company : IAsyncInitializer, IAsyncDisposable
{
    private DistributedApplication? _app;

    public DistributedApplication App => _app!;

    public async Task InitializeAsync()
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(patience.Token);
        _app = await builder.BuildAsync(patience.Token);
        await _app.StartAsync(patience.Token);
        await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
    }
}
