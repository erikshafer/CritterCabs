using System.Collections.Concurrent;
using System.Diagnostics;
using System.Formats.Tar;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text.Json;
using Npgsql;

namespace Spike08.Run;

public record LogLine(string Resource, DateTimeOffset At, string Text);

// One copy of Fleet in the company: its name in Aspire, its process, the port on which it takes gRPC, and its node in Wolverine
public record FleetCopy(string Name, int ProcessId, int GrpcPort, Guid Node);

// Who hands out the slots, and who has each of the four, at one moment
public record Slots(DateTimeOffset At, Guid Leader, Dictionary<int, Guid> Owners);

// The whole company, started from a throwaway copy of src/ outside the repo, with one of the ways put into its Calls.cs
public sealed class Company : IAsyncDisposable
{
    private const string Base = "1ca749eda9aac240d3e07505caf23731a3bea43e";
    private static readonly ConcurrentDictionary<Company, byte> All = new();
    private readonly string _folder;
    private readonly ConcurrentQueue<LogLine> _logs = new();
    private readonly ConcurrentQueue<Slots> _slots = new();
    private readonly CancellationTokenSource _stop = new();
    private Process? _host, _logReader;
    private Task _watching = Task.CompletedTask;
    private string _connection = "";

    public FleetCopy[] Copies { get; private set; } = [];
    public int FleetPort { get; private set; }
    public LogLine[] Logs => [.. _logs];
    public Slots[] Slots => [.. _slots];

    private string AppHost => Path.Combine(_folder, "src", "CritterCabs.AppHost");

    private Company(string folder) => _folder = folder;

    // The patch is null for a company that calls as today
    public static async Task<Company> StartAsync(string? patch, int seconds)
    {
        var company = new Company(Directory.CreateTempSubdirectory("spike-8-").FullName);
        All[company] = 0;
        try
        {
            await company.CopyAsync(patch);
            await company.StartAsync(seconds);
            return company;
        }
        catch
        {
            await company.DisposeAsync();
            throw;
        }
    }

    private async Task CopyAsync(string? patch)
    {
        var tar = Path.Combine(_folder, "src.tar");
        await RunAsync("git", ["-c", "core.autocrlf=false", "archive", "-o", tar, Base, "global.json", "Directory.Packages.props", "src"], Path.GetFullPath(Path.Combine(Child.Spike, "..", "..")));
        await TarFile.ExtractToDirectoryAsync(tar, _folder, false);
        if (patch != null)
        {
            // Git may have checked the patch out with Windows' line ends
            var lines = Path.Combine(_folder, patch);
            await File.WriteAllTextAsync(lines, (await File.ReadAllTextAsync(Path.Combine(Child.Spike, "company", patch))).ReplaceLineEndings("\n"));
            await RunAsync("git", ["apply", lines], _folder);
        }

        foreach (var project in new[] { "AppHost", "Console", "Dispatch", "Fleet", "Simulator" })
            await RunAsync("dotnet", ["build", Path.Combine(_folder, "src", $"CritterCabs.{project}"), "--nologo", "-v", "q"], _folder);
    }

    private async Task StartAsync(int seconds)
    {
        var info = new ProcessStartInfo("dotnet", [Path.Combine("bin", "Debug", "net11.0", "CritterCabs.AppHost.dll"), $"--Simulator:Seconds={seconds}"])
        {
            WorkingDirectory = AppHost, RedirectStandardOutput = true
        };

        // What its launch settings say, with ports of its own
        info.Environment["DOTNET_ENVIRONMENT"] = info.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        info.Environment["ASPIRE_ALLOW_UNSECURED_TRANSPORT"] = "true";
        info.Environment["ASPNETCORE_URLS"] = $"http://localhost:{Child.FreePort()}";
        info.Environment["ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL"] = $"http://localhost:{Child.FreePort()}";
        info.Environment["ASPIRE_RESOURCE_SERVICE_ENDPOINT_URL"] = $"http://localhost:{Child.FreePort()}";

        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _host = Process.Start(info)!;
        Leash.Add(_host);
        _host.OutputDataReceived += (_, e) =>
        {
            if (e.Data?.Contains("Distributed application started") == true) started.TrySetResult();
        };
        _host.BeginOutputReadLine();
        await started.Task.WaitAsync(TimeSpan.FromMinutes(3));

        _logReader = Process.Start(Aspire(["logs", "--follow", "--timestamps", "--format", "Json"]))!;
        Leash.Add(_logReader);
        _logReader.OutputDataReceived += (_, e) => Read(e.Data);
        _logReader.BeginOutputReadLine();

        // Aspire says which container is this company's. The order in which containers start does not
        JsonElement[] resources = [];
        await UntilAsync(async () =>
        {
            resources = await DescribeAsync();
            return resources.Count(x => Is(x, "fleet") && IsHealthy(x)) == 2 && resources.Any(x => Is(x, "dispatch") && IsHealthy(x));
        }, "Fleet and Dispatch are well", 180);

        var container = resources.Single(x => Is(x, "postgres") && x.GetProperty("resourceType").GetString() == "Container");
        var id = Property(container, "container.id").GetString()!;
        var password = (await RunAsync("docker", ["exec", id, "printenv", "POSTGRES_PASSWORD"], _folder)).Trim();
        var port = new Uri(container.GetProperty("urls")[0].GetProperty("url").GetString()!).Port;
        _connection = $"Host=localhost;Port={port};Username=postgres;Password={password}";

        var fleet = resources.Where(x => Is(x, "fleet")).ToArray();
        FleetPort = new Uri(resources.Single(x => Is(x, "dispatch")).GetProperty("environment").GetProperty("Services__Fleet").GetString()!).Port;
        await UntilAsync(() => Task.FromResult(fleet.All(x => NodeOf(Name(x)) != null)), "each copy has said which node it is");
        Copies = [.. fleet.Select(x => new FleetCopy(Name(x), Property(x, "executable.pid").GetInt32(),
            new Uri(x.GetProperty("environment").GetProperty("Kestrel__Endpoints__Grpc__Url").GetString()!).Port, NodeOf(Name(x))!.Value))];

        _watching = WatchSlotsAsync();
        await UntilAsync(() => Task.FromResult(Slots.LastOrDefault() is { } slots && slots.Leader != Guid.Empty && slots.Owners.CountBy(x => x.Value).All(x => x.Value == 2) && slots.Owners.Count == 4), "each copy has two slots");
    }

    public Task StartSimulatorAsync() => AspireAsync("resource", "simulator", "start");

    private Guid? NodeOf(string name)
    {
        const string says = "Starting agents for Node ";
        return Logs.Where(x => x.Resource == name && x.Text.Contains(says)).Select(x => (Guid?)Guid.Parse(x.Text.Split(says)[1][..36])).LastOrDefault();
    }

    private async Task WatchSlotsAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                var rows = await QueryAsync("fleet", "select id, node_id from fleet.wolverine_node_assignments", x => (Id: x.GetString(0), Node: x.GetGuid(1)));
                _slots.Enqueue(new Slots(DateTimeOffset.UtcNow, rows.FirstOrDefault(x => x.Id.StartsWith("wolverine://leader")).Node,
                    rows.Where(x => x.Id.Contains("/cabs")).ToDictionary(x => x.Id[^1] - '1', x => x.Node)));
                await Task.Delay(1000, _stop.Token);
            }
            catch (Exception e) when (e is OperationCanceledException or NpgsqlException)
            {
                // The company ends, or its database is not ready
            }
        }
    }

    public async Task<T[]> QueryAsync<T>(string database, string sql, Func<NpgsqlDataReader, T> read)
    {
        await using var connection = new NpgsqlConnection($"{_connection};Database={database};Pooling=false");
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        List<T> rows = [];
        while (await reader.ReadAsync()) rows.Add(read(reader));
        return [.. rows];
    }

    // The open connections at a copy's port. The proxy has made each
    public static HashSet<int> ConnectionsAt(FleetCopy copy) =>
        [.. IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpConnections().Where(x => x.RemoteEndPoint.Port == copy.GrpcPort).Select(x => x.LocalEndPoint.Port)];

    private void Read(string? line)
    {
        if (line is not ['{', ..]) return;
        var log = JsonDocument.Parse(line).RootElement;
        if (log.TryGetProperty("timestamp", out var at) && at.ValueKind == JsonValueKind.String)
            _logs.Enqueue(new LogLine(log.GetProperty("resourceName").GetString()!, at.GetDateTimeOffset(), log.GetProperty("content").GetString()!));
    }

    private async Task<JsonElement[]> DescribeAsync()
    {
        var output = await AspireAsync("describe", "--format", "Json");
        return [.. JsonDocument.Parse(output[output.IndexOf('{')..]).RootElement.GetProperty("resources").EnumerateArray()];
    }

    private Task<string> AspireAsync(params string[] what)
    {
        var info = Aspire(what);
        return RunAsync(info.FileName, info.ArgumentList, info.WorkingDirectory);
    }

    // The command line of the version that src/ pins. The one on the PATH can be older, and not find the AppHost
    private ProcessStartInfo Aspire(string[] what) =>
        new("dotnet", ["tool", "exec", "Aspire.Cli@17.0.2", "--yes", "--", .. what, "--non-interactive", "--nologo"]) { WorkingDirectory = AppHost, RedirectStandardOutput = true, RedirectStandardError = true };

    private static async Task<string> RunAsync(string program, IEnumerable<string> arguments, string folder)
    {
        using var process = Process.Start(new ProcessStartInfo(program, arguments) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true })!;
        var (output, error) = (process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync());
        await process.WaitForExitAsync();
        return process.ExitCode == 0 ? await output : throw new InvalidOperationException($"{program} {string.Join(' ', arguments.Take(3))} ended with {process.ExitCode}: {await output}{await error}");
    }

    public static async Task UntilAsync(Func<Task<bool>> done, string what, int seconds = 60)
    {
        for (var until = DateTimeOffset.UtcNow.AddSeconds(seconds); !await done(); await Task.Delay(500))
            if (DateTimeOffset.UtcNow > until) throw new TimeoutException($"waited {seconds} s until {what}");
    }

    private static string Name(JsonElement resource) => resource.GetProperty("name").GetString()!;
    private static bool Is(JsonElement resource, string name) => resource.GetProperty("displayName").GetString() == name;
    private static bool IsHealthy(JsonElement resource) => resource.TryGetProperty("healthStatus", out var health) && health.GetString() == "Healthy";
    private static JsonElement Property(JsonElement resource, string name) => resource.GetProperty("properties").GetProperty(name);

    // When the program is broken off
    public static void StopAll() => Task.WaitAll([.. All.Keys.Select(x => x.DisposeAsync().AsTask())], TimeSpan.FromSeconds(30));

    // Aspire takes the rest down once its AppHost has gone, the container too
    public async ValueTask DisposeAsync()
    {
        if (!All.TryRemove(this, out _)) return;
        foreach (var copy in Copies) StandStill.GoOn(copy.ProcessId);
        await _stop.CancelAsync();
        await _watching;
        foreach (var process in new[] { _logReader, _host })
        {
            if (process is null) continue;
            if (!process.HasExited) process.Kill(entireProcessTree: process == _logReader);
            await process.WaitForExitAsync();
            process.Dispose();
        }

        for (var tries = 0; Directory.Exists(_folder); tries++)
        {
            try { Directory.Delete(_folder, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException && tries < 60) { await Task.Delay(500); }
        }
    }
}
