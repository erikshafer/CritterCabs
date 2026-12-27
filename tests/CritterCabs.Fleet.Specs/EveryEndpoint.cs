using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Microsoft.AspNetCore.TestHost;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every endpoint refuses, whichever slice it belongs to. The rules are no slice's own, so these are tests and not
/// specs of the Event Model. A new endpoint adds its command here.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Fleet")]
public class EveryEndpoint(FleetHost fleet)
{
    public static IEnumerable<(string, string, object)> Commands() =>
    [
        ("POST", "/cabs", new CommissionCab(12, Jan(1, 9, 0))),
        ("POST", "/drivers", new OnboardDriver(4, Jan(1, 9, 0))),
        .. CommandsToCab12(Cab12),
    ];

    public static IEnumerable<(string, string, object)> CommandsToCab12(Guid address) =>
    [
        ("PUT", $"/cabs/{address}/terminal", new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5))),
        ("POST", $"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
        .. CommandsToShift1(address, Shift1),
        .. AnswersToOffer1(address, Offer1),
        .. CommandsToRide1(address, Ride1),
    ];

    public static IEnumerable<(string, string, object)> CommandsToShift1(Guid cab, Guid address) =>
    [
        ("POST", $"/cabs/{cab}/shifts/{address}/zones", new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20))),
        ("POST", $"/cabs/{cab}/shifts/{address}/end", new EndShift(Cab12, Shift1, Jan(4, 18, 0))),
    ];

    public static IEnumerable<(string, string, object)> AnswersToOffer1(Guid cab, Guid address) =>
    [
        ("POST", $"/cabs/{cab}/offers/{address}/accept", new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10))),
        ("POST", $"/cabs/{cab}/offers/{address}/decline", new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10))),
    ];

    public static IEnumerable<(string, string, object)> CommandsToRide1(Guid cab, Guid address) =>
    [
        ("POST", $"/cabs/{cab}/rides/{address}/pick-up", new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10))),
        ("POST", $"/cabs/{cab}/rides/{address}/drop-off", new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25))),
    ];

    public static IEnumerable<(string, string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);

    public static IEnumerable<(string, string, object)> CommandsSentToAnotherShift() => CommandsToShift1(Cab12, Shift2);

    public static IEnumerable<(string, string, object)> AnswersSentToAnotherOffer() => AnswersToOffer1(Cab12, Offer2);

    public static IEnumerable<(string, string, object)> CommandsSentToAnotherRide() => CommandsToRide1(Cab12, Ride2);

    // A field that is left out is not read as an empty id or the year 1
    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_command_that_leaves_a_field_out_is_refused(string method, string address, object command)
    {
        var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();

        foreach (var field in whole.Select(x => x.Key).ToArray())
        {
            var body = whole.DeepClone().AsObject();
            body.Remove(field);

            using var answer = await SendAsync(method, address, body);

            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.UnprocessableEntity).Because($"{field} is left out");
            await Assert.That(await answer.Content.ReadAsStringAsync()).Contains(field);
        }
    }

    [Test]
    [MethodDataSource(nameof(CommandsSentToAnotherCab))]
    public async Task A_command_that_names_another_cab_than_its_address_is_refused(string method, string address, object command)
    {
        using var answer = await SendAsync(method, address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two cabs");
    }

    [Test]
    [MethodDataSource(nameof(CommandsSentToAnotherShift))]
    public async Task A_command_that_names_another_shift_than_its_address_is_refused(string method, string address, object command)
    {
        using var answer = await SendAsync(method, address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two shifts");
    }

    [Test]
    [MethodDataSource(nameof(AnswersSentToAnotherOffer))]
    public async Task An_answer_that_names_another_offer_than_its_address_is_refused(string method, string address, object command)
    {
        using var answer = await SendAsync(method, address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two offers");
    }

    [Test]
    [MethodDataSource(nameof(CommandsSentToAnotherRide))]
    public async Task A_command_that_names_another_ride_than_its_address_is_refused(string method, string address, object command)
    {
        using var answer = await SendAsync(method, address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two rides");
    }

    [Test]
    public async Task The_screen_of_a_cab_that_Fleet_does_not_know_is_not_found()
    {
        using var http = fleet.Host.GetTestServer().CreateClient();
        using var answer = await http.GetAsync($"/cabs/{Cab99}/screen");

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("There is no such cab");
    }

    private async Task<HttpResponseMessage> SendAsync(string method, string address, object body)
    {
        using var http = fleet.Host.GetTestServer().CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), address) { Content = JsonContent.Create(body) };
        return await http.SendAsync(request);
    }
}
