# Box 1 · pass 10 — chapter 1, declared

*Drafted 2026-12-23 in a cloud thread, after chapter 1's model merged and Erik's pick of the same day to declare the chapter before any slice is built, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-10-chapter-1-declared`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Declare chapter 1 in code, with its 42 specs pending. The board file becomes C# through the import. Beside it go two projects, the seven files of pending specs, one test that keeps the specs and the model on the same names, and the CI workflow the charter asks for. No slice does anything yet. This pass is mechanical: every word is given or written by a command below, and every command and check was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-1-pass-10-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then place the files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Make the folders with the first command, then place each file with the second, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
mkdir -p src/CritterCabs.Fleet tests/CritterCabs.Fleet.Specs .github/workflows
```

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-10.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/CritterCabs.Fleet.csproj` | New: Fleet, a library that references Marten |
| B | `CritterCabs.slnx` | Both projects added |
| C | `tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj` | New: the specs project |
| D | `tests/CritterCabs.Fleet.Specs/EventModelAudit.cs` | New: the audit, and the name of the Event Model |
| E | `tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs` | New: 2 pending specs |
| F | `tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs` | New: 2 pending specs |
| G | `tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs` | New: 5 pending specs |
| H | `tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs` | New: 14 pending specs |
| I | `tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs` | New: 9 pending specs |
| J | `tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs` | New: 3 pending specs |
| K | `tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs` | New: 7 pending specs |
| L | `.github/workflows/ci.yml` | New: the CI workflow |

**Then run the import,** once. The first command installs critterstack in a temporary folder, outside the repo. The second writes ten files under `src/CritterCabs.Fleet/Features/CabShift/`, and its last line is `Model 'Fleet': 7 slice(s), 42 bound specification(s).` One line to check is expected, `inferred: TerminalInstalled is on the same stream as CabCommissioned`. That guess is right.

```sh
dotnet tool install critterstack --version 1.0.0 --tool-path /tmp/critterstack-1.0.0
```

```sh
/tmp/critterstack-1.0.0/critterstack import-event-model docs/event-model/chapter-1.json --model Fleet --namespace CritterCabs.Fleet --aggregate StartShift=Cab InstallTerminal=Cab --starts-stream CommissionCab=Cab OnboardDriver=Driver --out src/CritterCabs.Fleet
```

**Then add the ten outcomes the import drops.** The first command takes out Windows line endings, if there are any. The second gives each of the ten specs that expect nothing to be recorded its outcome, `NothingEmitted()`, straight after the act. Run each once, then commit the ten files.

```sh
sed -i 's/\r$//' src/CritterCabs.Fleet/Features/CabShift/*.cs
sed -i '/Note = ".*records nothing/,/Act = /{
/Act = /a\
                Outcomes =\
                [\
                    SpecificationOutcomeDescriptor.NothingEmitted(),\
                ],
}' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

**Then edit five files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. If that day is 2026-12-23, the ledger's `2026-12-23 to DATE` is just `2026-12-23`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `AGENTS.md` | The first three lines go straight above the row for `scripts/`, in the table under "Where things are" |
| `Directory.Packages.props` | The next line goes straight above the one for Bobcat.TUnit |
| `README.md` | "Where it stands" is replaced, and the three rows go straight above the row for `docs/state.md`, in the table under "Where things are" |
| `docs/event-model/README.md` | Two lines are replaced: the one after the import command, and the finding |
| `docs/state.md` | The line under "Box" and good state 4 are replaced, the ledger gains a row, one open item is replaced, and the seven slices go from Modelled to Declared |

```diff
+| `src/` | The services, one project each |
+| `tests/` | Their specs, one project for each service |
+| `.github/workflows/` | CI, one workflow |
+    <PackageVersion Include="Bobcat.Generators" Version="1.5.2" />
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices, and declaring it in code is next. There is no product code yet. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code, with its 42 specs pending. Building the first slice, Start a shift, is next. [The state page](docs/state.md) says where it stands today.
+| [`src`](src) | The services, one project each: for now Fleet, which holds chapter 1's commands, events and view, and its Event Model as C# |
+| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them, and needs no Docker yet |
+| [`.github/workflows`](.github/workflows) | CI: one workflow, which builds the solution and runs the specs on each pull request |
-It was tried on 2026-12-23 with critterstack 1.0.0. It gave seven slices and 42 specs, and the C# compiled against Marten 10.6.0. It printed one line to check, `inferred: TerminalInstalled is on the same stream as CabCommissioned`, and that guess is right. The generated C# is not in the repo yet.
+It was tried on 2026-12-23 with critterstack 1.0.0. It gave seven slices and 42 specs, and the C# compiled against Marten 10.6.0. It printed one line to check, `inferred: TerminalInstalled is on the same stream as CabCommissioned`, and that guess is right. The C# is in `src/CritterCabs.Fleet/Features/CabShift/` since box 1's pass 10, and is edited by hand from then on.
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Ten specs are like this. Each says so in its note, and the outcome is added by hand when the slice is declared.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Ten specs are like this. Each says so in its note, and pass 10 added the outcome to each.
-Box 1: seven sessions, three spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, four spent. Deliverable: chapter 1's first slice built, with its specs green.
-4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending. Modelled 2026-12-23, in seven slices. Declaring it is next.
+4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending. Modelled 2026-12-23 and declared DATE, in seven slices with 42 specs.
+| 1 | 4 | 2026-12-23 to DATE | Chapter 1 modelled, and declared in code with its specs pending: good state 4 |
-| A check that the spec names on the canvas match the code, which CritterCards' last retrospective found missing | The first snapshot of the canvas is in the repo |
+| A check that the spec names on the canvas match the board file. The audit in Fleet's specs compares the model with the code, and nothing compares the canvas with either | Chapter 2's board file is written |
-| 1, a cab's shift | Commission a cab | Modelled |
-| 1, a cab's shift | Onboard a driver | Modelled |
-| 1, a cab's shift | Install a terminal | Modelled |
-| 1, a cab's shift | Start a shift | Modelled |
-| 1, a cab's shift | Enter a zone | Modelled |
-| 1, a cab's shift | See the cabs on shift | Modelled |
-| 1, a cab's shift | End a shift | Modelled |
+| 1, a cab's shift | Commission a cab | Declared |
+| 1, a cab's shift | Onboard a driver | Declared |
+| 1, a cab's shift | Install a terminal | Declared |
+| 1, a cab's shift | Start a shift | Declared |
+| 1, a cab's shift | Enter a zone | Declared |
+| 1, a cab's shift | See the cabs on shift | Declared |
+| 1, a cab's shift | End a shift | Declared |
```

**Then run the skill.** Once checks 1 to 7 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 8.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 28 paths, and nothing else:

```text
.github/workflows/ci.yml
AGENTS.md
CritterCabs.slnx
Directory.Packages.props
README.md
docs/event-model/README.md
docs/handoffs/box-1-pass-10-report.md
docs/state.md
src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
src/CritterCabs.Fleet/Features/CabShift/Driver.cs
src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

2. `sha256sum` over the 22 files below prints exactly these hashes. The first 12 are the appendices, and the last 10 are what the import and the two commands after it leave. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or that the import wrote something else; it is a stop, not a fix by hand.

```text
03922f85f6a3733a7676d57ca49c9351831c7c10f52d01578a3f97a2ce918ae5  src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
d0a6b89caaafa0b046a1e3d57b8f15033b88ee59d4d234fef50a1428be7fc472  CritterCabs.slnx
a8ddfcfa470f25a88201b5daa2e69a90ff8664f3b8e8942336a9e4099bec1b02  tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
c849c6d3f98f0eea21e1a7e0aa84a45fd2e682bfafb286daf952088cfa4c9056  tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
5ed019a9d635f21ae38e8a45baf3d00950ee2ca9bddb6390f20f1047259705b2  tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
4787c584a1c0d62f69a99d4b11e0363d1170f5a9f35a3f63be2ae5c62eb43c00  tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
023b6a95a4bd8306f8583443b71959e52e474e0345d9e80f57ab328b0d54bea3  tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
71e57842c2e4584ab2ba68008f1b2c003c2af9ee30b076c3c38f0ea4a5bc58ba  tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
791b7375d04fad07ca0f752ceb50b32fd46b0918dc8b5ced93969301d788998f  tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
ab745b5b5a153daab16588b2b1f3043e66b7fd32ff3cf71cc9af8fc7315b86c5  tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
554694838ab20708d1847107a446b23b117ebdd5f0bb08274e8bab3e597706d0  tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
20def645fbed45ab57a1b7709221c51655e9dd908e06a7db4d9bcf85ee6b38df  .github/workflows/ci.yml
9e1a9f48bb5ee233bbdc5b23bb0ac11458dbd17498d4e37fadbae298c6426081  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
93aaa748034b372e6a35f2c49265480aed8252cf10b02ad2745d083e02f0a996  src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
a2c5a4507b2d34f7a17775ebb327aa46d254fac72d2cbb48035005bf7b35da35  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
190e12b6645fa423023b02ab98535a168313a761a2d376234c06ea6f275e7308  src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
a8b5efa69f9081529a73be3880f78fa13c298489f36473820a40b06eb91d2aa8  src/CritterCabs.Fleet/Features/CabShift/Driver.cs
e1da669a463fae13f179ffa760c3cbf91852223113804b26116d337485314b92  src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
5b335b4ba74e096af18a430b9c3f53aef698e3c86e417c9c04997e9dfe8ceaf6  src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
d8813ba07ccbaaca5cca3566beb6c000f95c5d81dfdf2c82a7cf8521d3dce492  src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
b024bb8cee8bf7b2ed4418d2b431a21908dfe89d6d41db303381abe73e89caea  src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
2b689222034f9e328805c1b8bd25c653560f70ffdb6b291ad213676608ba8dac  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- AGENTS.md Directory.Packages.props README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 43`, `failed: 0`, `succeeded: 1` and `skipped: 42`. The one that succeeds is the audit. Run it with its output sent to a file outside the repo. The report gives the summary, one spec's output in full, and what `grep -c 'acceptance spec, not yet passing: System.NotImplementedException' <that file>` prints, which is `42`.
6. Every spec in the model has an outcome. `grep -c 'LinksToSpecification' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs` and `grep -c 'Outcomes =' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs` both print `42`, and `grep -c 'NothingEmitted()' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs` prints `10`.
7. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
8. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-10.md --base BASE --against HEAD` exits 0. A line for each of the 22 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
9. `git status --porcelain` prints nothing.
10. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
11. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
12. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the first product code of this repo for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the edits or what the import writes, and do not make a spec pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: good state 4 on `docs/state.md`, chapter 1 modelled and declared. Good state 5, the first slice built, gets a handoff of its own.
- Decided before this pass: the import is tried on chapter 1, the specs are written by hand on TUnit, and a workflow comes with the first specs, all under "The charter" in `docs/rulings/box-1.md`; and the model itself, under "Modelling chapter 1" there. The entries under "Proposed in the handoff that declares chapter 1" are ruled by this freeze.
- **What a pending spec is here.** An acceptance spec: it runs, throws, and is reported as skipped, so the build stays green. Its Given, When and Then are comments, which Bobcat reads and prints as steps. They were written from the board file by a throwaway script, so that each says what the board says. The ids are cut to their last digits, so terminal `e12` is the one whose id ends in `e12`. The slice's own handoff turns them into real steps.
- **What the audit is for.** Bobcat matches a spec to the model by its name and slice. If they drift apart, nothing says so by itself. The audit compares both sides and fails, with a list, when a name or a slice differs. It doesn't compare the values.
- **The ten outcomes.** The model's file was checked against the board file before the freeze: 42 specs, of which 10 have an empty Then, and the same 10 came out of the import with no outcome and no warning. It is the finding in `docs/event-model/README.md`, and is not filed.
- **One act is a message on purpose.** In "Ignores a second shift that got past the check", the model's act is `MessageReceived`, where every other command's is an HTTP request. That spec sends its message to the cab itself. The board file leaves the command's `linkedId` out so that the import writes it this way.
- Not in this pass: any handler, endpoint, actor, projection or host; a database or Docker; Dispatch and the gRPC contracts; moving a pin; the canvas; and the choice of how a cab's specs are hosted, which is the first slice's. The `[After(Test)]` hook from spike 3 also waits for the first real steps.
- Checked before the freeze, in a cloud container on 2026-12-23, with SDK 11.0.101: this handoff was carried out as written, on Linux. The build gave no warnings, and the run gave 1 passed and 42 skipped, in about 2 seconds. With one spec renamed and one class bound to the wrong slice, the audit failed and named both. Without Bobcat.Generators the audit fails too, since no spec is then bound to a slice. The import was not tried on Windows, and the workflow has not run.
- Checked on NuGet on 2026-12-23: Bobcat.Generators 1.5.2 and critterstack 1.0.0 are the newest, and are listed. Three groups of pins are behind, and stay: WolverineFx is at 7.4.1 with 7.4.2 out that day, Marten and Marten.PgVector are at 10.6.0 with 10.7.0 out that day, and TUnit is at 1.95.9 with 1.95.10 out. Every other pin is the newest. On GitHub, `actions/checkout` v7 and `actions/setup-dotnet` v6 are the newest major versions.
- If spike 6's pull request merges first, `Directory.Packages.props` also has a line for Grpc.Tools. It changes nothing here.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 21:21 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No handler, no endpoint, no `Program.cs`, no second service, no pin but Bobcat.Generators, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Event Modeling or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- critterstack runs from its temporary folder. If another version is on Erik's PC, leave it as it is.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the import says anything but 7 slices and 42 specs, or if a hash differs, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.

---

## Appendix A — `src/CritterCabs.Fleet/CritterCabs.Fleet.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Marten" />
  </ItemGroup>

</Project>
````

---

## Appendix B — `CritterCabs.slnx`

````xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj" />
  </Folder>
</Solution>
````

---

## Appendix C — `tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
    <PackageReference Include="Bobcat.TUnit" />
    <PackageReference Include="TUnit" />
    <PackageReference Include="WolverineFx.Bobcat" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
  </ItemGroup>

</Project>
````

---

## Appendix D — `tests/CritterCabs.Fleet.Specs/EventModelAudit.cs`

````csharp
using Bobcat;
using CritterCabs.Fleet.CabShift;
using JasperFx.Events.EventModeling;

[assembly: EventModelName("Fleet")]

namespace CritterCabs.Fleet.Specs;

public class EventModelAudit
{
    // Fails when a spec here is not in the model, when the model has a spec that is not here, or when the two put a spec
    // on different slices
    [Test]
    public async Task The_model_and_the_specs_name_the_same_specs()
    {
        var model = new EventModelBuilder();
        new CabShiftModel().Configure(model);

        var audit = SpecIdentityAudit.Compare(model.Build("Fleet"), typeof(EventModelAudit).Assembly);

        await Assert.That(audit.Drifted).IsFalse().Because(audit.Report());
    }
}
````

---

## Appendix E — `tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Commission a cab. The office commissions one of the company's cabs.
[BobcatFeature("CommissionCab"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CommissionCab), Chapter = "Cab shift")]
public class CommissionCabSpecs
{
    [Test]
    public void commissions_a_cab()
    {
        // Given nothing
        // When CommissionCab: cab 12, sent Jan 1, 09:00
        // Then CabCommissioned: cab 12, Jan 1, 09:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_number_that_is_in_use()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // When CommissionCab: cab 12, sent Jan 1, 09:00
        // Then it is refused: "There is already a cab 12"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix F — `tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Onboard a driver. The office onboards a driver, by number and with no name.
[BobcatFeature("OnboardDriver"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(OnboardDriver), Chapter = "Cab shift")]
public class OnboardDriverSpecs
{
    [Test]
    public void onboards_a_driver()
    {
        // Given nothing
        // When OnboardDriver: driver 4, sent Jan 1, 09:00
        // Then DriverOnboarded: driver 4, Jan 1, 09:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_number_that_is_in_use()
    {
        // Given DriverOnboarded: driver 4, Jan 1, 09:00
        // When OnboardDriver: driver 4, sent Jan 1, 09:00
        // Then it is refused: "There is already a driver 4"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix G — `tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Install a terminal. The office installs a cab's terminal, so that no other cab can use it.
[BobcatFeature("InstallTerminal"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(InstallTerminal), Chapter = "Cab shift")]
public class InstallTerminalSpecs
{
    [Test]
    public void installs_a_cab_s_terminal()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // When InstallTerminal: cab 12, terminal e12, sent Jan 1, 09:05
        // Then TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void replaces_a_cab_s_terminal()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e13, sent Jan 1, 09:05
        // Then TerminalInstalled: cab 12, terminal e13, Jan 1, 09:05
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_belongs_to_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e7, sent Jan 1, 09:05
        // Then it is refused: "This terminal is installed in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e12, sent Jan 1, 09:05
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When InstallTerminal: cab 99, terminal e12, sent Jan 1, 09:05
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix H — `tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Start a shift. A driver takes a cab out.
[BobcatFeature("StartShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StartShift), Chapter = "Cab shift")]
public class StartShiftSpecs
{
    [Test]
    public void starts_a_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void starts_the_next_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When StartShift: cab 12, shift 2, driver 4, terminal e12, Harbour, sent Jan 5, 06:00
        // Then ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_second_shift_while_one_is_open()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 2, driver 9, terminal e12, Harbour, sent Jan 4, 07:00
        // Then it is refused: "Cab 12 is already on shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_driver_who_is_on_shift_in_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // And ShiftStarted: cab 7, shift 3, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 07:00
        // Then it is refused: "Driver 4 is on shift in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_belongs_to_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // When StartShift: cab 12, shift 1, driver 4, terminal e7, Harbour, sent Jan 4, 06:00
        // Then it is refused: "This terminal is installed in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_was_replaced()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And TerminalInstalled: cab 12, terminal e13, Jan 1, 09:10
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such terminal"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e99, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such terminal"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 99, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_driver_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When StartShift: cab 12, shift 1, driver 99, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such driver"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_zone_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Moon, sent Jan 4, 06:00
        // Then it is refused: "There is no zone called Moon"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_second_shift_that_got_past_the_check()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift at the cab itself, past the check: cab 12, shift 2, driver 9, terminal e12, Harbour, sent Jan 4, 07:00
        // Then the cab handles it, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_not_start_an_ended_shift_again()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_time_too_far_ahead()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And Fleet's clock says Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 09:00
        // Then it is refused: "The sent time is more than 5 minutes ahead"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix I — `tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Enter a zone. The cab says which zone it has driven into.
[BobcatFeature("EnterZone"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(EnterZone), Chapter = "Cab shift")]
public class EnterZoneSpecs
{
    [Test]
    public void records_a_new_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_an_older_position()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Harbour, Jan 4, 06:30
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_position_after_the_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When EnterZone: cab 12, shift 1, Station, sent Jan 4, 18:05
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_position_from_an_earlier_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // And ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        // When EnterZone: cab 12, shift 1, Station, sent Jan 5, 06:10
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When EnterZone: cab 99, shift 1, Station, sent Jan 4, 06:20
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_zone_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 1, Moon, sent Jan 4, 06:20
        // Then it is refused: "There is no zone called Moon"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_shift_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 2, Station, sent Jan 4, 06:20
        // Then it is refused: "Cab 12 has no such shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_time_too_far_ahead()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And Fleet's clock says Jan 4, 06:20
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 09:20
        // Then it is refused: "The sent time is more than 5 minutes ahead"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix J — `tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// See the cabs on shift. The office sees every cab at work now.
[BobcatFeature("CabOnShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CabOnShift), Chapter = "Cab shift")]
public class CabOnShiftSpecs
{
    [Test]
    public void lists_each_cab_on_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Station, Jan 4, 06:00
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00
        // And CabOnShift: cab 7, shift 3, driver 9, Station, since Jan 4, 06:00
        // And no other row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_the_newest_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        // Then CabOnShift: cab 12, shift 1, driver 4, Old Town, since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_whose_shift_ended()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // Then CabOnShift has no row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix K — `tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// End a shift. The driver brings the cab back.
[BobcatFeature("EndShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(EndShift), Chapter = "Cab shift")]
public class EndShiftSpecs
{
    [Test]
    public void ends_the_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void lets_the_office_end_a_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // And the office sends it, with the shift id from CabOnShift
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ends_a_shift_whose_last_position_has_a_later_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Station, Jan 4, 18:03
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_shift_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 2, sent Jan 4, 18:00
        // Then it is refused: "Cab 12 has no such shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_the_next_shift_alone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // And ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then the cab handles it, nothing is recorded, and shift 2 goes on
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When EndShift: cab 99, shift 1, sent Jan 4, 18:00
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
````

---

## Appendix L — `.github/workflows/ci.yml`

````yaml
name: CI

on:
  pull_request:
  push:
    branches: [main]

permissions:
  contents: read

jobs:
  build-and-specs:
    runs-on: ubuntu-latest
    env:
      DOTNET_NOLOGO: "1"
      DOTNET_CLI_TELEMETRY_OPTOUT: "1"
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          global-json-file: global.json
      - name: Build
        run: dotnet build CritterCabs.slnx
      - name: Specs
        run: dotnet test --no-build --solution CritterCabs.slnx
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-10-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 10 — report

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
