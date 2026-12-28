using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CritterCabs.Simulator;

/// <summary>What a service answered. A refusal has a reason</summary>
public record Answer(HttpStatusCode Status, JsonElement Body)
{
    public bool IsYes => (int)Status < 300;

    public string Reason => Body.ValueKind == JsonValueKind.Object && Body.TryGetProperty("detail", out var detail) ? $"{detail}" : $"{Status}";
}

/// <summary>
/// The company as seen from outside: Fleet and Dispatch over HTTP, and the address where Fleet takes the terminals' gRPC calls.
/// </summary>
public class Company(Uri fleet, Uri terminals, Uri dispatch)
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(5) };

    public Uri Terminals => terminals;

    public Task<Answer> FleetAsync(HttpMethod method, string path, object? command, CancellationToken token) =>
        SendAsync(method, new Uri(fleet, path), command, token);

    public Task<Answer> DispatchAsync(HttpMethod method, string path, object? command, CancellationToken token) =>
        SendAsync(method, new Uri(dispatch, path), command, token);

    /// <summary>How a ride stands, as its customer reads it</summary>
    public async Task<string> StatusOfAsync(Guid rideId, CancellationToken token) =>
        $"{(await DispatchAsync(HttpMethod.Get, $"/rides/{rideId}", null, token)).Body.GetProperty("status")}";

    /// <summary>The shift that a cab has on the office's board</summary>
    public async Task<Guid?> ShiftOfAsync(Guid cabId, CancellationToken token)
    {
        var board = await FleetAsync(HttpMethod.Get, "/cabs/on-shift", null, token);
        return board.Body.EnumerateArray()
            .Where(cab => cab.GetProperty("cabId").GetGuid() == cabId)
            .Select(cab => (Guid?)cab.GetProperty("shiftId").GetGuid())
            .FirstOrDefault();
    }

    /// <summary>
    /// Sends until there is an answer, since a copy of Fleet can die with the call, and PostgreSQL can be away. Whatever is sent here
    /// can be sent twice, and changes nothing the second time.
    /// </summary>
    private async Task<Answer> SendAsync(HttpMethod method, Uri address, object? command, CancellationToken token)
    {
        for (var tries = 1; ; tries++)
        {
            try
            {
                using var request = new HttpRequestMessage(method, address) { Content = command is null ? null : JsonContent.Create(command) };
                using var response = await _http.SendAsync(request, token);
                if ((int)response.StatusCode < 500)
                {
                    var body = await response.Content.ReadAsStringAsync(token);
                    return new Answer(response.StatusCode, body.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(body));
                }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException && !token.IsCancellationRequested) { }

            if (tries % 20 == 0) Console.WriteLine($"No answer yet from {address}, after {tries} tries");
            await Task.Delay(TimeSpan.FromSeconds(0.5), token);
        }
    }
}
