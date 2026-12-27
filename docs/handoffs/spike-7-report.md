# Spike 7 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Read what the measures rest on in Wolverine's source at `V7.4.3`: how the shim of a server stream is generated, `StreamAsync`, `Executor` and `TracingExecutor`, how an actor's handler is called, and how the host stops.
3. Build the small Fleet in `spikes/07-a-stream-from-an-actor/`: the cab, the `.proto` contract, the shapes Told, Look and Bell, and the fourth that sends the screen as it stands.
4. Build the measuring program: the terminals, the relay, and the starts, stops and kills of the copies. Get one kill and one clean stop right by hand, and check their lines against the cab's own event stream before trusting any other.
5. Add the measures one by one, each run by itself with `only`. Look closer at whatever is empty, waits or won't stop.
6. Find how many databases this PC carries side by side without making the milliseconds worse.
7. Review the running programs with the JasperFx AI skills whose names or descriptions cover Wolverine's gRPC, its actors or more than one node, and log each run. Commit the programs.
8. Run the whole matrix with the one command, and keep that run's output.
9. Look on Wolverine's `main` and in its issues and pull requests for each find, and draft what is new with a small repro. Open nothing.
10. Write `FINDINGS.md`, bring the two records up to date, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About an hour and a half. Box 1's pass 7, spike 5, is the last like pass: it took about 45 minutes, 9 of them for its measured run. This one has two more measures, a relay and terminals to write, and a whole run of up to 15 minutes.
- **Compute:** Two or three whole runs on Erik's PC, with 32 logical processors, each with one PostgreSQL container and a database with two copies for each run, and some twenty smaller runs while building.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read, one merge verdict, and a verdict on each drafted issue.
- **Context and tokens:** One long session, which may be summarized once on the way.
- **The record:** This report, two programs with their contract, a findings note, one to three repros, two edited records, and one pull request.
- **Scope:** The paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The base is `da5ad28`, the squash merge of the handoff's pull request. The plan and the projected spend were committed first, as `8105599`.
- The programs and the four repros were committed as `209e818`, before the final run. No program was changed after it began.
- Each measure was tried by itself before the final run, most of them once. The trials led to three changes in how something is counted, and none in a shape. An offer recorded in the last second before PostgreSQL stops counts with the stop (measure 6). The terminals of measure 8 open over one second and not all at once. Its reads are counted over 10 seconds, twice Bell's 5, since over 12 the same streams gave 33 reads a second and not 40.
- Measure 2 was tried with 4 and with 12 databases side by side, one repeat each. Bell's median was 4 ms in both, so the final run has 12.
- The skills review came after the trials and before the final run. It changed no file.
- `FINDINGS.md`, `README.md` and `docs/open-items.md` were written from the final run's lines, and committed as `3d01a77`. `f696faf` corrected one sentence in draft 3.
- Five JasperFx issues are drafted in `FINDINGS.md`. None is opened.

## Role

- Nothing is ruled. "For the model" says what the measurements support, and that Erik decides whether Fleet gets a stream.
- Told was left as it is, and how it fails is in the findings.
- What surprised was repeated and followed into Wolverine's source: the stream that ends well and empty, and the copy that takes 30 seconds to stop. The first has a repro with no database.
- Where a measure says less than its line suggests, the findings say so: the relay in measure 4, what Told's "in the cab's order" means when nothing arrived, and one PC with no network.

## Context

**Nothing here contradicts the handoff's trial.** The times differ a little: Bell's latest offer to 200 terminals came after 60 ms and not 10. Two of its points were not repeated, that a handler can still use its `IQuerySession` inside its stream, and the count of connections on PostgreSQL's usual pool (deviation 3).

**Three things in it need a word:**

- **The span's `Error` when a terminal closes its stream is documented** in Wolverine's `docs/guide/grpc/streaming.md`, so only the warning with its stack trace is drafted.
- **Marten's docs do speak of queued selects,** in `docs/configuration/storeoptions.md`: "a guard function queued with `QueueSqlCommand`". So the trap in the bell is wider than a signal. A select that returned a number did no harm in the repro, and one that returned `void` broke the save. The remarks in Weasel's code know of the trap, so draft 3 asks Marten for a refusal and a line in its docs.
- **Fleet's own policy for two copies that clash,** `TryAgainAfterAClash`, is not in the handoff's list of settings, so the spike's Fleet doesn't have it. Nothing was lost in the measures that count offers, so none of them shows a need for it.

**What the review showed about our own code:** Told's local queue is not a sequential one, so nothing promises its order. In one trial a terminal got Told's offers in another order than the cab's, after a kill. It was left so, since the handoff gives the shape.

**The README has two sentences that spike 7 makes out of date,** and they were left, since the handoff names only the row and the sentence. The one above the table calls the sixth spike the one exception that ran after the modelling began. The one on "Where it stands" speaks of "all six spikes".

**Beside the measures,** four things the table doesn't ask for were run, since each answers a question that the table raises:

- Measure 2's clean stop with streams that end by themselves, beside those that take no notice.
- Measure 3 with a limit of 5 seconds on the stop, `HostOptions.ShutdownTimeout`.
- Measure 4 with a connection that is dead while a new one works, as when a phone changes networks.
- Measure 5 with the database there, once, as the control.

## Constraints

- Only the paths of check 1 were touched. No pin was added or moved, and every package the spike references is pinned.
- Nothing of the skills was copied, uploaded or committed, and they changed no file.
- Only processes and containers that the spike's own programs started were stopped. The two older containers of the same image were there before and are as they were.
- Fleet, the relay and PostgreSQL listen on `127.0.0.1` only. Testcontainers by itself opens a container's port on every address, so the programs and the repros set it. The helper container that Testcontainers starts for itself, `testcontainers/ryuk`, listens on every address all the same (deviation 1).
- The handoff was not edited, and nothing was merged. Commit messages and the pull request carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- JasperFx issues are drafted and not opened.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 20:42:58 | `wolverine-integrations-grpc` | `Fleet/*.cs` | Nothing | Kept privately |
| 20:42:59 | `wolverine-handlers-actors` | `Fleet/*.cs` | Nothing | Kept privately |
| 20:42:59 | `wolverine-messaging-endpoint-modes` | `Fleet/*.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. Of the third only the first part was read. These come close and were not used: `marten-advanced-load-distribution`, `marten-advanced-async-daemon-deep-dive`, `wolverine-handlers-sagas`, `wolverine-observability-opentelemetry-setup`, `wolverine-messaging-resiliency-policies`, `wolverine-troubleshooting-transports`, `wolverine-integrations-signalr`, `wolverine-testing-with-testcontainers` and `wolverine-messaging-message-routing`.

## Summary

**Every offer arrives once and in the cab's order, also after a kill, when the stream reads the cab's events from where the terminal left off.** Look and Bell lost none of 24,372 offers and doubled none. With Bell, which PostgreSQL's `NOTIFY` wakes, an offer came 4 ms after the cab had recorded it, as the median, and 0.12 seconds at most when a copy was killed or stopped. With Look, which reads once a second, it was half a second, and 1.1 at most. After a kill the cab itself records nothing for about 5 seconds.

**Told, where the cab passes the offer on, loses every offer that was recorded by the other copy,** and nothing says so.

**What goes wrong says nothing.** A terminal without pings never notices a dead connection. A copy with an open stream takes 30 seconds to stop. And with a retry rule like Fleet's, a handler that loads something before it returns its stream gives an empty one that ends well while the database is away.

**The screen as it stands serves a driver better than each offer.** After an absence, offers that were over still came, and a withdrawn one looked open. The screen was right each time.

Five JasperFx issues are drafted in [`FINDINGS.md`](https://github.com/erikshafer/CritterCabs/blob/spike-7/grpc-stream/spikes/07-a-stream-from-an-actor/FINDINGS.md), and none is opened.

### Verified

`BASE` is `da5ad28e00d70a692a4902af71856640b10906dd`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. For checks 1 to 3, `HEAD` was `f696faf`. The commit after it changes only this report.

1. **The paths.** Only the four files that the handoff names and others in the spike's folder.

```text
$ git diff --name-only BASE...HEAD
README.md
docs/handoffs/spike-7-report.md
docs/open-items.md
spikes/07-a-stream-from-an-actor/Contracts/Contracts.csproj
spikes/07-a-stream-from-an-actor/Contracts/Protos/offers.proto
spikes/07-a-stream-from-an-actor/FINDINGS.md
spikes/07-a-stream-from-an-actor/Fleet/Bell.cs
spikes/07-a-stream-from-an-actor/Fleet/Cab.cs
spikes/07-a-stream-from-an-actor/Fleet/Fleet.csproj
spikes/07-a-stream-from-an-actor/Fleet/Program.cs
spikes/07-a-stream-from-an-actor/Fleet/Settings.cs
spikes/07-a-stream-from-an-actor/Fleet/Streams.cs
spikes/07-a-stream-from-an-actor/Run/Child.cs
spikes/07-a-stream-from-an-actor/Run/Measures.Losses.cs
spikes/07-a-stream-from-an-actor/Run/Measures.Once.cs
spikes/07-a-stream-from-an-actor/Run/Measures.Stops.cs
spikes/07-a-stream-from-an-actor/Run/Measures.cs
spikes/07-a-stream-from-an-actor/Run/Postgres.cs
spikes/07-a-stream-from-an-actor/Run/Program.cs
spikes/07-a-stream-from-an-actor/Run/Received.cs
spikes/07-a-stream-from-an-actor/Run/Relay.cs
spikes/07-a-stream-from-an-actor/Run/Run.csproj
spikes/07-a-stream-from-an-actor/Run/Stage.cs
spikes/07-a-stream-from-an-actor/Run/Terminal.cs
spikes/07-a-stream-from-an-actor/Run/Watcher.cs
spikes/07-a-stream-from-an-actor/repro/empty-stream.cs
spikes/07-a-stream-from-an-actor/repro/open-stream.cs
spikes/07-a-stream-from-an-actor/repro/queued-select.cs
spikes/07-a-stream-from-an-actor/repro/stream-from-an-actor.cs
```

2. **The two records.** As the handoff gives the numbers.

```text
$ git diff --numstat BASE...HEAD -- README.md docs/open-items.md
2	1	README.md
1	1	docs/open-items.md
```

3. **Nothing else moved, and the solution builds.** The first command printed nothing. In the second's output `<repo>` stands for the folder on Erik's PC (deviation 4).

```text
$ git diff BASE...HEAD -- Directory.Packages.props CritterCabs.slnx src tests
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
  Restored <repo>\src\CritterCabs.Contracts\CritterCabs.Contracts.csproj (in 491 ms).
  Restored <repo>\src\CritterCabs.AppHost\CritterCabs.AppHost.csproj (in 1.31 sec).
  Restored <repo>\src\CritterCabs.ServiceDefaults\CritterCabs.ServiceDefaults.csproj (in 1.68 sec).
  Restored <repo>\src\CritterCabs.Fleet\CritterCabs.Fleet.csproj (in 1.68 sec).
  Restored <repo>\src\CritterCabs.Dispatch\CritterCabs.Dispatch.csproj (in 1.68 sec).
  Restored <repo>\tests\CritterCabs.Dispatch.Specs\CritterCabs.Dispatch.Specs.csproj (in 1.69 sec).
  Restored <repo>\tests\CritterCabs.Fleet.Specs\CritterCabs.Fleet.Specs.csproj (in 1.69 sec).
  Restored <repo>\tests\CritterCabs.EndToEnd.Specs\CritterCabs.EndToEnd.Specs.csproj (in 1.69 sec).
  Restored <repo>\src\CritterCabs.Console\CritterCabs.Console.csproj (in 3.91 sec).
  CritterCabs.Contracts -> <repo>\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.ServiceDefaults -> <repo>\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.AppHost -> <repo>\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Console -> <repo>\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.Dispatch -> <repo>\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> <repo>\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> <repo>\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> <repo>\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> <repo>\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.50
$ echo $?
0
```

4. **The whole run,** at `209e818`, from 20:52:51 to 21:01:27 UTC. 570 lines, none of them a failure. The lines that say how far the run is are cut.

```text
$ dotnet run --project spikes/07-a-stream-from-an-actor/Run
1 | the cab asked | a retry rule that matches | the cab in the other copy, busy for 3 s more | 1 | the terminal saw: ended well with 0 offers, after 0.00 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the other copy, idle | 1 | the terminal saw: ended well with 0 offers, after 0.00 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the same copy, busy for 3 s more | 1 | the terminal saw: ended well with 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the same copy, idle | 1 | the terminal saw: ended well with 0 offers, after 0.25 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the other copy, busy for 3 s more | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the other copy, idle | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the same copy, busy for 3 s more | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the same copy, idle | 1 | the terminal saw: Unimplemented after 0 offers, after 0.25 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 1.1 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.7 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 26 ms, silent for 0.9 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 1.0 s from +30.1 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.6 s from +30.1 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 15 ms, silent for 0.9 s from +30.0 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 231, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.3 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +40.2 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +28.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 26 ms, silent for 0.2 s from +27.8 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 231, 0 after a later one, silent for 0.2 s from +28.0 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +17.0 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.2 s from +36.8 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -3.8 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 1.1 s from +0.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 0.7 s from +0.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 105 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 1.0 s from +0.1 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.6 s from +0.1 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from -3.8 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 81, 0 after a later one, silent for 1.1 s from +0.0 s, went on in the other copy at +1.1 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 79, 0 after a later one, silent for 0.7 s from +0.0 s, went on in the other copy at +0.7 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 105 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from -3.8 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -4.4 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +7.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from -3.8 s
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 81, 0 after a later one, silent for 0.2 s from -4.4 s
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 79, 0 after a later one, silent for 0.2 s from +7.0 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.7 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.9 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 29 ms, silent for 0.5 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.6 s from +30.1 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.9 s from +30.0 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.5 s from +30.0 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.5 s from +30.0 s, went on in the other copy at +30.5 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.2 s from +29.2 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +22.8 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +28.4 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.2 s from +29.2 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 30 ms, silent for 0.2 s from +28.4 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.2 s from +28.4 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.2 s from +29.2 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.2 s from +22.8 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.3 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.4 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.5 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from +0.1 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.4 s from +0.1 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.3 s from +0.0 s, went on in the other copy at +0.3 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.4 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.5 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -3.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +2.8 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +0.8 s
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 78, 0 after a later one, silent for 0.2 s from +8.2 s
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from -1.4 s
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 5.5 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.4 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.0 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 5.5 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.4 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.0 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 100, 0 after a later one, silent for 5.0 s from -0.2 s, went on in the other copy at +4.8 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 118 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 123 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from -3.4 s. streams: A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +14.8 s. streams: A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +8.6 s. streams: A open
2 | bell | kill, not the leader | cab in the other, the cab itself | 1 | recorded 102, 0 after a later one, silent for 0.2 s from -3.4 s
2 | bell | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from -1.0 s
2 | bell | kill, not the leader | cab in the other, the cab itself | 3 | recorded 100, 0 after a later one, silent for 0.2 s from +8.6 s
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.8 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 5.2 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.5 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.8 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 5.2 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.5 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 104, 0 after a later one, silent for 5.8 s from -0.2 s, went on in the other copy at +5.6 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 101, 0 after a later one, silent for 5.2 s from -0.2 s, went on in the other copy at +5.0 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 120 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.2 s from +14.2 s. streams: B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +5.0 s. streams: B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +13.6 s. streams: B open
2 | bell | kill, the leader | cab in the other, the cab itself | 1 | recorded 104, 0 after a later one, silent for 0.2 s from +14.2 s
2 | bell | kill, the leader | cab in the other, the cab itself | 2 | recorded 101, 0 after a later one, silent for 0.2 s from +5.0 s
2 | bell | kill, the leader | cab in the other, the cab itself | 3 | recorded 102, 0 after a later one, silent for 0.2 s from +13.6 s
2 | bell | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.2 s from -4.6 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -1.2 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +6.8 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.2 s from -4.6 s. streams: A open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +6.8 s. streams: A open
2 | bell | nothing stopped | cab in one copy, the cab itself | 1 | recorded 75, 0 after a later one, silent for 0.2 s from -4.6 s
2 | bell | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -1.2 s
2 | bell | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from +6.8 s
2 | bell | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from +6.8 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at the same | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | bell | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.2 s from -1.2 s. streams: B open
2 | bell | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from +6.8 s. streams: B open
2 | bell | nothing stopped | cab in the other, the cab itself | 1 | recorded 75, 0 after a later one, silent for 0.2 s from -4.6 s
2 | bell | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -1.2 s
2 | bell | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from +6.8 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from -4.1 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 510 ms, at most 1.0 s, silent for 1.0 s from +34.3 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 501 ms, at most 1.0 s, silent for 1.0 s from +4.0 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 532 ms, at most 1.0 s, silent for 1.0 s from +21.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 500 ms, at most 1.0 s, silent for 1.0 s from +34.2 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 485 ms, at most 1.0 s, silent for 1.0 s from +4.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 231, 0 after a later one, silent for 1.0 s from +30.0 s, went on in the other copy at +31.0 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 231, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 534 ms, at most 1.0 s, silent for 1.0 s from +21.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +34.2 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 503 ms, at most 1.0 s, silent for 1.0 s from +4.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 514 ms, at most 1.0 s, silent for 1.0 s from -4.1 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +34.3 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +4.0 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 231, 0 after a later one, silent for 0.2 s from +14.4 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.2 s from +31.0 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.2 s from +7.8 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 502 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 467 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 549 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 552 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 528 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 80, 0 after a later one, silent for 1.0 s from -0.2 s, went on in the other copy at +0.8 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.3 s from +0.0 s, went on in the other copy at +0.3 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 80, 0 after a later one, silent for 0.8 s from +0.0 s, went on in the other copy at +0.8 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 573 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 551 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 559 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 511 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 501 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 496 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 80, 0 after a later one, silent for 0.2 s from +1.2 s
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +8.4 s
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 80, 0 after a later one, silent for 0.2 s from +2.2 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 530 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 515 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 518 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 525 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 228, 0 after a later one, silent for 0.5 s from +30.0 s, went on in the other copy at +30.5 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.6 s from +30.0 s, went on in the other copy at +30.6 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.4 s from +30.0 s, went on in the other copy at +30.4 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 525 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 518 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 528 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 228, 0 after a later one, silent for 0.2 s from +31.6 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +31.6 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.2 s from +30.4 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 490 ms, at most 1.0 s, silent for 1.0 s from +3.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 505 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 489 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 569 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 551 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 567 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 79, 0 after a later one, silent for 0.6 s from +0.0 s, went on in the other copy at +0.6 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +4.8 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 77, 0 after a later one, silent for 0.2 s from +1.0 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 581 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 549 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 566 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 520 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 488 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 79, 0 after a later one, silent for 0.2 s from +8.0 s
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 77, 0 after a later one, silent for 0.2 s from +1.0 s
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 386 ms, at most 1.0 s, silent for 5.0 s from +0.0 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 579 ms, at most 1.0 s, silent for 6.1 s from -0.1 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 689 ms, at most 1.0 s, silent for 6.0 s from +0.0 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 470 ms, at most 1.1 s, silent for 5.0 s from +0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 677 ms, at most 1.0 s, silent for 6.2 s from -0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 391 ms, at most 1.1 s, silent for 5.0 s from +0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 99, 0 after a later one, silent for 4.9 s from -0.2 s, went on in the other copy at +4.7 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 101, 0 after a later one, silent for 5.2 s from -0.2 s, went on in the other copy at +5.0 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 571 ms, at most 1.1 s, silent for 1.1 s from -1.0 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 509 ms, at most 1.0 s, silent for 1.0 s from +7.2 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 558 ms, at most 1.1 s, silent for 1.1 s from -1.0 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 537 ms, at most 1.0 s, silent for 1.0 s from +11.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 523 ms, at most 1.0 s, silent for 1.0 s from -0.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 498 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, the cab itself | 1 | recorded 99, 0 after a later one, silent for 0.2 s from +2.6 s
2 | look | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from +12.4 s
2 | look | kill, not the leader | cab in the other, the cab itself | 3 | recorded 101, 0 after a later one, silent for 0.2 s from +0.6 s
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 387 ms, at most 1.0 s, silent for 5.1 s from -0.1 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 652 ms, at most 1.0 s, silent for 6.1 s from +0.0 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 633 ms, at most 1.0 s, silent for 6.1 s from +0.0 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 350 ms, at most 1.0 s, silent for 5.3 s from -0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 690 ms, at most 1.0 s, silent for 6.1 s from +0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 672 ms, at most 1.0 s, silent for 6.1 s from +0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 100, 0 after a later one, silent for 5.1 s from -0.2 s, went on in the other copy at +4.9 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 103, 0 after a later one, silent for 5.6 s from -0.2 s, went on in the other copy at +5.4 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 102, 0 after a later one, silent for 5.6 s from -0.2 s, went on in the other copy at +5.4 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 524 ms, at most 1.0 s, silent for 1.0 s from -1.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 534 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 539 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 524 ms, at most 1.0 s, silent for 1.0 s from -1.1 s. streams: B open
2 | look | kill, the leader | cab in the other, terminal at the same | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 535 ms, at most 1.0 s, silent for 1.0 s from +10.1 s. streams: B open
2 | look | kill, the leader | cab in the other, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 511 ms, at most 1.0 s, silent for 1.0 s from +8.1 s. streams: B open
2 | look | kill, the leader | cab in the other, the cab itself | 1 | recorded 100, 0 after a later one, silent for 0.2 s from -2.6 s
2 | look | kill, the leader | cab in the other, the cab itself | 2 | recorded 103, 0 after a later one, silent for 0.2 s from +8.6 s
2 | look | kill, the leader | cab in the other, the cab itself | 3 | recorded 102, 0 after a later one, silent for 0.2 s from +13.0 s
2 | look | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 486 ms, at most 1.0 s, silent for 1.0 s from +0.0 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: A open
2 | look | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: A open
2 | look | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | nothing stopped | cab in one copy, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.6 s
2 | look | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -1.8 s
2 | look | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 476 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: B open
2 | look | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 487 ms, at most 1.0 s, silent for 1.0 s from +0.0 s. streams: B open
2 | look | nothing stopped | cab in the other, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.6 s
2 | look | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -1.8 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +39.2 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.2 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.6 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 229, got 228, lost 1, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.8 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 0.7 s from +30.0 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 227, got 226, lost 1, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.5 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 227, 0 after a later one, silent for 0.2 s from +30.0 s, went on in the other copy at +30.3 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +39.2 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +36.6 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.6 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.2 s from +28.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +13.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 227, got 227, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 0.2 s from +28.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.2 s from +39.2 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +13.4 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 227, 0 after a later one, silent for 0.2 s from +21.8 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +0.8 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 10 ms, silent for 0.2 s from +6.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +2.0 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 74 ms, silent for 0.6 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 76, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.4 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.7 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +6.4 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.5 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +7.4 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 9 ms, silent for 0.2 s from +6.4 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +2.0 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from +7.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from +6.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from +2.0 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 78, 0 after a later one, silent for 0.2 s from +7.4 s
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +6.4 s
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from +2.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +32.4 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +36.8 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +32.0 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 227, got 226, lost 1, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.4 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 232, got 231, lost 1, twice 0, in the cab's order, late 3 ms, at most 67 ms, silent for 1.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 232, got 231, lost 1, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 1.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 227, 0 after a later one, silent for 0.3 s from +30.0 s, went on in the other copy at +30.3 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 232, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 232, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.2 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 2 ms, at most 4 ms, silent for 0.2 s from +32.4 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +31.2 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +38.0 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 227, got 227, lost 0, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.2 s from +29.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 232, got 232, lost 0, twice 0, in the cab's order, late 3 ms, at most 67 ms, silent for 0.2 s from +28.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 232, got 232, lost 0, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.2 s from +20.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 227, 0 after a later one, silent for 0.2 s from +9.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 232, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 232, 0 after a later one, silent for 0.2 s from +20.6 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 82, got 56, lost 26, twice 0, in the cab's order, late 3 ms, at most 7 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +8.2 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 76, lost 1, twice 0, in the cab's order, late 3 ms, at most 73 ms, silent for 0.4 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 82, got 81, lost 1, twice 0, in the cab's order, late 3 ms, at most 73 ms, silent for 1.4 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.6 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +1.2 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 82, 0 after a later one, silent for 1.2 s from +0.0 s, went on in the other copy at +1.2 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.4 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 82, got 56, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 6 ms, silent for 0.2 s from +8.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 82, got 82, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 76 ms, silent for 0.2 s from -1.4 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +1.2 s
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 82, 0 after a later one, silent for 0.2 s from +4.6 s
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from -1.4 s
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 100, got 75, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.8 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.4 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 103, got 78, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.6 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 5.0 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 5.4 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 5.5 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 100, 0 after a later one, silent for 5.0 s from -0.2 s, went on in the other copy at +4.8 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 103, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 100, got 74, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.8 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +5.4 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 103, got 77, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +7.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.2 s from +5.8 s. streams: A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from -0.2 s. streams: A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +7.2 s. streams: A open
2 | told | kill, not the leader | cab in the other, the cab itself | 1 | recorded 100, 0 after a later one, silent for 0.2 s from +2.2 s
2 | told | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from -0.2 s
2 | told | kill, not the leader | cab in the other, the cab itself | 3 | recorded 103, 0 after a later one, silent for 0.2 s from +10.0 s
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +10.2 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 12 ms, silent for 0.2 s from +13.6 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 101, got 76, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.8 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 78 ms, silent for 5.4 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 63 ms, silent for 5.4 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 5.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 101, 0 after a later one, silent for 5.3 s from -0.2 s, went on in the other copy at +5.1 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +3.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.0 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 101, got 75, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.8 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 80 ms, silent for 0.2 s from +3.2 s. streams: B open
2 | told | kill, the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 63 ms, silent for 0.2 s from +9.0 s. streams: B open
2 | told | kill, the leader | cab in the other, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.2 s from +9.8 s. streams: B open
2 | told | kill, the leader | cab in the other, the cab itself | 1 | recorded 102, 0 after a later one, silent for 0.2 s from +3.2 s
2 | told | kill, the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from +13.6 s
2 | told | kill, the leader | cab in the other, the cab itself | 3 | recorded 101, 0 after a later one, silent for 0.2 s from +9.8 s
2 | told | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -1.0 s. streams: A open
2 | told | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +3.8 s. streams: A open
2 | told | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from -2.4 s. streams: A open
2 | told | nothing stopped | cab in one copy, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.8 s
2 | told | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -2.4 s
2 | told | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -1.0 s. streams: B open
2 | told | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | told | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -2.4 s. streams: B open
2 | told | nothing stopped | cab in the other, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.8 s
2 | told | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -2.4 s
3 | bell | 1 stream, ending on the stop | a clean stop | 1 | gone at +0.1 s, handled its cab until -0.2 s, its slots were the other's at +0.8 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, ending on the stop | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.6 s, which handled the cab from +0.6 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, ending on the stop | a clean stop | 3 | gone at +0.1 s, handled its cab until -0.2 s, its slots were the other's at +0.2 s, which handled the cab from +0.2 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 1 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.6 s, which handled the cab from +30.6 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 2 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +31.1 s, which handled the cab from +31.2 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 3 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.8 s, which handled the cab from +30.8 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 1 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.7 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.7 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 3 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.9 s, which handled the cab from +0.9 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 1 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +31.1 s, which handled the cab from +31.1 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 2 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.6 s, which handled the cab from +30.6 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 3 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.3 s, which handled the cab from +30.3 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 1 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +6.0 s, which handled the cab from +6.1 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 2 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +5.3 s, which handled the cab from +5.3 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 3 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +5.9 s, which handled the cab from +5.9 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | no stream | a clean stop | 1 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.6 s, which handled the cab from +0.7 s
3 | bell | no stream | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +1.0 s, which handled the cab from +1.1 s
3 | bell | no stream | a clean stop | 3 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.5 s, which handled the cab from +0.6 s
4 | bell | silent for 10 s | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 3 | the terminal noticed at +9.9 s (Internal), opened 1 more, had caught up at +10.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +10.0 s
4 | bell | silent for 10 s | neither pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | neither pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | neither pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | Fleet pings | 1 | the terminal noticed at +40.0 s (Unavailable), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for 40 s | Fleet pings | 2 | the terminal noticed at +40.0 s (Unavailable), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | Fleet pings | 3 | the terminal noticed at +40.0 s (Internal), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for 40 s | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | both ping | 3 | the terminal noticed at +9.9 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | neither pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | neither pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | neither pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | the terminal pings | 1 | the terminal noticed at +12.2 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 400, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for 40 s | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for 40 s | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for good | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for good | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for good | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | both ping | 3 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | neither pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | neither pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | neither pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 1 | the terminal noticed at +11.0 s (Internal), opened 7 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | the connection dead, a new one works | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | the connection dead, a new one works | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | both ping | 3 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.2 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | neither pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | neither pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | neither pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 1 | the terminal noticed at +12.2 s (Internal), opened 1 more, had caught up at +12.5 s at B; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 1 more, had caught up at +12.5 s at B; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 1 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 2 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 3 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 1 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 2 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 3 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.2 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.1 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.4 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 7 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.0 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.0 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 14 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | every connection cut | cab in one copy, terminal at the other | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 197 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 5 ms, at most 204 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 123 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 205 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 5 ms, at most 184 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 116 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 13 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 550 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 2 | recorded 58, got 58, lost 0, twice 0, in the cab's order, late 597 ms, at most 11.9 s, silent for 1.0 s from +11.1 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 459 ms, at most 1.0 s, silent for 11.8 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 550 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 2 | recorded 58, got 58, lost 0, twice 0, in the cab's order, late 600 ms, at most 11.9 s, silent for 1.0 s from +12.1 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 565 ms, at most 1.0 s, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 545 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 2 | recorded 59, got 59, lost 0, twice 0, in the cab's order, late 590 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 530 ms, at most 990 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 545 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 2 | recorded 59, got 59, lost 0, twice 0, in the cab's order, late 595 ms, at most 11.8 s, silent for 11.9 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 454 ms, at most 1.0 s, silent for 11.8 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | every connection cut | cab in one copy, terminal at the other | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 451 ms, at most 1.0 s, silent for 1.0 s from -1.0 s; the cab itself was silent for 0.2 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from -3.0 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 550 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 466 ms, at most 1.0 s, silent for 1.0 s from -4.0 s; the cab itself was silent for 0.2 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from -2.0 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 550 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 443 ms, at most 1.0 s, silent for 1.0 s from -4.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 2 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 461 ms, at most 1.0 s, silent for 1.0 s from -2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 437 ms, at most 1.0 s, silent for 1.0 s from -1.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 2 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 449 ms, at most 1.0 s, silent for 1.0 s from -3.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
7 | bell | 1: offer 1 came, and was withdrawn after 2 s | - | 1 | the terminal got 1 offer (1), and shows offer 1. True is: nothing
7 | bell | 2: away for 34 s. Offer 2 came and ran out | - | 1 | the terminal got 1 offer (2, already over), and shows offer 2, unless it looks at the offer's time itself. True is: nothing
7 | bell | 3: away for 40 s. Offer 2 ran out, offer 3 is open | - | 1 | the terminal got 2 offers (2, already over, 3), and shows offer 3. True is: offer 3
7 | bell | 4: a new terminal, which has no cursor | - | 1 | it got 3 offers (1, already over, 2, already over, 3), and shows offer 3. True is: offer 3
7 | bell | 5: offer 3 ran out while it was open | - | 1 | the terminal got 2 offers (2, already over, 3), and shows offer 3, unless it looks at the offer's time itself. True is: nothing
7 | screen | 1: offer 1 came, and was withdrawn after 2 s | - | 1 | the terminal got 3 screens (nothing, offer 1, nothing), and shows nothing. True is: nothing
7 | screen | 2: away for 34 s. Offer 2 came and ran out | - | 1 | the terminal got 1 screen (nothing), and shows nothing. True is: nothing
7 | screen | 3: away for 40 s. Offer 2 ran out, offer 3 is open | - | 1 | the terminal got 1 screen (offer 3), and shows offer 3. True is: offer 3
7 | screen | 4: a new terminal, which has no cursor | - | 1 | it got 1 screen (offer 3), and shows offer 3. True is: offer 3
7 | screen | 5: offer 3 ran out while it was open | - | 1 | the terminal got 2 screens (offer 3, nothing), and shows nothing. True is: nothing. It heard 4 ms after the time was over
8 | bell | 200 terminals | 1: nothing new to send | 1 | 40 reads a second; connections to PostgreSQL 5 and 4, and 3 and 37 without a stream; 37 KB of heap for each open stream with its connection
8 | bell | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 11 ms and the last 60 ms after they were sent; the last was recorded 54 ms after; late 6 ms to 45 ms, median 19 ms
8 | bell | 200 terminals | 3: every cab sends its position each second | 1 | 200 reads a second, for 202 positions a second; connections to PostgreSQL 13 and 11
8 | bell | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 34 ms and the last 145 ms after they were sent; the last was recorded 140 ms after; late 4 ms to 106 ms, median 44 ms
8 | bell | 24 terminals | 1: nothing new to send | 1 | 5 reads a second; connections to PostgreSQL 5 and 4, and 3 and 2 without a stream; 40 KB of heap for each open stream with its connection
8 | bell | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 9 ms and the last 22 ms after they were sent; the last was recorded 18 ms after; late 3 ms to 16 ms, median 6 ms
8 | bell | 24 terminals | 3: every cab sends its position each second | 1 | 24 reads a second, for 24 positions a second; connections to PostgreSQL 5 and 3
8 | bell | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 8 ms and the last 29 ms after they were sent; the last was recorded 24 ms after; late 4 ms to 16 ms, median 8 ms
8 | bell, Marten's signal | 200 terminals | 1: nothing new to send | 1 | 40 reads a second; connections to PostgreSQL 5 and 5, and 3 and 37 without a stream; 37 KB of heap for each open stream with its connection
8 | bell, Marten's signal | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 120 ms and the last 189 ms after they were sent; the last was recorded 169 ms after; late 14 ms to 142 ms, median 56 ms
8 | bell, Marten's signal | 200 terminals | 3: every cab sends its position each second | 1 | 27050 reads a second, for 202 positions a second; connections to PostgreSQL 99 and 99
8 | bell, Marten's signal | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 31 ms and the last 97 ms after they were sent; the last was recorded 71 ms after; late 10 ms to 53 ms, median 31 ms
8 | bell, Marten's signal | 24 terminals | 1: nothing new to send | 1 | 5 reads a second; connections to PostgreSQL 4 and 3, and 3 and 2 without a stream; 39 KB of heap for each open stream with its connection
8 | bell, Marten's signal | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 11 ms and the last 38 ms after they were sent; the last was recorded 28 ms after; late 5 ms to 11 ms, median 7 ms
8 | bell, Marten's signal | 24 terminals | 3: every cab sends its position each second | 1 | 575 reads a second, for 24 positions a second; connections to PostgreSQL 13 and 1
8 | bell, Marten's signal | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 30 ms and the last 55 ms after they were sent; the last was recorded 39 ms after; late 3 ms to 38 ms, median 8 ms
8 | look | 200 terminals | 1: nothing new to send | 1 | 198 reads a second; connections to PostgreSQL 5 and 6, and 2 and 36 without a stream; 38 KB of heap for each open stream with its connection
8 | look | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 50 ms and the last 1.1 s after they were sent; the last was recorded 138 ms after; late 30 ms to 1.1 s, median 486 ms
8 | look | 200 terminals | 3: every cab sends its position each second | 1 | 197 reads a second, for 203 positions a second; connections to PostgreSQL 13 and 21
8 | look | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 60 ms and the last 1.1 s after they were sent; the last was recorded 93 ms after; late 34 ms to 1.0 s, median 449 ms
8 | look | 24 terminals | 1: nothing new to send | 1 | 24 reads a second; connections to PostgreSQL 3 and 2, and 2 without a stream; 36 KB of heap for each open stream with its connection
8 | look | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 46 ms and the last 1.0 s after they were sent; the last was recorded 18 ms after; late 43 ms to 1.0 s, median 514 ms
8 | look | 24 terminals | 3: every cab sends its position each second | 1 | 24 reads a second, for 24 positions a second; connections to PostgreSQL 3 and 2
8 | look | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 19 ms and the last 1.0 s after they were sent; the last was recorded 35 ms after; late 14 ms to 999 ms, median 497 ms
9 | bell | the terminal closes its stream | logs | 1 | 4 lines: warn: Wolverine.Grpc.WolverineGrpcExceptionInterceptor[0] Mapped System.OperationCanceledException thrown by /spike07.DriverTerminal/Bell to gRPC status Cancelled System.OperationCanceledException: The operation was canceled. [and a stack trace of 17 calls] // info: Grpc.AspNetCore.Server.ServerCallHandler[7] Error status code 'Cancelled' with detail 'The operation was canceled.' raised. // info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1] Executed endpoint 'gRPC - /spike07.DriverTerminal/Bell' // info: Microsoft.AspNetCore.Hosting.Diagnostics[2] Request finished HTTP/2 POST http://127.0.0.1:52034/spike07.DriverTerminal/Bell - 200 - application/grpc 6212.2345ms
9 | bell | the terminal closes its stream | traces | 1 | 0 spans of the stream came out in the 6 s it was open, and then: wolverine.streaming at +0.0 s, 6.10 s long, status Error, Microsoft.AspNetCore.Hosting.HttpRequestIn at +0.0 s, 6.21 s long, status Unset. The stream was closed in Fleet at +0.0 s
9 | bell | the terminal's connection breaks | logs | 1 | 4 lines: warn: Wolverine.Grpc.WolverineGrpcExceptionInterceptor[0] Mapped System.OperationCanceledException thrown by /spike07.DriverTerminal/Bell to gRPC status Cancelled System.OperationCanceledException: The operation was canceled. [and a stack trace of 17 calls] // info: Grpc.AspNetCore.Server.ServerCallHandler[7] Error status code 'Cancelled' with detail 'The operation was canceled.' raised. // info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1] Executed endpoint 'gRPC - /spike07.DriverTerminal/Bell' // info: Microsoft.AspNetCore.Hosting.Diagnostics[2] Request finished HTTP/2 POST http://127.0.0.1:55885/spike07.DriverTerminal/Bell - 200 - application/grpc 6116.7602ms
9 | bell | the terminal's connection breaks | traces | 1 | 0 spans of the stream came out in the 6 s it was open, and then: wolverine.streaming at +0.0 s, 6.11 s long, status Error, Microsoft.AspNetCore.Hosting.HttpRequestIn at +0.0 s, 6.12 s long, status Unset. The stream was closed in Fleet at +0.0 s
done in 509 s, 12 at once, without the container's start
$ echo $?
0
```

5. **Nothing left running.** 15 seconds after the run ended, and again after the last command of the pass. The two containers were there before the pass. The second command ran in PowerShell and printed nothing.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   12 days ago   Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   2 weeks ago   Exited (0) 2 weeks ago             marten-snapshot-repro-pg
PS> Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -match '07-a-stream-from-an-actor' -and $_.ProcessId -ne $PID } | Select-Object ProcessId, Name
```

6. **The findings.** All seven headings, in the form's order.

```text
$ grep '^## ' spikes/07-a-stream-from-an-actor/FINDINGS.md
## Question
## Built
## Measured
## Finding
## For the model
## For JasperFx
## Posts
```

7. **CI.** Passed: [run 52171291433](https://github.com/erikshafer/CritterCabs/actions/runs/52171291433) at `f696faf`, the last commit pushed before this Summary was written. It does not run the spikes.

### Deviations

1. **One helper listens on every address.** Testcontainers starts `testcontainers/ryuk` for itself, which removes the containers when a program dies, and Docker opens its port on all addresses. It was so in the earlier spikes too. Everything the spike itself starts listens on `127.0.0.1` only.
2. **More was run than the table asks for,** and no less: measure 2's clean stop also with streams that end by themselves, measure 3 also with a limit of 5 seconds, measure 4 also with a dead connection beside a new one that works, and measure 5's control with the database there.
3. **Measure 8 runs apart,** after the other measures and three databases at a time, and its connection pools let go of an unused connection after 5 seconds and not 5 minutes. Otherwise the count would have been that of the start.
4. **The build's output has `<repo>` for the folder on Erik's PC,** since no committed log may hold such a path.
5. **Of the third skill in the log only the first part was read,** since the command's output was cut.

### Spent against projected

- **Wall-clock:** About 50 minutes from the start to the finished report, against an hour and a half.
- **Compute:** One whole run of 8.6 minutes, against two or three, and some fifteen smaller ones.
- **Erik's attention:** One question in the thread, about a draft from the cloud trial and not about this run. What is left is as projected: one read, one merge verdict, and a verdict on each drafted issue.
- **Context and tokens:** One long session, summarized once on the way, as projected.
- **The record:** This report, two programs with their contract, the findings, four repros against one to three, two edited records and one pull request. Five drafted issues.
- **Scope:** The paths of check 1, as projected.
- **Account usage:** One session and no subagents, as projected.
