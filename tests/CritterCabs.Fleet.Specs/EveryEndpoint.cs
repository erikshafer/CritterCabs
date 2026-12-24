using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
    public static IEnumerable<(string, object)> Commands() =>
    [
        ("/cabs", new CommissionCab(12, Jan(1, 9, 0))),
        ("/drivers", new OnboardDriver(4, Jan(1, 9, 0))),
        .. CommandsToCab12(Cab12),
    ];

    public static IEnumerable<(string, object)> CommandsToCab12(Guid address) =>
    [
        ($"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
    ];

    public static IEnumerable<(string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);

    // A field that is left out is not read as an empty id or the year 1
    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_command_that_leaves_a_field_out_is_refused(string address, object command)
    {
        using var http = fleet.Host.GetTestServer().CreateClient();
        var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();

        foreach (var field in whole.Select(x => x.Key).ToArray())
        {
            var body = whole.DeepClone().AsObject();
            body.Remove(field);

            var answer = await http.PostAsJsonAsync(address, body);

            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.UnprocessableEntity).Because($"{field} is left out");
            await Assert.That(await answer.Content.ReadAsStringAsync()).Contains(field);
        }
    }

    [Test]
    [MethodDataSource(nameof(CommandsSentToAnotherCab))]
    public async Task A_command_that_names_another_cab_than_its_address_is_refused(string address, object command)
    {
        using var http = fleet.Host.GetTestServer().CreateClient();

        var answer = await http.PostAsJsonAsync(address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two cabs");
    }
}
