using JasperFx;
using Spike01;
using Testcontainers.PostgreSql;
using Wolverine;

// A host in a process of its own, for measure 8 to kill: serve <connection> <schema> <port> <cab to start, or ->
if (args is ["serve", var connection, var schema, var port, var cab])
{
    Trace.Announce = true;
    var child = CabHost.Build(connection, schema, int.Parse(port));
    await child.StartQuietlyAsync();
    if (cab != "-")
    {
        await using var scope = child.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(new StartShift(Guid.Parse(cab)));
    }

    Console.WriteLine("READY");
    await child.WaitForShutdownAsync();
    return 0;
}

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

// Any other arguments go to JasperFx's command line, for the generated shim
if (args.Length > 0 && args[0] != "only")
    return await CabHost.Build(postgres.GetConnectionString(), "spike", Measures.FreePort()).RunJasperFxCommands(args);

await new Measures(postgres.GetConnectionString()).RunAsync(args.Skip(1).Select(int.Parse).ToArray());
return 0;
