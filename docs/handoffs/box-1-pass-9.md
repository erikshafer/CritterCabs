# Box 1 · pass 9 — spike 6, `.proto` contracts

*Drafted 2026-12-23 in a cloud thread, after the charter was ruled, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-9-proto-contracts`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 6 and write its findings note. The spike answers one question by measuring:

> Do spike 1's call into the cab and spike 4's two services in one spec run still work with `.proto` contracts?

A trial before the freeze says yes to both, and found four things that C# contracts did not have (see Context). So the spike's weight is on what changes: what a service, a spec and a message must do differently because the contract is a `.proto` file. This handoff gives what must be measured. How the specs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-9-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then add the pin:** place Appendix A. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks, placed with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-9.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | One pin is added, Grpc.Tools at 2.86.0, which turns a `.proto` file into C# when a project builds. No pin moves |

**Then build the spike**, in `spikes/06-proto-contracts/`, outside the solution:

- Start from copies of spike 4's four projects and of what is needed from spike 1, and change only what a `.proto` contract makes necessary. The code is then the same on both sides of the comparison. `FINDINGS.md` lists every change that was needed.
- The contracts are proto-first, in `.proto` files. No code-first contract is left in the folder, except in a repro. Every request to the cab carries the time its sender sent it, as the charter says.
- One command runs the specs from start to finish: `dotnet test --project spikes/06-proto-contracts/Specs`. It starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers.
- The folder keeps one of measure 9's two ways, the one its specs use. The other is tried in a copy outside the repo.
- It references only packages pinned in `Directory.Packages.props`. Grpc.Tools is referenced with `PrivateAssets="all"`, since it is needed only to build.
- Each spec keeps to spike 4's form: `WolverineSpec` and `[BobcatScenario]`, hosts of its own, and the `[After(Test)]` hook. A spec that fails is a measurement, not a fault to fix.
- Each spec prints one line: the measure's number, its shape, the repeat and what was measured, in the form the earlier spikes used.
- Keep timeouts and waits short. Aim for the whole run to take under two minutes once the container is up. Say so in the report if it takes longer.

**The control** is code-first, as measured before. Run spikes 1 and 4 once each as they stand, with no file changed, on the same PC and pins: `dotnet run --project spikes/01-grpc-into-an-actor -- only 2 3 4 5 6 7` and `dotnet test --project spikes/04-two-hosts-by-grpc/Specs`. Compare the `.proto` lines with these, not with the older ones in the findings notes.

**The shapes to compare**, for a call into the cab, over a real connection:

| Shape | How the call reaches the cab |
|---|---|
| Hand over | Spike 1's shape C. Wolverine generates the shim from a proto stub. An ordinary handler takes the request, returns the reply and cascades the cab's own message |
| Send | Spike 1's shape B. A class written by hand over the generated base class sends the cab's own message and returns the reply |

**And for two services in one spec run:**

| Shape | How a call reaches the other service |
|---|---|
| In memory | Spike 4's shape A. Both services start with `AlbaHost.For<T>`, and each client calls the other host's test server. No port is opened |
| Connected | Spike 4's shape B. Both run on Kestrel, each on a free port of `127.0.0.1`, over HTTP/2 without TLS |

As in spike 4, neither of these two may change a service's own `Program.cs` or handlers. What a shape needs is set from the specs, and the findings list it.

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | What Wolverine generates from the proto stub, from `wolverine-diagnostics codegen-preview --grpc <service>`. Is it still the one line that spike 1 shows? If the proto stub overrides a call itself, whose code answers, and does the build or the start say anything? | Hand over |
| 2 | The call and the mailbox, as spike 1's measures 2 to 5: the reply against a 500 ms handler, a call during a 2-second message, 20 calls one after another, and 20 at once. Were they placed on the cab's slot, in order, none overlapping, all saved? | Hand over, Send |
| 3 | A call that cannot succeed. The cab's handler throws, and there is no such cab, as spike 1's measures 6 and 7. Then what a `.proto` file lets through: an id that is not a GUID, an id that is empty, and a sent time that is not set. For each: what the caller sees, and how many dead letters. Then the smallest change that gives the caller `InvalidArgument` for the last three, tried in the handler and as a `Validate` method on the proto stub | Hand over, Send |
| 4 | What becomes of the values. A GUID carried as text, and the sender's time as `google.protobuf.Timestamp`, from the sender's clock to the event in the cab's stream. Is the time equal to the tick? What becomes of an offset that is not zero? | Hand over |
| 5 | A class generated from the `.proto` file, used as a Wolverine message of its own. Send one over a PostgreSQL queue, and one to a durable local queue, with text, a `Timestamp`, an `optional` number, a `repeated` field and a `oneof`. What does the handler get, and is anything lost without an error? For the durable local queue, also read the message back from the body that Wolverine stored, since a handler in the same process may be given the object and not the copy | Default serializer |
| 6 | How the specs connect two services in memory. Try the channel's handler, through `GrpcClientFactoryOptions`, and the primary handler of the client's named HTTP client. For each: what the specs set, whether either host can start first, and whether a call back inside a call works | In memory |
| 7 | Spike 4's measures 1 to 6 again. Which specs pass and fail, and every line that says something that the control's does not | In memory, Connected |
| 8 | What crosses with a call: the correlation id, a tenant id set on the caller's message (Wolverine's mark for whose data it is), the trace id and the idempotency key. Then the same with two calls from two different acts through one client: does the second carry anything of the first's? If an id does not cross, find why, and the smallest change that carries it | In memory, Connected |
| 9 | Where the `.proto` file is compiled: once, in a contracts project that both services reference, or in each service, from the one file, as server on one side and client on the other. Does each service build, does a specs project that references both build, and what must a spec do to name a message? | Both ways |
| 10 | The whole run, repeated: 5 times with TUnit's own parallel running, then once with the specs one at a time. How many runs pass every spec that passed on the first, and which specs vary | All |

Run measures 2 to 4 and 6 to 8 three times each, within the run, and report every repeat, not an average. If repeats disagree, say so in the Finding. Measures 1, 5 and 9 have one answer each and need one run. Measures 1, 9 and 10 are commands and not specs: the findings give each command and what it printed. Spike 4 did not measure the tenant id, so if it does not cross, the repro shows the same call with a code-first contract beside it.

**Then write `spikes/06-proto-contracts/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers both halves of the question, and says which way of connecting in memory and which place to compile the `.proto` file the measurements support. "For the model" says what the first gRPC slice's handoff must hold that it would not need with C# contracts: the projects, the package references, the rules for ids, times and names in a `.proto` file, and which classes may travel on a queue. If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, spike 1's or spike 4's findings, or Wolverine's docs, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro that needs no database, kept in the spike's `repro/` folder. Search JasperFx/wolverine for the same finding first. Open nothing.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 6's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `Directory.Packages.props`, `docs/handoffs/box-1-pass-9-report.md`, `spikes/06-proto-contracts/FINDINGS.md` and other paths under `spikes/06-proto-contracts/`, and nothing else.
2. `sha256sum Directory.Packages.props` prints exactly the hash below. Git Bash's `sha256sum` prints `*` before the file name where the line below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
28ad61aabd92797d5a54cd65449e695398cf3937fa996abc7cc6dd410c8fac82  Directory.Packages.props
```

3. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
4. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project.
5. The control's two commands run to their end, and `git status --porcelain spikes/01-grpc-into-an-actor spikes/04-two-hosts-by-grpc` then prints nothing. Spike 4's exit code is not 0, since 21 of its specs are measurements that fail.
6. `dotnet test --project spikes/06-proto-contracts/Specs` runs every spec, and prints a line for every measure, shape and repeat that is a spec. Its exit code is shown, and is not required to be 0, since a failing spec is a measurement. The report may cut stack traces, SQL and Bobcat's own reports from this output, and from the control's. It keeps every measure's line, every failed spec's name and TUnit's summary. The same lines, and the list of specs passed, failed and skipped, are in `FINDINGS.md`.
7. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the pass started, run 15 seconds after the last run ends, and no process the pass started is still running.
8. `FINDINGS.md` has all seven headings of the form, and its Finding answers both halves of the question from the measurements.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who has ruled for `.proto` contracts and will write the first gRPC slice's handoff on what you find. Report what happened, not what should have. The easy answer, that it still works, is already likely, so do not stop there: look for what is lost without an error, since a C# contract carried a GUID as a GUID, and a `.proto` file cannot. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Do not bend a spec until it passes. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything, and do not argue the choice of `.proto` again: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: the open item "Spike 6" on `docs/state.md`, which is due before the first slice that uses gRPC. It runs while chapter 1 is modelled, and holds nothing up until then.
- Decided before this pass: the gRPC contracts are `.proto` files, called through typed clients and not Wolverine's gRPC message transport; a small sixth spike measures them first; and every message to a cab carries the time its sender sent it. All three are in `docs/rulings/box-1.md`, under "The charter". The entries under spike 6 there are ruled by this freeze.
- From spikes 1 and 4, both measured on code-first contracts:
  - A generated shim whose request is the actor's own message runs beside the mailbox, and 18 of 20 calls at once were refused. Hand over and Send both respect the mailbox. The measurements did not tell them apart, and supported Send as the one with less code. With `.proto` that may turn round, since Hand over needs only an empty proto stub.
  - In memory hides a wrong protocol, a deadline, an outage, a stop during a call and the trace id. Connected shows them.
  - The clients were connected in memory through `WolverineGrpcCodeFirstClientOptions`, which a `.proto` client does not use.
- Not in this pass: a host killed after it has replied, which spike 1 measured 10 of 10 on code-first contracts, and which measure 1 shows to rest on the same line of generated code; a shim generated for the cab's own message, which spike 1 ruled out; what a pair of hosts costs, spike 4's measure 7; streaming calls; TLS; two processes; versioning a `.proto` file; the WolverineFx.Protobuf package, which measure 5 may name but not add; and the real contracts of Fleet and Dispatch, which come from the model.
- What was read, and not measured, on 2026-12-23, in Wolverine's source at its tag `V7.4.1`:
  - A proto stub is an abstract class with `[WolverineGrpcService]` over the generated base class. Wolverine generates a class that inherits it and overrides every call with `InvokeAsync`. `docs/guide/grpc/contracts.md` says that a proto stub must be abstract. A concrete class over the base class, with a name that ends in `GrpcService` and no attribute, is mapped as it is.
  - `AddWolverineGrpcClient<T>()` hands a `.proto` client to Microsoft's client factory, Grpc.Net.ClientFactory, under the name `typeof(T).FullName`. `ConfigureChannel` on it adds to `GrpcClientFactoryOptions.ChannelOptionsActions`.
  - It adds its two interceptors without a scope, so they are made once for each channel and not for each client. The one that sends the headers reads the correlation id and the tenant id from the services it was made with.
  - The section "gRPC and actors" in `docs/guide/grpc/handlers.md` shows the Send shape for a code-first contract, and says nothing of a `.proto` one.
- Checked before the freeze, in a cloud container on 2026-12-23, with SDK 11.0.101, `postgres:19.0` and Appendix A's pins: spike 4's code moved to `.proto` contracts outside the repo, with a few specs added for the call into the cab. All 147 of spike 4's specs ran once. These results are a trial's, and the pass measures them again:
  - Spike 4's specs gave the same 126 passed and 21 failed. No `Program.cs` changed but for the registrations. In memory, both of measure 6's ways worked.
  - Hand over and Send both answered in 5 to 16 ms once warm, before a 500 ms handler had left. Of 20 calls at once, all 20 were placed on the slot and saved, in 3 of 3 repeats.
  - **The correlation id did not cross.** The other service saw a trace id in its place, in memory and connected, in 6 of 6 repeats. With code-first contracts it crossed. Adding `WolverineGrpcClientPropagationInterceptor` a second time, with `InterceptorScope.Client`, carried it, again in 6 of 6. That looks like a bug in WolverineFx.Grpc. The source is the same on Wolverine's `main`, and a search of its issues found none for it. If measure 8 shows it again, draft it.
  - **A proto stub's own override of a call was never run.** The generated class overrode it again, and nothing was said at the build. That may be a gap. If measure 1 shows it again, draft it.
  - **An id that is not a GUID, an empty id and a missing time each reached the caller as `Internal`**, since the handler's parsing threw. With code-first contracts the `Guid` was part of the contract.
  - **Wolverine's default JSON serializer lost data without an error.** A generated class with a `repeated` field and a `oneof`, written and read back, came back with the list empty and the wrong side of the `oneof` set. The queues themselves were not tried.
  - A call and a message in one `.proto` file cannot share a name: `rpc WhoDrives (WhoDrives)` does not compile. Spike 4's contracts have one such pair.
  - With the `.proto` file compiled in each service, both services built, and the specs project did not: every message it named existed twice (`CS0433`).
- Checked on NuGet on 2026-12-23: Grpc.Tools 2.86.0 is the newest, and is listed. Its generated code built and ran on the Google.Protobuf 3.31.1 and the Grpc.Net packages at 2.76.0 that WolverineFx.Grpc 7.4.1 brings with it, so none of those needs a pin, though newer ones are out. WolverineFx.Grpc does not pass Grpc.Tools' build step on to a project that references it, by its package's own dependency list. TUnit 1.95.10 is out and not used. Every other pin is the newest.
- Skills run while drafting: none. This handoff was drafted in a cloud thread, where the JasperFx AI skills are not, and it holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin but Appendix A's, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary, the state page or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: use `wolverine-integrations-grpc`, which spikes 1 and 4 used, and any other JasperFx AI skill on Erik's PC whose name or description covers `.proto` contracts, message serialization or tests over more than one host. Use them only to review the spike's code once it runs and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- The pass stops only processes and containers it started itself, by their ids. Erik's PC holds older containers of the same image, which stay as they are.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. If the control differs from what the findings notes of spikes 1 and 4 say of the newest WolverineFx each names, finish the measures, and say so first in the Finding. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.1.0" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.1.0" />
    <PackageVersion Include="WolverineFx" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Actors" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Grpc" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.AI" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Http" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Http.Marten" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Marten" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.SignalR" Version="7.4.1" />
    <PackageVersion Include="Marten" Version="10.6.0" />
    <PackageVersion Include="Marten.PgVector" Version="10.6.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.9" />
    <PackageVersion Include="Grpc.Tools" Version="2.86.0" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-9-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 9 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from the last like pass's actual, which it names>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
