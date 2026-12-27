using Spike07.Run;

// dotnet run [-- only <measures>] [at-once <how many databases side by side>]
int[] Numbers(string name) => [.. args.SkipWhile(x => x != name).Skip(1).TakeWhile(x => int.TryParse(x, out _)).Select(int.Parse)];

await Child.BuildAsync();
await using var postgres = await Postgres.StartAsync();
return await new Measures(postgres, Console.Out).RunAsync(Numbers("only"), Numbers("at-once") is [var atOnce] ? atOnce : 12) ? 0 : 1;
