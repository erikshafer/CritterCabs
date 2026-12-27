using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CritterCabs.Dispatch.CabRide;
using Microsoft.AspNetCore.TestHost;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every endpoint refuses, whichever slice it belongs to. The rules are no slice's own, so these are tests and not
/// specs of the Event Model. A new endpoint adds its command here.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class EveryEndpoint(DispatchHost dispatch)
{
    public static IEnumerable<(string, string, object)> Commands() =>
    [
        ("POST", "/rides", new RequestRide(Ride1, "Harbour", "1 Quay Street")),
        ("POST", $"/rides/{Ride1}/cancel", new CancelRide(Ride1, "Customer cancelled")),
    ];

    // A field that is left out is not read as an empty id
    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_command_that_leaves_a_field_out_is_refused(string method, string address, object command)
    {
        using var http = dispatch.Host.GetTestServer().CreateClient();
        var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();

        foreach (var field in whole.Select(x => x.Key).ToArray())
        {
            var body = whole.DeepClone().AsObject();
            body.Remove(field);

            using var request = new HttpRequestMessage(new HttpMethod(method), address) { Content = JsonContent.Create(body) };
            using var answer = await http.SendAsync(request);

            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.UnprocessableEntity).Because($"{field} is left out");
            await Assert.That(await answer.Content.ReadAsStringAsync()).Contains(field);
        }
    }

    [Test]
    public async Task A_cancel_that_names_another_ride_than_its_address_is_refused()
    {
        using var http = dispatch.Host.GetTestServer().CreateClient();

        using var answer = await http.PostAsJsonAsync($"/rides/{Ride99}/cancel", new CancelRide(Ride1, "Customer cancelled"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two rides");
    }
}
