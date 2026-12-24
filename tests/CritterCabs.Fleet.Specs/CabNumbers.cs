using System.Net;
using System.Net.Http.Json;
using CritterCabs.Fleet.CabShift;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// No two cabs share a number, however close together they are commissioned. A spec has one act, so this is a test of its
/// own and not a spec of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class CabNumbers(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task Of_eight_cabs_commissioned_at_once_with_one_number_one_is_saved()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        var answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => http.PostAsJsonAsync("/cabs", new CommissionCab(12, Jan(1, 9, 0)))));

        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Created)).IsEqualTo(1);
        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Conflict)).IsEqualTo(7);

        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        await Assert.That(await session.Query<Cab>().CountAsync(x => x.CabNumber == 12)).IsEqualTo(1);
        await Assert.That(await session.Events.QueryRawEventDataOnly<CabCommissioned>().CountAsync()).IsEqualTo(1);
    }
}
