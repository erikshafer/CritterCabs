using Microsoft.Extensions.Logging.Abstractions;
using Spike05.Run;
using Testcontainers.PostgreSql;

// dotnet run [-- only <measures>] [at-once <how many databases side by side>], or dotnet run -- hold
int[] Numbers(string name) => [.. args.SkipWhile(x => x != name).Skip(1).TakeWhile(x => int.TryParse(x, out _)).Select(int.Parse)];

await Programs.BuildAsync();
await using var postgres = new PostgreSqlBuilder("postgres:19.0").WithLogger(NullLogger.Instance).WithCommand("-c", "max_connections=1000").Build();
await postgres.StartAsync();
if (args is ["hold"])
{
    await Hold.RunAsync(postgres.GetConnectionString());
    return 0;
}

return await new Measures(postgres.GetConnectionString(), Console.Out).RunAsync(Numbers("only"), Numbers("at-once") is [var atOnce] ? atOnce : 10) ? 0 : 1;
