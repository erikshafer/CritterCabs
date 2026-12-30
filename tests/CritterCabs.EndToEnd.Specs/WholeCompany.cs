using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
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
    /// The last of the tests here but one, since the others count on a company with no cab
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

    /// <summary>
    /// The copy of Fleet that hands out the cabs, the leader, stands still while twelve cabs have a ride. The other copy takes all of
    /// the cabs over, so each driver gets on with the ride, and Dispatch finds them for twelve more. With twelve, some of the cabs live
    /// in the copy that stands still. What a driver does goes straight to the other one here, since Aspire goes on sending calls to both
    /// </summary>
    [Test]
    [DependsOn(nameof(A_shift_and_a_ride_run_from_end_to_end))]
    [DependsOn(nameof(CritterWatch_and_both_services_hear_each_other))]
    public async Task The_cabs_go_on_within_15_seconds_when_the_leader_hangs()
    {
        using var fleet = company.App.CreateHttpClient("fleet", "http");
        var cabs = await Task.WhenAll(Enumerable.Range(41, 12).Select(number => OnShiftAsync(fleet, number)));
        await AskForRidesAsync(cabs.Length);
        var rides = await Task.WhenAll(cabs.Select(cab => WithARideAsync(fleet, cab)));

        using (var hung = await company.StopTheLeaderAsync())
        {
            await Task.WhenAll(cabs.Zip(rides, (cab, ride) => PickUpAsync(hung.TheOther, cab, ride))).WaitAsync(TimeSpan.FromSeconds(15));
            await Task.WhenAll(cabs.Zip(rides, (cab, ride) => DropOffAsync(hung.TheOther, cab, ride)));

            await AskForRidesAsync(cabs.Length);
            rides = await Task.WhenAll(cabs.Select(cab => WithARideAsync(hung.TheOther, cab)));
        }

        // The copy that stood still goes on, and these rides end too
        await Task.WhenAll(cabs.Zip(rides, async (cab, ride) =>
        {
            await PickUpAsync(fleet, cab, ride);
            await DropOffAsync(fleet, cab, ride);
            await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/shifts/{cab.ShiftId}/end", new EndShift(cab.Id, cab.ShiftId, DateTimeOffset.UtcNow));
        }));

        // Dispatch notes each question and each offer that got no answer
        var log = (await company.CopiesOfAsync("dispatch", 1)).Single().Log;
        await Assert.That(log).Contains("Now listening on").And.DoesNotContain("Fleet did not say").And.DoesNotContain("did not reach Fleet");
    }

    /// <summary>
    /// One of the two copies of Fleet dies while twelve cabs have a ride, and each ride goes on to its end. Its driver sees only the
    /// stream that the cab's terminal holds open, which breaks for some of them, and shows the next offer all the same. With twelve,
    /// both copies hold some of the cabs, whichever dies. The last of the tests here, since a dead copy stays dead
    /// </summary>
    [Test]
    [DependsOn(nameof(The_cabs_go_on_within_15_seconds_when_the_leader_hangs))]
    public async Task A_ride_goes_on_when_the_copy_of_Fleet_that_holds_its_cab_dies()
    {
        using var fleet = company.App.CreateHttpClient("fleet", "http");
        var cabs = await Task.WhenAll(Enumerable.Range(21, 12).Select(number => OnShiftAsync(fleet, number)));
        var terminals = cabs.Select(cab => new Terminal(company.App.GetEndpoint("fleet", "grpc"), cab.Id)).ToArray();
        await AskForRidesAsync(cabs.Length);
        var rides = await Task.WhenAll(cabs.Zip(terminals, SeesARideAsync));

        await company.KillACopyOfFleetAsync();

        await Task.WhenAll(cabs.Zip(rides, async (cab, ride) =>
        {
            await PickUpAsync(fleet, cab, ride);
            await DropOffAsync(fleet, cab, ride);
        }));

        await AskForRidesAsync(cabs.Length);
        await Task.WhenAll(cabs.Zip(terminals, SeesARideAsync));
        await Assert.That(terminals.Sum(terminal => terminal.Streams)).IsGreaterThan(cabs.Length);
        foreach (var terminal in terminals) await terminal.DisposeAsync();

        // Its driver says yes to the offer, and Dispatch confirms the ride
        async Task<Guid> SeesARideAsync(CabAtWork cab, Terminal terminal)
        {
            await SayYesAsync(fleet, cab, Guid.Parse((await terminal.UntilAsync("Offer", TimeSpan.FromSeconds(60))).OfferId));
            return Guid.Parse((await terminal.UntilAsync("On the way", TimeSpan.FromSeconds(60))).RideId);
        }
    }

    private record CabAtWork(Guid Id, Guid ShiftId);

    private static async Task<CabAtWork> OnShiftAsync(HttpClient fleet, int number)
    {
        var (now, terminal, shift) = (DateTimeOffset.UtcNow, Guid.CreateVersion7(), Guid.CreateVersion7());
        var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(number, now)));
        var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(number, now)));
        await SendAsync(fleet, HttpMethod.Put, $"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now));
        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab}/shifts", new StartShift(cab, shift, driver, terminal, "Harbour", now));
        return new CabAtWork(cab, shift);
    }

    private async Task AskForRidesAsync(int count)
    {
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        await Task.WhenAll(Enumerable.Range(1, count).Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
    }

    /// <summary>The driver says yes to the next offer, and Dispatch confirms the ride. The screen is read, and no stream brings it</summary>
    private static async Task<Guid> WithARideAsync(HttpClient fleet, CabAtWork cab)
    {
        await SayYesAsync(fleet, cab, (await ScreenAsync("Offer")).OfferId!.Value);
        return (await ScreenAsync("On the way")).RideId!.Value;

        async Task<TerminalScreen> ScreenAsync(string status)
        {
            TerminalScreen screen = null!;
            await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab.Id}/screen"))!).Status)
                .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(60));
            return screen;
        }
    }

    private static Task SayYesAsync(HttpClient fleet, CabAtWork cab, Guid offer) =>
        SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/offers/{offer}/accept", new AcceptOffer(cab.Id, offer, DateTimeOffset.UtcNow));

    private async Task PickUpAsync(HttpClient fleet, CabAtWork cab, Guid ride)
    {
        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/rides/{ride}/pick-up", new PickUpCustomer(cab.Id, ride, DateTimeOffset.UtcNow));
        await UntilAsync(ride, "On board");
    }

    private async Task DropOffAsync(HttpClient fleet, CabAtWork cab, Guid ride)
    {
        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/rides/{ride}/drop-off", new DropOffCustomer(cab.Id, ride, DateTimeOffset.UtcNow));
        await UntilAsync(ride, "Dropped off");
    }

    /// <summary>A terminal sends again until it has its 202: the cab can lag behind, and the copy that has the call can die with it</summary>
    private static async Task SendAsync(HttpClient fleet, HttpMethod method, string address, object command) => await Assert.That(async () =>
    {
        try
        {
            return (await fleet.SendAsync(new HttpRequestMessage(method, address) { Content = JsonContent.Create(command, command.GetType()) })).StatusCode;
        }
        catch (HttpRequestException)
        {
            return HttpStatusCode.ServiceUnavailable;
        }
    }).Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));

    private async Task UntilAsync(Guid ride, string status)
    {
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
            .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(30));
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

    // Aspire builds the company at each start, and two builds at the same time can clash over one file
    private static readonly SemaphoreSlim OneStartAtATime = new(1);

    /// <summary>What the AppHost is started with</summary>
    protected virtual string[] Settings => [];

    public async Task InitializeAsync()
    {
        await OneStartAtATime.WaitAsync();
        try
        {
            using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(Settings, patience.Token);
            _app = await builder.BuildAsync(patience.Token);
            await _app.StartAsync(patience.Token);
            await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
        }
        finally
        {
            OneStartAtATime.Release();
        }
    }

    /// <summary>The copies of a service that run, and all that each has said</summary>
    public async Task<(ResourceEvent Copy, string Log)[]> CopiesOfAsync(string service, int count)
    {
        Dictionary<string, ResourceEvent> copies = [];
        await foreach (var copy in App.ResourceNotifications.WatchAsync())
        {
            if (copy.Resource.Name == service) copies[copy.ResourceId] = copy;
            if (copies.Count == count) break;
        }
        return await Task.WhenAll(copies.Values.Select(async copy =>
        {
            var log = new StringBuilder();
            await foreach (var lines in App.Services.GetRequiredService<ResourceLoggerService>().GetAllAsync(copy.ResourceId))
                foreach (var line in lines) log.AppendLine(line.Content);
            return (copy, $"{log}");
        }));
    }

    /// <summary>Ends one copy's process at once, as a crash does. It has no time to hand its cabs over. Aspire has to see it end, or the kill hit something else</summary>
    public async Task KillACopyOfFleetAsync()
    {
        var copy = await App.ResourceNotifications.WaitForResourceAsync("fleet", copy => ProcessOf(copy) is not null);
        Process.GetProcessById(ProcessOf(copy)!.Value).Kill();
        await App.ResourceNotifications.WaitForResourceAsync("fleet", now => now.ResourceId == copy.ResourceId && now.Snapshot.State?.Text == KnownResourceStates.Finished)
            .WaitAsync(TimeSpan.FromSeconds(15));
    }

    /// <summary>Lets the copy that hands out the cabs stand still, until what this gives back is disposed. A copy says at its start which of Wolverine's nodes it is</summary>
    public async Task<HungCopy> StopTheLeaderAsync()
    {
        await using var fleet = new NpgsqlConnection(await App.GetConnectionStringAsync("fleet-db"));
        await fleet.OpenAsync();
        await using var asking = new NpgsqlCommand("select node_id from fleet.wolverine_node_assignments where id like 'wolverine://leader%'", fleet);
        var node = await asking.ExecuteScalarAsync();

        var copies = await CopiesOfAsync("fleet", 2);
        var leader = copies.Single(copy => copy.Log.Contains($"Starting agents for Node {node}")).Copy;
        var other = copies.Single(copy => copy.Copy != leader).Copy;
        return new HungCopy(ProcessOf(leader)!.Value, new Uri(other.Snapshot.EnvironmentVariables.Single(setting => setting.Name == "Kestrel__Endpoints__Http__Url").Value!));
    }

    private static int? ProcessOf(ResourceEvent copy) =>
        copy.Snapshot.Properties.FirstOrDefault(property => property.Name == "executable.pid")?.Value is { } id ? Convert.ToInt32(id) : null;

    public async ValueTask DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
    }
}
