# Report: box 1 · pass 7

## Plan

1. Move the pins by placing Appendix A, and check each pin on NuGet.
2. Build three programs in `spikes/05-a-node-stops/`: `Cab`, the cab service that runs as a node; `Console`, the CritterWatch console; and `Run`, which starts the others as processes, stops or kills them, and prints the measures' lines.
3. Get one clean stop and one kill right by hand, and check each measure's line against the rows in the database before trusting it.
4. Measure how many databases the PC carries side by side: compare the control's silence with one database and with many, and take a number at which it does not change.
5. Review the programs with the JasperFx AI skills that cover actors, more than one node, PostgreSQL queues or CritterWatch, and log each run.
6. Run all seven measures from start to finish with the one command, and keep that run's output.
7. Open CritterWatch's pages in a browser in one clean stop and one kill, before the stop, while the cab is silent and after it has moved, and keep up to eight pictures.
8. Look closer at whatever is late, run twice or shown wrong, and read Wolverine's source at `V7.4.1` for why. Search both trackers before drafting anything for JasperFx.
9. Write `FINDINGS.md`, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About five hours. One whole run is to take under 30 minutes, and I expect to need three or four, with the smaller ones that find the programs' mistakes.
- **Compute:** Some 100 stops of a node, each with two or three processes, on one PostgreSQL container with a database for each run. Erik's PC has 32 logical processors.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One long session. The most of it goes to the programs and to reading what late messages did.
- **The record:** This report, three small programs, a findings note, up to eight pictures, and drafts for JasperFx if there is something to draft.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and projected spend were committed first, as `2e85677`.
- The pins were added in `4130ecd`, by placing Appendix A.
- The spike is in `spikes/05-a-node-stops/`: the cab service, the console, and the program that starts, stops and measures them. They were committed as `3a0e504` before the measured run, and have not changed since.
- The measured run has all seven measures, three repeats each, and every repeat is in the lines. It had ten databases side by side and took 525 seconds. A trial with 24 side by side gave the same silences for the control, 4.9 and 1.0 seconds, so ten do not strain the PC.
- CritterWatch's pages were looked at in two clean stops and two kills, with a script outside the repo that drove Chrome. It pressed only Refresh and the Timeline's checkbox. Eight pictures are kept.
- `FINDINGS.md` answers both halves of the question and drafts seven issues. Nothing was opened.

## Role

The easy answer held: the cab moves and nothing is lost. The work went into what else happens. Messages were followed from the sender through the queue to the handler, each start of a long handler was recorded and not only its event, and the pages were read beside the database. No wait, retry or guard was added to the cab.

## Context

- **Where this pass differs from the handoff's trial.** There, the order broke in all three kills and in three of five clean stops, and the dead node's own messages came last. Here it broke in all nine kills on Wolverine's own timings, in two of nine clean stops on them, and in none of measure 1's runs on the short ones. The late messages were nearly all sent after the stop. The cause is the same in each run looked at: new messages skip the slot's queue once their sender owns the slot.
- **Not in the handoff's trial:** a handler that a clean stop gave time to finish started three times on the short timings, one handler cannot set two reminders, a killed node reads as healthy on the Cluster tab, and an actor's history can be short and call itself complete.
- **As in the trial:** the console that isn't told to listen stays empty and logs nothing about it, and "At a glance" says that the service cannot count its actors. Both are drafted, the second with what cures it.
- **Repeats that disagree:** the order, in clean stops. `FINDINGS.md` says so in its Finding.
- **What the skills found**, as claims about the spike or about Wolverine:
  - `wolverine-messaging-endpoint-modes` says that `GlobalPartitioned` has no local shortcut. That is true of the topologies with native acknowledgement only. On a durable one there is a shortcut, and it is what breaks the order.
  - The same skill names `EnableQueueNotifications()`, which may take away most of the wait for a poll. It was not measured, and `FINDINGS.md` says so.
  - `wolverine-integrations-critterwatch-setup` ends the console's listener with `.Sequential()`, which the spike's console does not have. Its table for database queues gives the service's side and not the line that the console needs, like CritterWatch's own docs.
  - `wolverine-integrations-critterwatch-alerts` has no alert for a node that is gone, and says that having no alert is not the same as being healthy. Measure 7 agrees.
- NuGet had no version that the handoff does not name.

## Constraints

- Only the named paths changed. No pin but Appendix A's was added, nothing was merged, and no issue was opened.
- The spike's containers and processes are gone. The two older containers of the same image were left alone.
- The console listened on `127.0.0.1` only. The pictures and lines were checked for connection strings, machine names and paths.
- No package was added for the pictures.

| Time (UTC, 2026-12-23) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:32 | `wolverine-messaging-endpoint-modes` | `Cab`, `Console` and `Run` | Nothing | One claim that does not hold for a durable topology, and one option worth measuring, above |
| 04:32 | `wolverine-integrations-critterwatch-setup` | `Cab`, `Console` and `Run` | Nothing | The console's listener lacks `.Sequential()`, and the skill lacks the console's side of a database queue |
| 04:32 | `wolverine-integrations-critterwatch-lifecycle-diagnostics` | `Cab`, `Console` and `Run` | Nothing | Nothing. It is about where a message goes, and not about nodes |
| 04:32 | `wolverine-integrations-critterwatch-alerts` | `Cab`, `Console` and `Run` | Nothing | No alert exists for a node that is gone |

Close, and not used: `critterwatch-install`, which is for 0.9; `wolverine-messaging-message-routing`; `wolverine-troubleshooting-transports`; `marten-advanced-load-distribution`; `marten-advanced-async-daemon-deep-dive`; and the other `wolverine-integrations-critterwatch-` skills, on routing, service actions, dead letters, the command line and more. No skill on the PC covers actors.

## Summary

When its node stops, a cab goes on at the other node by itself, and nothing is lost or saved twice. What a slice has to live with is the rest:

- **Silence.** On Wolverine's own timings, up to 12 seconds in a clean stop and about a minute after a kill, 71 seconds at most. On the short timings, 2 and 3.4 seconds. With no node stopping it is 4.9 and 1.0 already, because the queues are polled.
- **Order.** After all nine kills on Wolverine's own timings, and two of nine clean stops, the newest messages were handled before up to a minute of older ones. A deployment that replaces both nodes did it in every repeat, on both timings.
- **Twice.** A handler that was running when its node stopped ran again in all nine runs of measure 3. On the short timings that includes a clean stop that gave it time to finish, where it started three times. The cab's events were saved once each time.
- **CritterWatch** shows the move within seconds and records it. For the first minute after a kill its Cluster tab shows the dead node as healthy, it raised no alert, and nothing in it says that a cab is silent or that messages came late.

For a cab whose handlers make no calls, the measurements support the short timings. They don't repair the order, so a cab's messages need a time or a number that the cab checks. `FINDINGS.md` says which messages that matters to.

Seven issues are drafted there, three for JasperFx/wolverine and four for CritterWatch in JasperFx/ProductSupport. The first is the one to meet soonest: on Marten, an actor's handler that sets two reminders always fails.

### Verified

`BASE` is `d94be114f3a854015716b16d40ad8999cc321e25`. Every `dotnet` command ran with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1`. In the outputs, `<repo>` and `<sdk>` stand for two folders on Erik's PC (deviation 3).

1. **Paths.**

```text
$ git diff --name-only d94be114f3a854015716b16d40ad8999cc321e25...HEAD
Directory.Packages.props
docs/handoffs/box-1-pass-7-report.md
spikes/05-a-node-stops/Cab/Cab.cs
spikes/05-a-node-stops/Cab/Cab.csproj
spikes/05-a-node-stops/Cab/Program.cs
spikes/05-a-node-stops/Cab/Trace.cs
spikes/05-a-node-stops/Console/Console.csproj
spikes/05-a-node-stops/Console/Program.cs
spikes/05-a-node-stops/FINDINGS.md
spikes/05-a-node-stops/Run/Child.cs
spikes/05-a-node-stops/Run/Console.cs
spikes/05-a-node-stops/Run/Flow.cs
spikes/05-a-node-stops/Run/Hold.cs
spikes/05-a-node-stops/Run/Measures.cs
spikes/05-a-node-stops/Run/Program.cs
spikes/05-a-node-stops/Run/Programs.cs
spikes/05-a-node-stops/Run/Run.csproj
spikes/05-a-node-stops/Run/Stage.cs
spikes/05-a-node-stops/Run/Watcher.cs
spikes/05-a-node-stops/pages/1-kill-before-cluster.png
spikes/05-a-node-stops/pages/2-kill-40s-cluster.png
spikes/05-a-node-stops/pages/3-kill-70s-cluster.png
spikes/05-a-node-stops/pages/4-kill-40s-actors-refreshed.png
spikes/05-a-node-stops/pages/5-kill-80s-timeline-lifecycle-shown.png
spikes/05-a-node-stops/pages/6-clean-25s-actors-not-refreshed.png
spikes/05-a-node-stops/pages/7-clean-20s-actors-refreshed.png
spikes/05-a-node-stops/pages/8-clean-reloaded-timeline-as-it-opens.png
spikes/05-a-node-stops/repro/drained-twice.cs
spikes/05-a-node-stops/repro/overtaken.cs
spikes/05-a-node-stops/repro/two-reminders.cs
```

2. **The placed file.** It is its appendix.

```text
$ sha256sum Directory.Packages.props
5e07c31aa4c846fd7abdddc9a136530c34b65ad310138ca9d286488dfda0af29 *Directory.Packages.props
```

3. **NuGet.** Every pin is there and listed. Read on 2026-12-22 (US Central) from the two endpoints that the handoff names, by a script outside the repo.

```text
package | pin | listed | highest stable version listed
Alba | 9.0.1 | true | 9.0.1
Bobcat | 1.5.2 | true | 1.5.2
Bobcat.TUnit | 1.5.2 | true | 1.5.2
CritterWatch | 2.1.0 | true | 2.1.0
Marten | 10.6.0 | true | 10.6.0
Marten.PgVector | 10.6.0 | true | 10.6.0
TUnit | 1.95.9 | true | 1.95.10
Testcontainers.PostgreSql | 4.17.0 | true | 4.17.0
Wolverine.CritterWatch | 2.1.0 | true | 2.1.0
WolverineFx | 7.4.1 | true | 7.4.1
WolverineFx.AI | 7.4.1 | true | 7.4.1
WolverineFx.Actors | 7.4.1 | true | 7.4.1
WolverineFx.Bobcat | 7.4.1 | true | 7.4.1
WolverineFx.Grpc | 7.4.1 | true | 7.4.1
WolverineFx.Http | 7.4.1 | true | 7.4.1
WolverineFx.Http.Marten | 7.4.1 | true | 7.4.1
WolverineFx.Marten | 7.4.1 | true | 7.4.1
WolverineFx.RuntimeCompilation | 7.4.1 | true | 7.4.1
WolverineFx.SignalR | 7.4.1 | true | 7.4.1
```

4. **Builds.** The solution holds no project, and the console's project has nothing older than the repo's pins.

```text
$ cat CritterCabs.slnx
<Solution>
</Solution>
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
<sdk>\NuGet.targets(200,5): warning : Unable to find a project to restore! [<repo>\CritterCabs.slnx]

Build succeeded.

<sdk>\NuGet.targets(200,5): warning : Unable to find a project to restore! [<repo>\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.02
$ echo $?
0
$ dotnet build spikes/01-grpc-into-an-actor
  Determining projects to restore...
  All projects are up-to-date for restore.
  Spike01 -> <repo>\spikes\01-grpc-into-an-actor\bin\Debug\net11.0\Spike01.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.40
$ echo $?
0
$ dotnet build spikes/02-actor-calls-a-service
  Determining projects to restore...
  All projects are up-to-date for restore.
  Spike02 -> <repo>\spikes\02-actor-calls-a-service\bin\Debug\net11.0\Spike02.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.58
$ echo $?
0
$ dotnet build spikes/03-bobcat-specs-an-actor
  Determining projects to restore...
  All projects are up-to-date for restore.
  Spike03 -> <repo>\spikes\03-bobcat-specs-an-actor\bin\Debug\net11.0\Spike03.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.32
$ echo $?
0
$ dotnet build spikes/04-two-hosts-by-grpc/Specs
  Determining projects to restore...
  All projects are up-to-date for restore.
  Contracts -> <repo>\spikes\04-two-hosts-by-grpc\Contracts\bin\Debug\net11.0\Contracts.dll
  Other -> <repo>\spikes\04-two-hosts-by-grpc\Other\bin\Debug\net11.0\Other.dll
  Caller -> <repo>\spikes\04-two-hosts-by-grpc\Caller\bin\Debug\net11.0\Caller.dll
  Specs -> <repo>\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.75
$ echo $?
0
$ dotnet list spikes/05-a-node-stops/Console package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Console' has the following package references
   [net11.0]:
   Top-level Package              Requested   Resolved
   > CritterWatch                 2.1.0       2.1.0
   > Marten.PgVector              10.6.0      10.6.0
   > WolverineFx.Actors           7.4.1       7.4.1
   > WolverineFx.AI               7.4.1       7.4.1
   > WolverineFx.Http             7.4.1       7.4.1
   > WolverineFx.Http.Marten      7.4.1       7.4.1
   > WolverineFx.SignalR          7.4.1       7.4.1

   Transitive Package                                     Resolved
   > Asp.Versioning.Abstractions                          10.0.0
   > Azure.Core                                           1.53.0
   > Azure.Identity                                       1.21.0
   > CritterWatch.Services                                2.1.0
   > Cronos                                               0.11.0
   > FastExpressionCompiler                               6.0.0
   > ImTools                                              4.0.0
   > JasperFx                                             3.37.0
   > JasperFx.DynamicLinq                                 3.30.0
   > JasperFx.Events                                      3.37.0
   > JasperFx.SourceGenerator                             3.37.0
   > Marten                                               10.6.0
   > Marten.AspNetCore                                    10.6.0
   > MessagePack                                          3.1.12
   > MessagePack.Annotations                              3.1.12
   > MessagePackAnalyzer                                  3.1.12
   > Microsoft.AspNetCore.Http.Connections.Client         11.0.0
   > Microsoft.AspNetCore.OpenApi                         11.0.0
   > Microsoft.AspNetCore.SignalR.Client                  11.0.0
   > Microsoft.AspNetCore.SignalR.Client.Core             11.0.0
   > Microsoft.AspNetCore.SignalR.StackExchangeRedis      10.0.15
   > Microsoft.Azure.SignalR                              1.32.0
   > Microsoft.Azure.SignalR.Protocols                    1.32.0
   > Microsoft.Bcl.AsyncInterfaces                        10.0.3
   > Microsoft.Bcl.TimeProvider                           11.0.0
   > Microsoft.Extensions.AI.Abstractions                 10.9.0
   > Microsoft.Identity.Client                            4.83.1
   > Microsoft.Identity.Client.Extensions.Msal            4.83.1
   > Microsoft.IdentityModel.Abstractions                 8.14.0
   > Microsoft.IO.RecyclableMemoryStream                  3.0.1
   > Microsoft.NET.StringTools                            17.11.4
   > Microsoft.OpenApi                                    3.11.0
   > NetTopologySuite                                     2.6.0
   > NetTopologySuite.IO.PostGis                          2.1.0
   > NewId                                                4.0.1
   > Newtonsoft.Json                                      13.0.3
   > Npgsql                                               11.0.0
   > Npgsql.NetTopologySuite                              11.0.0
   > NuGet.Versioning                                     7.9.0
   > Pgvector                                             0.3.2
   > Pipelines.Sockets.Unofficial                         2.2.8
   > Polly.Core                                           8.6.5
   > Spectre.Console                                      0.55.0
   > Spectre.Console.Ansi                                 0.55.0
   > StackExchange.Redis                                  2.7.27
   > System.ClientModel                                   1.10.0
   > System.Linq.Dynamic.Core                             1.7.4
   > System.Memory.Data                                   10.0.3
   > System.Security.Cryptography.ProtectedData           4.5.0
   > Weasel.Core                                          10.4.1
   > Weasel.Postgresql                                    10.4.1
   > Weasel.Storage                                       10.4.1
   > Wolverine.CritterWatch                               2.1.0
   > WolverineFx                                          7.4.1
   > WolverineFx.Analyzers                                7.4.1
   > WolverineFx.Marten                                   7.4.1
   > WolverineFx.Postgresql                               7.4.1
   > WolverineFx.RDBMS                                    7.4.1
```

5. **The full run.** It exits 0, with a line for every measure, way, timing and repeat: 113 lines, the same as in `FINDINGS.md`. Its log was kept outside the repo.

```text
$ dotnet run --project spikes/05-a-node-stops/Run
1 | clean | own | leader | 1 | silent for 11.4 s, from -1.8 s; the slot moved at +9.7 s, the first message there at +9.6 s, the node's row gone at +0.1 s, caught up at +9.9 s; the cab on the other node: silent for 0.1 s, from -4.7 s
1 | clean | own | leader | 2 | silent for 11.2 s, from -1.8 s; the slot moved at +9.5 s, the first message there at +9.4 s, the node's row gone at +0.1 s, caught up at +9.7 s; the cab on the other node: silent for 0.1 s, from +1.5 s
1 | clean | own | leader | 3 | silent for 11.2 s, from -1.8 s; the slot moved at +9.5 s, the first message there at +9.4 s, the node's row gone at +0.1 s, caught up at +9.8 s; the cab on the other node: silent for 0.1 s, from -1.5 s
1 | clean | own | not leader | 1 | silent for 10.5 s, from -2.9 s; the slot moved at +7.5 s, the first message there at +7.5 s, the node's row gone at +0.1 s, caught up at +7.8 s; the cab on the other node: silent for 0.1 s, from +10.5 s
1 | clean | own | not leader | 2 | silent for 11.1 s, from -2.9 s; the slot moved at +8.3 s, the first message there at +8.2 s, the node's row gone at +0.1 s, caught up at +8.5 s; the cab on the other node: silent for 0.1 s, from +0.7 s
1 | clean | own | not leader | 3 | silent for 11.4 s, from -3.0 s; the slot moved at +8.4 s, the first message there at +8.4 s, the node's row gone at +0.1 s, caught up at +8.7 s; the cab on the other node: silent for 0.1 s, from -1.4 s
1 | clean | short | leader | 1 | silent for 1.3 s, from -0.2 s; the slot moved at +1.1 s, the first message there at +1.1 s, the node's row gone at +0.1 s, caught up at +1.1 s; the cab on the other node: silent for 0.1 s, from -4.3 s
1 | clean | short | leader | 2 | silent for 1.4 s, from -0.5 s; the slot moved at +0.9 s, the first message there at +0.9 s, the node's row gone at +0.1 s, caught up at +0.9 s; the cab on the other node: silent for 0.1 s, from +0.9 s
1 | clean | short | leader | 3 | silent for 1.0 s, from -1.1 s; the slot moved at +0.2 s, the first message there at +0.2 s, the node's row gone at +0.0 s, caught up at never; the cab on the other node: silent for 0.1 s, from -4.2 s
1 | clean | short | not leader | 1 | silent for 1.0 s, from -1.0 s; the slot moved at +1.0 s, the first message there at +1.0 s, the node's row gone at +0.1 s, caught up at never; the cab on the other node: silent for 0.1 s, from +4.1 s
1 | clean | short | not leader | 2 | silent for 2.0 s, from -1.0 s; the slot moved at +1.1 s, the first message there at +1.1 s, the node's row gone at +0.1 s, caught up at +1.1 s; the cab on the other node: silent for 0.1 s, from -4.1 s
1 | clean | short | not leader | 3 | silent for 2.0 s, from -0.9 s; the slot moved at +1.1 s, the first message there at +1.1 s, the node's row gone at +0.1 s, caught up at +1.1 s; the cab on the other node: silent for 0.1 s, from -3.3 s
1 | kill | own | leader | 1 | silent for 61.4 s, from -2.3 s; the slot moved at +59.2 s, the first message there at +59.2 s, the node's row gone at +69.3 s, caught up at +60.9 s; the cab on the other node: silent for 0.1 s, from +32.8 s
1 | kill | own | leader | 2 | silent for 61.2 s, from -1.6 s; the slot moved at +59.7 s, the first message there at +59.7 s, the node's row gone at +69.7 s, caught up at +61.5 s; the cab on the other node: silent for 0.1 s, from -4.7 s
1 | kill | own | leader | 3 | silent for 61.3 s, from -2.2 s; the slot moved at +59.1 s, the first message there at +59.1 s, the node's row gone at +69.1 s, caught up at +61.0 s; the cab on the other node: silent for 0.1 s, from +30.9 s
1 | kill | own | not leader | 1 | silent for 71.3 s, from -3.0 s; the slot moved at +68.4 s, the first message there at +68.3 s, the node's row gone at +78.3 s, caught up at +70.5 s; the cab on the other node: silent for 0.1 s, from +60.2 s
1 | kill | own | not leader | 2 | silent for 70.8 s, from -2.9 s; the slot moved at +67.9 s, the first message there at +67.8 s, the node's row gone at +77.9 s, caught up at +70.1 s; the cab on the other node: silent for 0.1 s, from -0.9 s
1 | kill | own | not leader | 3 | silent for 70.9 s, from -2.9 s; the slot moved at +68.1 s, the first message there at +68.0 s, the node's row gone at +78.0 s, caught up at +70.4 s; the cab on the other node: silent for 0.1 s, from +70.3 s
1 | kill | short | leader | 1 | silent for 3.3 s, from -0.1 s; the slot moved at +3.3 s, the first message there at +3.3 s, the node's row gone at +4.2 s, caught up at +3.3 s; the cab on the other node: silent for 0.1 s, from +5.9 s
1 | kill | short | leader | 2 | silent for 3.4 s, from -0.4 s; the slot moved at +3.0 s, the first message there at +3.0 s, the node's row gone at +4.0 s, caught up at +3.0 s; the cab on the other node: silent for 0.1 s, from +3.0 s
1 | kill | short | leader | 3 | silent for 3.3 s, from -0.6 s; the slot moved at +2.8 s, the first message there at +2.7 s, the node's row gone at +3.7 s, caught up at +2.8 s; the cab on the other node: silent for 0.1 s, from -0.9 s
1 | kill | short | not leader | 1 | silent for 2.9 s, from +0.0 s; the slot moved at +2.9 s, the first message there at +2.8 s, the node's row gone at +3.8 s, caught up at +2.9 s; the cab on the other node: silent for 0.1 s, from +4.7 s
1 | kill | short | not leader | 2 | silent for 3.3 s, from -0.1 s; the slot moved at +3.2 s, the first message there at +3.2 s, the node's row gone at +4.2 s, caught up at +3.2 s; the cab on the other node: silent for 0.1 s, from +4.7 s
1 | kill | short | not leader | 3 | silent for 2.9 s, from +0.0 s; the slot moved at +2.9 s, the first message there at +2.9 s, the node's row gone at +3.9 s, caught up at +2.9 s; the cab on the other node: silent for 0.1 s, from -1.3 s
1 | none | own | leader | 1 | silent for 4.9 s, from -3.3 s; the cab on the other node: silent for 0.1 s, from +19.6 s
1 | none | own | leader | 2 | silent for 4.9 s, from +13.3 s; the cab on the other node: silent for 0.1 s, from -2.0 s
1 | none | own | leader | 3 | silent for 4.9 s, from +3.2 s; the cab on the other node: silent for 0.1 s, from +27.4 s
1 | none | own | not leader | 1 | silent for 4.9 s, from +27.1 s; the cab on the other node: silent for 0.1 s, from +6.0 s
1 | none | own | not leader | 2 | silent for 4.9 s, from -2.9 s; the cab on the other node: silent for 0.1 s, from +6.7 s
1 | none | own | not leader | 3 | silent for 4.9 s, from -2.9 s; the cab on the other node: silent for 0.1 s, from +12.1 s
1 | none | short | leader | 1 | silent for 1.0 s, from +13.8 s; the cab on the other node: silent for 0.1 s, from +27.4 s
1 | none | short | leader | 2 | silent for 1.0 s, from +23.4 s; the cab on the other node: silent for 0.1 s, from +27.3 s
1 | none | short | leader | 3 | silent for 1.0 s, from +24.2 s; the cab on the other node: silent for 0.1 s, from +27.4 s
1 | none | short | not leader | 1 | silent for 1.0 s, from +4.0 s; the cab on the other node: silent for 0.1 s, from +26.2 s
1 | none | short | not leader | 2 | silent for 1.0 s, from +28.3 s; the cab on the other node: silent for 0.1 s, from +24.1 s
1 | none | short | not leader | 3 | silent for 1.0 s, from +21.2 s; the cab on the other node: silent for 0.1 s, from +7.9 s
2 | clean | own | leader | 1 | sent 188, handled 188, lost 0, handled twice 0, late 0; the cab on the other node: sent 188, handled 188, lost 0, handled twice 0, late 0
2 | clean | own | leader | 2 | sent 186, handled 186, lost 0, handled twice 0, late 53, by up to 1 places (message 92 came after 145), after waiting 0.4 to 5.5 s; at the stop: 53 not yet sent, and then waited in the queue; the cab on the other node: sent 186, handled 186, lost 0, handled twice 0, late 0
2 | clean | own | leader | 3 | sent 186, handled 186, lost 0, handled twice 0, late 0; the cab on the other node: sent 186, handled 186, lost 0, handled twice 0, late 0
2 | clean | own | not leader | 1 | sent 167, handled 167, lost 0, handled twice 0, late 0; the cab on the other node: sent 167, handled 167, lost 0, handled twice 0, late 0
2 | clean | own | not leader | 2 | sent 174, handled 174, lost 0, handled twice 0, late 0; the cab on the other node: sent 174, handled 174, lost 0, handled twice 0, late 0
2 | clean | own | not leader | 3 | sent 176, handled 176, lost 0, handled twice 0, late 0; the cab on the other node: sent 176, handled 176, lost 0, handled twice 0, late 0
2 | clean | short | leader | 1 | sent 103, handled 103, lost 0, handled twice 0, late 0; the cab on the other node: sent 103, handled 103, lost 0, handled twice 0, late 0
2 | clean | short | leader | 2 | sent 100, handled 100, lost 0, handled twice 0, late 0; the cab on the other node: sent 100, handled 100, lost 0, handled twice 0, late 0
2 | clean | short | leader | 3 | sent 94, handled 94, lost 0, handled twice 0, late 0; the cab on the other node: sent 94, handled 94, lost 0, handled twice 0, late 0
2 | clean | short | not leader | 1 | sent 101, handled 101, lost 0, handled twice 0, late 0; the cab on the other node: sent 101, handled 101, lost 0, handled twice 0, late 0
2 | clean | short | not leader | 2 | sent 102, handled 102, lost 0, handled twice 0, late 0; the cab on the other node: sent 102, handled 102, lost 0, handled twice 0, late 0
2 | clean | short | not leader | 3 | sent 102, handled 102, lost 0, handled twice 0, late 0; the cab on the other node: sent 102, handled 102, lost 0, handled twice 0, late 0
2 | kill | own | leader | 1 | sent 695, handled 695, lost 0, handled twice 0, late 376, by up to 3 places (message 607 came after 645), after waiting 1.8 to 38.3 s; at the stop: 376 not yet sent, and then waited in the queue; the cab on the other node: sent 695, handled 695, lost 0, handled twice 0, late 0
2 | kill | own | leader | 2 | sent 699, handled 699, lost 0, handled twice 0, late 254, by up to 3 places (message 614 came after 650), after waiting 1.9 to 26.4 s; at the stop: 254 not yet sent, and then waited in the queue; the cab on the other node: sent 699, handled 699, lost 0, handled twice 0, late 0
2 | kill | own | leader | 3 | sent 695, handled 695, lost 0, handled twice 0, late 594, by up to 4 places (message 628 came after 645), after waiting 2.0 to 59.5 s; at the stop: 3 in the queue, 1 not seen anywhere, 590 not yet sent, and then waited in the queue; the cab on the other node: sent 695, handled 695, lost 0, handled twice 0, late 0
2 | kill | own | not leader | 1 | sent 786, handled 786, lost 0, handled twice 0, late 175, by up to 6 places (message 720 came after 740), after waiting 2.2 to 19.1 s; at the stop: 175 not yet sent, and then waited in the queue; the cab on the other node: sent 786, handled 786, lost 0, handled twice 0, late 0
2 | kill | own | not leader | 2 | sent 793, handled 793, lost 0, handled twice 0, late 289, by up to 7 places (message 721 came after 736), after waiting 2.3 to 30.2 s; at the stop: 289 not yet sent, and then waited in the queue; the cab on the other node: sent 793, handled 793, lost 0, handled twice 0, late 0
2 | kill | own | not leader | 3 | sent 795, handled 795, lost 0, handled twice 0, late 450, by up to 7 places (message 721 came after 737), after waiting 2.4 to 45.8 s; at the stop: 450 not yet sent, and then waited in the queue; the cab on the other node: sent 795, handled 795, lost 0, handled twice 0, late 0
2 | kill | short | leader | 1 | sent 125, handled 125, lost 0, handled twice 0, late 0; the cab on the other node: sent 125, handled 125, lost 0, handled twice 0, late 0
2 | kill | short | leader | 2 | sent 121, handled 121, lost 0, handled twice 0, late 0; the cab on the other node: sent 121, handled 121, lost 0, handled twice 0, late 0
2 | kill | short | leader | 3 | sent 120, handled 120, lost 0, handled twice 0, late 0; the cab on the other node: sent 120, handled 120, lost 0, handled twice 0, late 0
2 | kill | short | not leader | 1 | sent 121, handled 121, lost 0, handled twice 0, late 0; the cab on the other node: sent 121, handled 121, lost 0, handled twice 0, late 0
2 | kill | short | not leader | 2 | sent 123, handled 123, lost 0, handled twice 0, late 0; the cab on the other node: sent 123, handled 123, lost 0, handled twice 0, late 0
2 | kill | short | not leader | 3 | sent 121, handled 121, lost 0, handled twice 0, late 0; the cab on the other node: sent 121, handled 121, lost 0, handled twice 0, late 0
2 | none | own | leader | 1 | sent 350, handled 350, lost 0, handled twice 0, late 0; the cab on the other node: sent 350, handled 350, lost 0, handled twice 0, late 0
2 | none | own | leader | 2 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | own | leader | 3 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | own | not leader | 1 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | own | not leader | 2 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | own | not leader | 3 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | leader | 1 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | leader | 2 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | leader | 3 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | not leader | 1 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | not leader | 2 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
2 | none | short | not leader | 3 | sent 351, handled 351, lost 0, handled twice 0, late 0; the cab on the other node: sent 351, handled 351, lost 0, handled twice 0, late 0
3 | clean | short | drain 2 s | 1 | the handler started 2 times (on the stopped node at -1.1 s, on the other at +5.8 s) and got to its end 1 times (on the other at +11.8 s); events 1 (by the other, attempt 1); the process ended at +4.1 s, the slot moved at +3.8 s
3 | clean | short | drain 2 s | 2 | the handler started 2 times (on the stopped node at -1.1 s, on the other at +8.8 s) and got to its end 1 times (on the other at +14.9 s); events 1 (by the other, attempt 1); the process ended at +4.1 s, the slot moved at +3.7 s
3 | clean | short | drain 2 s | 3 | the handler started 2 times (on the stopped node at -1.1 s, on the other at +9.3 s) and got to its end 1 times (on the other at +15.3 s); events 1 (by the other, attempt 1); the process ended at +4.1 s, the slot moved at +3.2 s
3 | clean | short | time to finish | 1 | the handler started 3 times (on the stopped node at -1.1 s, on the other at +4.3 s, on the other at +10.4 s) and got to its end 3 times (on the stopped node at +4.9 s, on the other at +10.3 s, on the other at +16.4 s); events 1 (by the stopped node, attempt 1); the process ended at +5.0 s, the slot moved at +3.3 s
3 | clean | short | time to finish | 2 | the handler started 3 times (on the stopped node at -1.1 s, on the other at +4.9 s, on the other at +11.0 s) and got to its end 3 times (on the stopped node at +4.9 s, on the other at +10.9 s, on the other at +17.0 s); events 1 (by the stopped node, attempt 1); the process ended at +5.0 s, the slot moved at +3.8 s
3 | clean | short | time to finish | 3 | the handler started 3 times (on the stopped node at -1.1 s, on the other at +4.9 s, on the other at +10.9 s) and got to its end 3 times (on the stopped node at +5.0 s, on the other at +10.9 s, on the other at +17.0 s); events 1 (by the stopped node, attempt 1); the process ended at +5.1 s, the slot moved at +3.9 s
3 | kill | short | - | 1 | the handler started 2 times (on the stopped node at -1.1 s, on the other at +4.1 s) and got to its end 1 times (on the other at +10.1 s); events 1 (by the other, attempt 1); the process ended at +0.0 s, the slot moved at +3.1 s
3 | kill | short | - | 2 | the handler started 2 times (on the stopped node at -1.0 s, on the other at +4.0 s) and got to its end 1 times (on the other at +10.1 s); events 1 (by the other, attempt 1); the process ended at +0.0 s, the slot moved at +3.0 s
3 | kill | short | - | 3 | the handler started 2 times (on the stopped node at -1.1 s, on the other at +4.1 s) and got to its end 1 times (on the other at +10.1 s); events 1 (by the other, attempt 1); the process ended at +0.0 s, the slot moved at +3.1 s
4 | clean | own | - | 1 | running at the stop: started 1 times (on the stopped node at -1.1 s), saved 1 times (by the stopped node at +5.0 s); waiting at the stop: started 1 times (on the other at +14.4 s), saved 1 times (by the other at +15.4 s); the cab's own events 2; the process ended at +5.1 s
4 | clean | short | - | 1 | running at the stop: started 1 times (on the stopped node at -1.1 s), saved 1 times (by the stopped node at +4.9 s); waiting at the stop: started 1 times (on the other at +8.2 s), saved 1 times (by the other at +9.3 s); the cab's own events 2; the process ended at +5.0 s
4 | clean | short | - | 2 | running at the stop: started 1 times (on the stopped node at -1.0 s), saved 1 times (by the stopped node at +5.0 s); waiting at the stop: started 1 times (on the other at +6.8 s), saved 1 times (by the other at +7.8 s); the cab's own events 2; the process ended at +5.1 s
4 | clean | short | - | 3 | running at the stop: started 1 times (on the stopped node at -1.1 s), saved 1 times (by the stopped node at +4.9 s); waiting at the stop: started 1 times (on the other at +7.2 s), saved 1 times (by the other at +8.2 s); the cab's own events 2; the process ended at +5.0 s
4 | kill | own | - | 1 | running at the stop: started 2 times (on the stopped node at -1.1 s, on the other at +80.1 s), saved 1 times (by the other at +86.2 s); waiting at the stop: started 1 times (on the other at +86.2 s), saved 1 times (by the other at +87.2 s); the cab's own events 2; the process ended at +0.0 s
4 | kill | short | - | 1 | running at the stop: started 2 times (on the stopped node at -1.1 s, on the other at +7.1 s), saved 1 times (by the other at +13.2 s); waiting at the stop: started 1 times (on the other at +13.2 s), saved 1 times (by the other at +14.2 s); the cab's own events 2; the process ended at +0.0 s
4 | kill | short | - | 2 | running at the stop: started 2 times (on the stopped node at -1.1 s, on the other at +6.6 s), saved 1 times (by the other at +12.7 s); waiting at the stop: started 1 times (on the other at +12.7 s), saved 1 times (by the other at +13.7 s); the cab's own events 2; the process ended at +0.0 s
4 | kill | short | - | 3 | running at the stop: started 2 times (on the stopped node at -1.1 s, on the other at +8.2 s), saved 1 times (by the other at +14.2 s); waiting at the stop: started 1 times (on the other at +14.2 s), saved 1 times (by the other at +15.2 s); the cab's own events 2; the process ended at +0.0 s
5 | clean | short | - | 1 | no node owned the slot from +0.1 s to +0.3 s; one-time reminders due before that: none came due; in that time: 1 fired, on the other, 1.0 to 1.0 s late; after it: 39 fired, on the other, 0.0 to 1.0 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.0, -0.0, 4.3*, 9.3*, 14.2*, 19.2*, 24.2*, 29.2*, 34.2* s (* on the other node), its longest gap 5.0 s
5 | clean | short | - | 1 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
5 | clean | short | - | 2 | no node owned the slot from +0.1 s to +1.0 s; one-time reminders due before that: none came due; in that time: 2 fired, on the other, 1.3 to 1.8 s late; after it: 38 fired, on the other, 0.2 to 0.8 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.1, -0.2, 5.0*, 10.0*, 15.0*, 20.0*, 25.0*, 30.0*, 35.0* s (* on the other node), its longest gap 5.2 s
5 | clean | short | - | 2 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
5 | clean | short | - | 3 | no node owned the slot from +0.1 s to +0.7 s; one-time reminders due before that: none came due; in that time: 1 fired, on the other, 1.4 to 1.4 s late; after it: 39 fired, on the other, 0.4 to 0.9 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.1, -0.1, 4.6*, 9.6*, 14.6*, 19.6*, 24.6*, 29.6*, 34.6* s (* on the other node), its longest gap 5.0 s
5 | clean | short | - | 3 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
5 | kill | short | - | 1 | no node owned the slot from +0.0 s to +3.9 s; one-time reminders due before that: none came due; in that time: 8 fired, on the other, 1.1 to 4.6 s late; after it: 32 fired, on the other, 0.1 to 0.6 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.1, -0.1, 4.9*, 9.8*, 14.8*, 19.8*, 24.8*, 29.8*, 34.8* s (* on the other node), its longest gap 5.0 s
5 | kill | short | - | 1 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
5 | kill | short | - | 2 | no node owned the slot from +0.0 s to +3.9 s; one-time reminders due before that: none came due; in that time: 8 fired, on the other, 1.2 to 4.6 s late; after it: 32 fired, on the other, 0.1 to 0.7 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.1, -0.1, 4.9*, 9.8*, 14.8*, 19.8*, 24.8*, 29.8*, 34.8* s (* on the other node), its longest gap 5.1 s
5 | kill | short | - | 2 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
5 | kill | short | - | 3 | no node owned the slot from +0.0 s to +3.5 s; one-time reminders due before that: none came due; in that time: 7 fired, on the other, 1.3 to 4.3 s late; after it: 33 fired, on the other, 0.2 to 0.8 s late; never fired 0, fired twice 0, out of order 0; the recurring one fired at -5.0, -0.1, 4.6*, 9.5*, 14.5*, 19.5*, 24.5*, 29.5*, 34.5* s (* on the other node), its longest gap 5.0 s
5 | kill | short | - | 3 | two reminders set by one handler, on a cab whose node stays: 0 of 2 kept; dead letters 1: Spike05.Cabs.SetTwo, Marten.Exceptions.MartenCommandException
6 | clean | own | comes back | 1 | the new node was ready at +18.7 s and took 2 of 4 slots (slot 1 at +9.6 s after that, slot 2 at +9.6 s after that); the cab, in slot 1, moved again; from then to the deployment, by slot: silent for 4.9 s, from +43.4 s / 4.9 s, from +43.4 s / 0.1 s, from +91.4 s / 0.1 s, from +91.4 s, late 0 / 0 / 0 / 0; both nodes replaced, from +93.7 s: the cab moved 1 times (C>D), the four slots 1 / 1 / 1 / 1 times, silent for 9.2 s, from +100.2 s / 9.4 s, from +100.2 s / 4.9 s, from +123.6 s / 0.1 s, from +170.0 s, late 2 / 2 / 0 / 0; over the whole run the cab moved 3 times; lost 0, handled twice 0
6 | clean | own | comes back | 2 | the new node was ready at +19.1 s and took 2 of 4 slots (slot 2 at +8.8 s after that, slot 3 at +8.8 s after that); the cab, in slot 2, moved again; from then to the deployment, by slot: silent for 0.1 s, from +51.3 s / 4.9 s, from +48.1 s / 4.9 s, from +48.1 s / 0.1 s, from +86.5 s, late 0 / 0 / 0 / 0; both nodes replaced, from +94.1 s: the cab moved 1 times (C>E), the four slots 1 / 1 / 1 / 1 times, silent for 4.9 s, from +119.5 s / 10.1 s, from +100.6 s / 9.3 s, from +100.6 s / 0.1 s, from +150.7 s, late 0 / 10 / 10 / 0; over the whole run the cab moved 3 times; lost 0, handled twice 0
6 | clean | own | comes back | 3 | the new node was ready at +18.8 s and took 2 of 4 slots (slot 1 at +9.6 s after that, slot 3 at +9.6 s after that); the cab, in slot 3, moved again; from then to the deployment, by slot: silent for 4.9 s, from +43.5 s / 0.1 s, from +29.3 s / 4.9 s, from +43.5 s / 0.1 s, from +29.3 s, late 0 / 0 / 0 / 0; both nodes replaced, from +93.8 s: the cab moved 1 times (C>E), the four slots 1 / 1 / 1 / 1 times, silent for 9.3 s, from +100.4 s / 15.9 s, from +93.8 s / 10.4 s, from +100.4 s / 17.0 s, from +93.8 s, late 3 / 66 / 3 / 0; over the whole run the cab moved 3 times; lost 0, handled twice 0
6 | clean | short | comes back | 1 | the new node was ready at +12.0 s and took 2 of 4 slots (slot 2 at +1.6 s after that, slot 3 at +1.6 s after that); the cab, in slot 3, moved again; from then to the deployment, by slot: silent for 0.1 s, from +9.5 s / 2.4 s, from +12.5 s / 2.4 s, from +12.5 s / 0.1 s, from +7.8 s, late 0 / 0 / 0 / 0; both nodes replaced, from +32.0 s: the cab moved 2 times (C>D>E), the four slots 2 / 2 / 2 / 2 times, silent for 2.3 s, from +34.1 s / 2.4 s, from +40.6 s / 2.4 s, from +40.6 s / 2.3 s, from +34.1 s, late 7 / 2 / 3 / 6; over the whole run the cab moved 4 times; lost 0, handled twice 0
6 | clean | short | comes back | 2 | the new node was ready at +12.3 s and took 2 of 4 slots (slot 1 at +0.8 s after that, slot 4 at +0.7 s after that); the cab, in slot 1, moved again; from then to the deployment, by slot: silent for 1.4 s, from +12.9 s / 0.1 s, from +8.3 s / 0.1 s, from +8.3 s / 1.4 s, from +12.9 s, late 0 / 0 / 0 / 0; both nodes replaced, from +32.3 s: the cab moved 2 times (C>D>E), the four slots 2 / 2 / 2 / 2 times, silent for 1.6 s, from +41.0 s / 2.1 s, from +34.5 s / 2.1 s, from +34.5 s / 1.6 s, from +41.0 s, late 1 / 6 / 6 / 1; over the whole run the cab moved 4 times; lost 0, handled twice 0
6 | clean | short | comes back | 3 | the new node was ready at +11.7 s and took 2 of 4 slots (slot 2 at +1.7 s after that, slot 3 at +1.7 s after that); the cab, in slot 3, moved again; from then to the deployment, by slot: silent for 0.1 s, from +28.7 s / 2.4 s, from +12.2 s / 2.4 s, from +12.2 s / 0.1 s, from +8.2 s, late 0 / 0 / 0 / 0; both nodes replaced, from +31.7 s: the cab moved 2 times (C>D>E), the four slots 2 / 2 / 2 / 2 times, silent for 1.8 s, from +33.9 s / 2.2 s, from +40.4 s / 2.2 s, from +40.4 s / 1.8 s, from +33.9 s, late 0 / 2 / 2 / 0; over the whole run the cab moved 4 times; lost 0, handled twice 0
7 | clean | own | leader | 1 | the node gone at +0.1 s in the database and +5.1 s in CritterWatch; the new leader at +7.1 s in the database and +10.2 s in CritterWatch; the cab's slot without an owner at +0.1 s in the database and never in CritterWatch; the cab's slot on the other node at +7.2 s in the database and +10.2 s in CritterWatch; CritterWatch differed from the database for 4 s in the nodes, 9 s in the leader, 9 s in the slots' owners; the counts of actors: 0 of 34 reads failed, 0 showed a slot without an owner, all on the other node from +14.8 s; before that they said [2: 12]; alerts none in 185 s; the timeline: 'Node 1 left' at +4.8 s, 'Node 2 assumed leadership' at +7.1 s, 'Agent started on node 2' x 3 at +9.8 s; the cab's history: 164 of 164 handled messages, 0 of the 0 late ones, partial False; the cab was silent for 11.6 s, from -4.4 s
7 | clean | own | leader | 2 | the node gone at +0.1 s in the database and +5.1 s in CritterWatch; the new leader at +7.2 s in the database and +10.2 s in CritterWatch; the cab's slot without an owner at +0.1 s in the database and never in CritterWatch; the cab's slot on the other node at +7.2 s in the database and +10.2 s in CritterWatch; CritterWatch differed from the database for 4 s in the nodes, 9 s in the leader, 9 s in the slots' owners; the counts of actors: 0 of 34 reads failed, 0 showed a slot without an owner, all on the other node from +14.7 s; before that they said [2: 12]; alerts none in 185 s; the timeline: 'Node 1 left' at +4.9 s, 'Node 2 assumed leadership' at +7.1 s, 'Agent started on node 2' x 3 at +10.0 s; the cab's history: 164 of 164 handled messages, 0 of the 0 late ones, partial False; the cab was silent for 11.5 s, from -4.3 s
7 | clean | own | leader | 3 | the node gone at +0.1 s in the database and +5.0 s in CritterWatch; the new leader at +6.4 s in the database and +10.1 s in CritterWatch; the cab's slot without an owner at +0.1 s in the database and never in CritterWatch; the cab's slot on the other node at +6.5 s in the database and +10.1 s in CritterWatch; CritterWatch differed from the database for 4 s in the nodes, 9 s in the leader, 9 s in the slots' owners; the counts of actors: 0 of 35 reads failed, 0 showed a slot without an owner, all on the other node from +9.1 s; before that they said [2: 24]; alerts none in 184 s; the timeline: 'Node 1 left' at +4.3 s, 'Node 2 assumed leadership' at +6.4 s, 'Agent started on node 2' x 3 at +9.3 s; the cab's history: 142 of 156 handled messages, 35 of the 35 late ones, partial False; the cab was silent for 6.5 s, from +0.0 s
7 | kill | own | leader | 1 | the node gone at +69.4 s in the database and +72.6 s in CritterWatch; the new leader at +9.3 s in the database and +12.9 s in CritterWatch; the cab's slot without an owner at never in the database and never in CritterWatch; the cab's slot on the other node at +59.5 s in the database and +62.5 s in CritterWatch; CritterWatch differed from the database for 3 s in the nodes, 3 s in the leader, 2 s in the slots' owners; the counts of actors: 3 of 20 reads failed, the last at +92.1 s, 0 showed a slot without an owner, all on the other node from +97.2 s; before that they said [2: 12]; alerts none in 187 s; the timeline: 'Node 2 assumed leadership' at +9.2 s, 'Agent started on node 2' x 3 at +62.4 s, 'Dormant node 1 ejected' at +72.4 s; the cab's history: 200 of 697 handled messages, 148 of the 496 late ones, partial True; the cab was silent for 61.6 s, from -2.1 s
7 | kill | own | leader | 2 | the node gone at +66.8 s in the database and +70.7 s in CritterWatch; the new leader at +6.7 s in the database and +10.0 s in CritterWatch; the cab's slot without an owner at never in the database and never in CritterWatch; the cab's slot on the other node at +56.9 s in the database and +60.6 s in CritterWatch; CritterWatch differed from the database for 3 s in the nodes, 3 s in the leader, 3 s in the slots' owners; the counts of actors: 2 of 20 reads failed, the last at +89.6 s, 0 showed a slot without an owner, all on the other node from +94.7 s; before that they said [2: 24]; alerts none in 185 s; the timeline: 'Node 2 assumed leadership' at +6.7 s, 'Agent started on node 2' x 3 at +59.9 s, 'Dormant node 1 ejected' at +69.9 s; the cab's history: 200 of 672 handled messages, 96 of the 96 late ones, partial True; the cab was silent for 61.5 s, from -4.6 s
7 | kill | own | leader | 3 | the node gone at +66.4 s in the database and +69.7 s in CritterWatch; the new leader at +6.3 s in the database and +10.1 s in CritterWatch; the cab's slot without an owner at never in the database and never in CritterWatch; the cab's slot on the other node at +56.4 s in the database and +59.6 s in CritterWatch; CritterWatch differed from the database for 3 s in the nodes, 3 s in the leader, 3 s in the slots' owners; the counts of actors: 2 of 21 reads failed, the last at +64.0 s, 0 showed a slot without an owner, all on the other node from +89.1 s; before that they said [2: 12]; alerts none in 184 s; the timeline: 'Node 2 assumed leadership' at +6.2 s, 'Agent started on node 2' x 3 at +59.3 s, 'Dormant node 1 ejected' at +69.3 s; the cab's history: 200 of 667 handled messages, 148 of the 206 late ones, partial True; the cab was silent for 56.4 s, from +0.0 s
done in 525 s, 10 at once, without the container's start
$ echo $?
0
```

6. **Nothing left behind.** Run more than a minute after the last run. The two containers are older than this pass. No process of the spike was listed.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   7 days ago    Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   12 days ago   Exited (0) 12 days ago             marten-snapshot-repro-pg
$ tasklist //FO CSV | grep -iE '"(Cab|Console|Run|overtaken|drained-twice|two-reminders)\.exe'
$ echo $?
1
```

7. **The findings note's headings.**

```text
$ grep '^## ' spikes/05-a-node-stops/FINDINGS.md
## Question
## Built
## Measured
## Finding
## For the model
## For JasperFx
## Posts
```

### Deviations

1. In measure 5 the cab sets one reminder in each message. A handler that sets several is the simpler way to write it, and it fails on Marten 10.6.0 with WolverineFx.Marten 7.4.1. That is issue 1 in `FINDINGS.md`, and measure 5 has a line of its own for the failing case.
2. The pages were looked at in two clean stops and two kills, not one of each. The first look had left the Timeline's node entries hidden and the Actor Explorer without a refresh.
3. In Verified, two folders on Erik's PC are written as `<repo>` and `<sdk>`, since no committed log may hold a path of his PC. Nothing else in the outputs was changed.

### Spent against projected

- **Wall-clock:** About 45 minutes, 9 of them for the measured run. Projected: five hours.
- **Compute:** 71 databases with their nodes in the measured run, two trials before it, five stages held open for the pages and for the console that doesn't listen, and some ten runs of the repros. Projected: about 100 stops for each of three or four whole runs.
- **Erik's attention:** None. As projected.
- **Context and tokens:** One long session, which was summarized once on the way. Projected: one long session.
- **The record:** This report, three programs, three repros, the findings note, eight pictures and seven drafts. Projected: the same, without a number of drafts.
- **Scope:** What the handoff names, and nothing else. As projected.
- **Account usage:** One session, no subagents. As projected.
