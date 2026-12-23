# Box 1 · pass 11 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A to K with the handoff's command in Git Bash, and commit them.
3. Give `ShiftEnded` its identity mark with the two commands, check the 12 hashes, and make the edits in the four files. Compare the changed lines with the handoff's, and commit all five.
4. Run checks 1 to 7 and check 9 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 8.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on actors, HTTP endpoints, Marten's events and projections, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 15 minutes. Pass 10, the last pass, took about 4 minutes. This one also runs the specs on PostgreSQL in Docker, and reviews more code with more skills.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, about 40 small NuGet requests, and two or three short CI runs.
- **Erik's attention:** None until the pull request, unless Docker has to be started. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Five new files, eleven edited ones and this report, in about five commits on one branch, with one pull request.
- **Scope:** The 17 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- At the base commit, `a799c4777ed6d83f073ea29e27597444ff76a8af`, the two version commands print `10` and `2`, as the handoff asks. The branch was made from it, and the plan and the projected spend were committed first, as `dc53d4d`.
- Appendices A to K were placed with the handoff's command in Git Bash and committed as `e441825`.
- The two `sed` commands ran once each on the model, and changed one line. All 12 hashes match.
- The four files were edited, with 2026-12-23 as the day, and committed with the model as `d31826c`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 7 came out as written on the first run, and `handoff-lint`, which is check 8, had no findings. The CI workflow passed on its first run. Eleven JasperFx AI skills then reviewed the placed code.

## Role

The appendices and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec or code was changed to make a spec pass. No line of the handoff looked wrong.

## Context

Nothing in it turned out to be untrue. The two things that it calls untried now have an answer:

- **This handoff on Windows** works as written. The specs ran in 6.9 seconds on Erik's PC, with `postgres:19.0` already on it.
- **The CI workflow with Docker** works. GitHub's runner took 54 seconds for the whole job and 19.2 for the specs: 15 passed, 28 skipped, no warnings.

In the four files, the two replaced open items of `docs/state.md` stand where the two old ones stood, and the `scaffold` item is gone from its own place. That is the order the handoff's lines have.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The save comes before the answer.** Wolverine's generated code for the endpoint, printed with `codegen-preview`, saves the message with `SaveChangesAsync` and only then writes the 202. So the comment in `Program.cs` is right.
- **The body has to name the cab too.** The address decides which cab it is, but a body without `cabId` is refused with 422, since every field is required. A terminal sends the id twice. The skill on HTTP endpoints takes the id from the route alone, with `[AsParameters]`. This is for Erik to weigh before a second endpoint copies the shape.
- **The ruled 422 has no spec.** `docs/rulings/box-1.md` says that a command that leaves a field out is refused with 422. The handoff's list of what no spec shows does not name it. A probe outside the repo got 422 for a missing `zone`, `cabId` and `sentAt`, each naming the field.
- **A spec's act has 5 seconds,** by the skill on Bobcat's default, and `FleetSpec` does not raise it. The first post of a run also compiles the endpoint. It took 1.1 seconds on Erik's PC. It passed on CI too, where its time was not looked at. If a spec ever times out on a slow runner, look here first.
- **Two of the endpoint's lookups have no index:** the cab by its terminal and the cab by its driver. For one company's cabs that is small. The unique index on the terminal is an open item already, and nothing is planned for the driver.
- **No error policy is set** for a message to the cab that fails. The skill on sagas gives a clash of two writers a few retries. One node owns a slot at a time, so this matters first with a second node, which is not in this pass.

### On JasperFx products

- No bug was found in Wolverine, Marten or Bobcat, so there is no new draft.
- **A gap in the JasperFx AI skills, as installed on Erik's PC:** none covers Wolverine's actors. The word appears in three of them, and only for the person or program behind an action. The skill on Bobcat specs describes Bobcat 1.0.0 and WolverineFx 6.56, and this repo is on 1.5.2 and 7.4.2. So the cab itself was reviewed against the skills on sagas and on aggregates, which come closest.

## Constraints

- Only the 17 paths of check 1 were touched. WolverineFx.Bobcat.Http is the one new pin.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 23:26:37 | `handoff-lint` | This handoff at `a799c47`, and the 12 files at `d31826c` | Nothing | No findings, exit 0 |
| 23:27:56 | `wolverine-http-fundamentals` | `StartShift.cs`, `Program.cs` | Nothing | The cab's id is sent twice. Its advice on a 202 without a location is what the code does |
| 23:27:56 | `wolverine-http-marten-integration` | `StartShift.cs` | Nothing | Nothing more. Its aggregate attributes would write to the cab's stream beside its mailbox, so they do not fit |
| 23:27:56 | `wolverine-http-hybrid-handlers` | `StartShift.cs`, `Cab.cs` | Nothing | Nothing. The endpoint's name keeps it from being taken for a message handler too |
| 23:27:56 | `wolverine-http-sagas` | `StartShift.cs`, `Cab.cs` | Nothing | Nothing. Check first, send, answer 202 is the shape it gives |
| 23:27:56 | `wolverine-handlers-sagas` | `Cab.cs`, `Program.cs` | Nothing | No error policy |
| 23:27:56 | `marten-aggregate-handler-workflow` | `Cab.cs`, `StartShift.cs` | Nothing | Nothing more |
| 23:27:56 | `marten-projections-single-stream` | `Cab.cs`, `Driver.cs`, `Program.cs` | Nothing | The missing indexes came up here. It prefers one `Evolve` method to several `Apply` methods in new code, which is style |
| 23:27:56 | `critterstack-sdd-bobcat-authoring` | The four files of specs code | Nothing | The 5 seconds |
| 23:27:56 | `critterstack-sdd-code-from-specs` | `StartShift.cs`, `Cab.cs`, against the 14 specs | Nothing | Nothing more |
| 23:27:56 | `critterstack-sdd-specs-from-model` | `StartShiftSpecs.cs` | Nothing | The 422 without a spec |
| 23:27:56 | `wolverine-testing-integration-marten` | `FleetHost.cs`, `FleetSpec.cs` | Nothing | Nothing. Its command prints the endpoint's generated code |

The eleven at 23:27:56 were loaded together. These come close and were not used:

- `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-event-enrichment`, `marten-projections-flat-table`, `marten-projections-raise-side-effects`, `marten-advanced-cross-stream-operations`, `marten-advanced-async-daemon-deep-dive` and `marten-event-subscriptions` are about kinds of projections and event work that this slice does not have.
- `critterstack-sdd-event-model-import` is about the import, and pass 10 ran it over the model.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-with-tunit`, `wolverine-testing-with-testcontainers` and `marten-integration-testing` are about tests that are not Bobcat specs.
- `critterstack-troubleshooting-projections`, `critterstack-troubleshooting-concurrency` and `wolverine-troubleshooting-http` start from an error, and there was none.

## Summary

Start a shift is built. Fleet runs as an app, and all 14 specs of the slice pass on Erik's PC and on CI, the first runs of this slice on Windows and with Docker on GitHub. The other 28 specs stay pending. All 12 hashes match, the build has no warnings, and no check stopped the pass.

The review found no fault in the code. Two points are worth Erik's look, both under Context: a terminal has to send the cab's id in the body as well as in the address, and the ruled 422 for a missing field has no spec. No bug was found in a JasperFx product, but none of the JasperFx AI skills covers Wolverine's actors.

### Verified

`BASE` is `a799c4777ed6d83f073ea29e27597444ff76a8af`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `d31826c`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 17 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only a799c4777ed6d83f073ea29e27597444ff76a8af...HEAD
Directory.Packages.props
README.md
docs/event-model/README.md
docs/handoffs/box-1-pass-11-report.md
docs/state.md
src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/Driver.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
src/CritterCabs.Fleet/Features/CabShift/Zones.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/Known.cs
tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

2. **The hashes.** All 12 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/CritterCabs.Fleet.csproj src/CritterCabs.Fleet/Program.cs src/CritterCabs.Fleet/Features/CabShift/Cab.cs src/CritterCabs.Fleet/Features/CabShift/Driver.cs src/CritterCabs.Fleet/Features/CabShift/StartShift.cs src/CritterCabs.Fleet/Features/CabShift/Zones.cs tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj tests/CritterCabs.Fleet.Specs/FleetHost.cs tests/CritterCabs.Fleet.Specs/FleetSpec.cs tests/CritterCabs.Fleet.Specs/Known.cs tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
346b5df6f969884a5036adf0e42e659a83a0326af611f0049cf2fb73a3c52545 *src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
59fc7ab502003a6e05c6d7767cc74b4e1eef2346b01b35cc8e354651c6b5c6c6 *src/CritterCabs.Fleet/Program.cs
137b5fdabe712314ae8175b2de17b8d588738ea1770ab5aa0cad83bd36a08bac *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
741dbe3f2a50775e8ad3ae362f2165c2b3e7a0be07015433e792a49c51b7729d *src/CritterCabs.Fleet/Features/CabShift/Driver.cs
1c85f3b96578e20ac5a9882a51819451098757b141924f74eacd336e4ad770ea *src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
ac2fdf67b4fa8c62bf50add81b90d8b556768e19d81df4d5223f1a3bececfca8 *src/CritterCabs.Fleet/Features/CabShift/Zones.cs
46189d7361c0667a97f7a9814122e80206dfc2b5de9be65c326daee7a347cf96 *tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
d3a0438db9ae47798ef0cb41b007eb07e4b0260b17dba5dd9bd3a94dde4566bd *tests/CritterCabs.Fleet.Specs/FleetHost.cs
ac9ae928b18060d826c2e3cf66d86b36cc7d7a6ef1c38f8d8070e41c6d7c33ae *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
19c6b44d689c635a30dc69334ebfba736baf5909dba2c638717c3f39f0a7b4e5 *tests/CritterCabs.Fleet.Specs/Known.cs
3563cbf64ac9653fa4df5c07715b10359b8378b45f73cf2dfedbb22c10f523b4 *tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
9699299da979a1ebeeb7d7ca01a77e3442f99aca858e74510b9d2236c77fe636 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

3. **The edits.** The handoff's lines with 2026-12-23 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 a799c4777ed6d83f073ea29e27597444ff76a8af...HEAD -- Directory.Packages.props README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
+    <PackageVersion Include="WolverineFx.Bobcat.Http" Version="7.4.2" />
-[![Stage: modelling](https://img.shields.io/badge/stage-modelling-orange.svg)](docs/state.md)
+[![Stage: building](https://img.shields.io/badge/stage-building-orange.svg)](docs/state.md)
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code, with its 42 specs pending. Building the first slice, Start a shift, is next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. The first slice, Start a shift, is built in Fleet, and its 14 specs pass. The chapter's other 28 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which holds chapter 1's commands, events and view, and its Event Model as C# |
-| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them, and needs no Docker yet |
+| [`src`](src) | The services, one project each: for now Fleet, which starts a cab's shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+- **A slice on the cab, as built.** Start a shift is the example. The endpoint checks the command against what is saved, and answers a refusal in the same call. Otherwise it sends the command to the cab, which decides for itself what to record, and answers 202.
+- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
+- **`scaffold` is not used for the cab.** On WolverineFx 7.4.2 it writes an endpoint that appends to the cab's stream beside its mailbox.
-Box 1: seven sessions, four spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, five spent. Deliverable: chapter 1's first slice built, with its specs green.
-5. Its first slice built from a frozen handoff, with its specs green.
+5. Its first slice built from a frozen handoff, with its specs green. Start a shift, done 2026-12-23.
+| 1 | 5 | 2026-12-23 | The first slice, Start a shift, built with its 14 specs green: good state 5 |
-| Whether Wolverine's `scaffold` writes the first handler skeletons from the declared model | The first slice's handoff |
-| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them, and the first slice's handoff |
-| How a cab's specs are hosted: a host for each spec, in parallel, or, since WolverineFx 7.4.1, one shared host, one spec at a time with a reset before each. And which clock they move: the host's own, or, since 7.4.1, Bobcat's, which only one spec at a time can move. Spike 3's note has the times | The first slice's handoff |
+| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them |
+| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead | Fleet first runs outside its specs, as with Aspire |
-| 1, a cab's shift | Start a shift | Handed off |
+| 1, a cab's shift | Start a shift | Green |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  Restored C:\Code\CritterCabs\src\CritterCabs.Fleet\CritterCabs.Fleet.csproj (in 4.63 sec).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\CritterCabs.Fleet.Specs.csproj (in 4.64 sec).
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.86
$ echo $?
0
```

5. **The specs.** 43 in all, 15 passed, 28 skipped and none failed. The summary, and then the text of `starts a shift` from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 43
  failed: 0
  succeeded: 15
  skipped: 28
  duration: 6s 861ms
```

```text
  starts a shift OK
  ────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, TerminalInstalled (3ms)
╭───┬───────────────────┬────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                             │
├───┼───────────────────┼────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00      │
│ 2 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ When  StartShift is posted to "/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts" (10ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ StartShift │ CabId: #Cab, ShiftId: #Shift, DriverId: #Driver, TerminalId: #Terminal, Zone: "Harbour", SentAt:                        │
│   │            │ 2027-01-04T06:00:00.0000000+00:00                                                                                       │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   ShiftStarted is emitted on the Cab stream #Cab
╭───┬──────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                                                                                      │ Verdict │
├───┼──────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour",           │   OK    │
│   │              │ StartedAt: 2027-01-04T06:00:00.0000000+00:00                                                                │         │
╰───┴──────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 39ms (steps 16ms)
```

6. **All 14 as steps.** The lines are the handoff's. `diff --strip-trailing-cr` against them printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  does not start an ended shift again OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  starts a shift OK
  starts the next shift OK
```

7. **The pins.** All 21 are on NuGet and listed, and each is the highest stable version that is listed. The script reads the two addresses that the handoff names. It is below its output.

```text
$ python $S/nuget.py
CritterWatch 2.1.0 listed=True highest listed stable=2.1.0
Wolverine.CritterWatch 2.1.0 listed=True highest listed stable=2.1.0
WolverineFx 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Actors 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Grpc 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.AI 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Bobcat 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Bobcat.Http 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Http 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Http.Marten 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.Marten 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.RuntimeCompilation 7.4.2 listed=True highest listed stable=7.4.2
WolverineFx.SignalR 7.4.2 listed=True highest listed stable=7.4.2
Marten 10.7.0 listed=True highest listed stable=10.7.0
Marten.PgVector 10.7.0 listed=True highest listed stable=10.7.0
Bobcat 1.5.2 listed=True highest listed stable=1.5.2
Bobcat.Generators 1.5.2 listed=True highest listed stable=1.5.2
Bobcat.TUnit 1.5.2 listed=True highest listed stable=1.5.2
Alba 9.0.1 listed=True highest listed stable=9.0.1
TUnit 1.95.10 listed=True highest listed stable=1.95.10
Testcontainers.PostgreSql 4.17.0 listed=True highest listed stable=4.17.0
21 pins
```

```python
import gzip,json,re,urllib.request
from concurrent.futures import ThreadPoolExecutor
def get(u):
    with urllib.request.urlopen(u,timeout=30) as r: b=r.read()
    return json.loads(gzip.decompress(b) if b[:2]==b'\x1f\x8b' else b)
def listed(i,v): return get(f'https://api.nuget.org/v3/registration5-gz-semver2/{i}/{v}.json')['listed']
def one(p):
    n,v=p; i=n.lower()
    vs=get(f'https://api.nuget.org/v3-flatcontainer/{i}/index.json')['versions']
    if v not in vs: return f'{n} {v} NOT ON NUGET'
    top=next(x for x in reversed([x for x in vs if '-' not in x]) if listed(i,x))
    return f'{n} {v} listed={listed(i,v)} highest listed stable={top}'
pins=re.findall(r'Include="([^"]+)" Version="([^"]+)"',open('Directory.Packages.props',encoding='utf-8').read())
with ThreadPoolExecutor(8) as x: print('\n'.join(x.map(one,pins)))
print(len(pins),'pins')
```

8. **`handoff-lint`.** `same at` for each of the 12 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-11.md --base a799c4777ed6d83f073ea29e27597444ff76a8af --against HEAD
docs/handoffs/box-1-pass-11.md at a799c47, against docs/handoffs/template.md at a799c47
docs/handoffs/box-1-pass-11.md:108: note: same at d31826c: src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
docs/handoffs/box-1-pass-11.md:109: note: same at d31826c: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-1-pass-11.md:110: note: same at d31826c: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-1-pass-11.md:111: note: same at d31826c: src/CritterCabs.Fleet/Features/CabShift/Driver.cs
docs/handoffs/box-1-pass-11.md:112: note: same at d31826c: src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
docs/handoffs/box-1-pass-11.md:113: note: same at d31826c: src/CritterCabs.Fleet/Features/CabShift/Zones.cs
docs/handoffs/box-1-pass-11.md:114: note: same at d31826c: tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
docs/handoffs/box-1-pass-11.md:115: note: same at d31826c: tests/CritterCabs.Fleet.Specs/FleetHost.cs
docs/handoffs/box-1-pass-11.md:116: note: same at d31826c: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-1-pass-11.md:117: note: same at d31826c: tests/CritterCabs.Fleet.Specs/Known.cs
docs/handoffs/box-1-pass-11.md:118: note: same at d31826c: tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
docs/handoffs/box-1-pass-11.md:119: note: same at d31826c: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
No findings.
$ echo $?
0
```

9. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

10. **The CI workflow.** It passed at `d31826c`, the last commit pushed before this Summary: [run 51463380871](https://github.com/erikshafer/CritterCabs/actions/runs/51463380871).

```text
$ gh pr checks 30
build-and-specs	pass	54s	https://github.com/erikshafer/CritterCabs/actions/runs/51463380871/job/159034108668
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body while check 7 ran, before check 8 and the review, so that CI ran in the meantime.
2. A copy of the repo in a temporary folder, outside the repo, was built and run twice more during the review: once with a test that posts bodies with a field left out, and once to print the endpoint's generated code. Nothing from it is in the repo.
3. The handoff doesn't say how to make the edits in the four files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once. The NuGet check is a throwaway Python script too.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 10 to 15.
- **Compute:** As projected, with one more build, one more PostgreSQL container and one more short run, for the review.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The eleven skills took the largest part of it.
- **The record:** Five new files, eleven edited ones and this report, as projected, in four commits, with one pull request.
- **Scope:** The 17 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
