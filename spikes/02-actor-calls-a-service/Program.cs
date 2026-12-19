using Spike02;
using Testcontainers.PostgreSql;
using Wolverine;

// A host in a process of its own, for a measurement to kill:
// serve <caller or other> <connection> <schema> <where to wait to be killed, or -> <three ports> <shape and cab, for each cab to ask>
if (args is ["serve", var role, var connection, var schema, var hold, var calls, var orders, var inline, .. var asks])
{
    var output = Console.Out;
    Console.SetOut(TextWriter.Null);
    Trace.HoldAt = hold == "-" ? null : hold;
    await Trace.UseAsync(connection, create: false);
    var ports = new Ports(int.Parse(calls), int.Parse(orders), int.Parse(inline));
    using var child = role == "caller" ? Caller.Build(connection, schema, ports) : Other.Build(connection, schema, ports);
    await child.StartAsync();
    foreach (var ask in asks) await Measures.AskAsync(child, Guid.Parse(ask[2..]), 1, Measures.All[int.Parse(ask[..1])], new DoWork());
    output.WriteLine("READY");
    await child.WaitForShutdownAsync();
    return 0;
}

await using var postgres = new PostgreSqlBuilder("postgres:19.0").WithCommand("-c", "max_connections=500").Build();
await postgres.StartAsync();
await new Measures(postgres.GetConnectionString(), Console.Out).RunAsync(args.Skip(1).Select(int.Parse).ToArray());
return 0;
