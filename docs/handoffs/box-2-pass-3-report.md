# Box 2 · pass 3 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A, B and C with the handoff's command in Git Bash.
3. Run the two imports, compare what they print with the handoff's lines, and run the two commands that put back what the import loses.
4. Write the 18 files of pending specs with the handoff's script, and apply its patch to the six files.
5. Check all 48 hashes, then commit.
6. Make the edits in the three files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
7. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
8. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
9. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
10. Review the placed code with the JasperFx AI skills on Event Modeling, its import and Bobcat specs, and log each run.
11. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 15 minutes. Box 2's pass 2, the last like pass, took about 3 minutes from the plan's commit to its report. This one has more files, two imports and a script.
- **Compute:** One tool install, two imports, one restore and build, one spec run with one PostgreSQL container, two runs of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 43 new files, this report among them, and 9 edited ones, in about four commits on one branch, with one pull request.
- **Scope:** The 52 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11`, `2` and `3`.
- The plan and the projected spend were committed first, as `5d7dbe9`.
- Appendices A, B and C were placed with the handoff's command in Git Bash.
- critterstack 1.0.0 was already in `/tmp/critterstack-1.0.0`, from box 1's pass 10. The handoff's install command said `Tool 'critterstack' (version '1.0.0') is already installed.` and exited 0.
- The first import gave 9 slices and 60 specs, in 11 files, with the two `inferred:` lines. The second gave 9 slices and 74 specs, in 10 files, with the four `[type-declared-elsewhere]` and the seven `[slice-removed-on-board]` warnings. The seven were not followed.
- The two `sed` commands, the script and the patch were taken out of the handoff and run once each. Each exited 0 and printed nothing.
- All 48 hashes matched the first time. The 48 files were committed as `34e7552`.
- The three files were edited, with 2026-12-24 as the day, and committed as `b57d6d7`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Four JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch, the edits and what the imports and the script wrote stand as frozen. Nothing was reworded, reordered or improved, and no pending spec was made to pass. No line of the code or the edits looked wrong enough to report as a deviation.

## Context

Nothing in it turned out not to be true.

**This handoff on Windows,** which it calls not tried, works as written: the script from `/tmp`, the patch piped into `git apply`, and Fleet's import beside chapter 1's code. The suite ran once on Erik's PC and took 8.1 seconds.

### What the skills found

None changed a file. The first two are for the slices to come.

- **The seven gRPC crossings are declared as message handlers.** The import wrote `TriggeredBy("Fleet, by gRPC", TriggerKind.MessageHandler)` for four slices in Dispatch, and the same with Dispatch's name for three in Fleet. JasperFx.Events 3.38.1 has `TriggerKind.Grpc`. The import skill lists a slice's trigger as one of the import's guesses to check. The handoff for the first gRPC slice could rule on it.
- **Strict mode fails every pending spec.** They are acceptance specs that throw, so with `BOBCAT_LIFECYCLE=strict` set, all 152 would count as failures. Nothing in the repo sets it. The skill keeps `Pending` for a stub that can't run, but describes it on xUnit's `[BobcatSpec]` only, and these specs are on TUnit.
- **The streams are as the skill would have them.** `RequestRide` starts the ride's stream and the rest of Dispatch's commands work on it. Fleet's work on the cab's.
- **The names of the specs are left as the import and the board have them,** which the skill asks for until a slice is green.
- **The skills describe older versions,** Bobcat 1.0.0 and WolverineFx 6.56.0, where the repo is on 1.5.2 and 7.4.2, and they call the tool `bobcat` and not `critterstack`. They write specs with Wolverine's `write-specs`, as xUnit. This pass's script did that work for TUnit, as the handoff says.

### On JasperFx products

- **One new finding on the import, drafted and not posted.** When each chapter has its own board file, importing the second into the same project warns that the first one's slices are not on the board, and gives a fix that deletes them. The handoff expected the seven warnings, but doesn't list them among its findings. A repro with two boards of one slice each shows it on critterstack 1.0.0. With both slices in one file, imported one at a time with `--chapter`, there is no warning. A search of JasperFx's issues for it found none. The draft, with its repro, was handed to Erik in the thread.
- The findings that the handoff names were not looked at again.

## Constraints

- Only the 52 paths of check 1 were touched. No pin moved, and the board files, the canvas, the glossary, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- critterstack and the script ran from their temporary folders. There is no other critterstack among Erik's global tools.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 19:10:13 | `handoff-lint` | This handoff at `650cba9`, and the 48 files at `b57d6d7` | Nothing | No findings, exit 0 |
| 19:10:45 | `critterstack-sdd-event-model-import` | Both `CabRideModel.cs` files and the stubs beside them | Nothing | The triggers of the seven gRPC slices. The streams are right |
| 19:10:45 | `critterstack-sdd-specs-from-model` | The specs of `RequestRide` and `TerminalScreen`, and the slice bindings of chapter 2's 18 classes | Nothing | Nothing more. Names stay until a slice is green |
| 19:10:45 | `critterstack-sdd-bobcat-authoring` | The same specs, and both `EventModelAudit.cs` files | Nothing | What strict mode does to pending specs |
| 19:10:45 | `critterstack-sdd-code-from-specs` | The declared slices, against their specs | Nothing | Nothing. It is for building a slice |

Four more JasperFx skills name Event Modeling or Bobcat in their descriptions or tags and were not used. `critterstack-arch-modular-monolith` is on modules in one service, `stoat-coordination-plan-authoring` is on plans for agents, and `wolverine-integrations-critterwatch-cli` and `wolverine-integrations-critterwatch-lifecycle-diagnostics` read from a running CritterWatch.

## Summary

Chapter 2, a ride, is declared in code: 18 slices in Dispatch and Fleet, with their 134 specs pending, and chapter 1's eight new specs beside them. All 48 hashes match, the build has no warnings, the 46 tests from before and Dispatch's new audit pass, and no check stopped the pass. The handoff worked on Windows as written.

The review found one thing for later: the seven slices that cross by gRPC are declared as message handlers, though JasperFx has a trigger kind for gRPC. One new finding on JasperFx's import is drafted and not posted.

### Verified

`BASE` is `650cba96b73db91f74df40c2a7a0bb944ce398d7`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `b57d6d7`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
$ grep -c 'Include="Bobcat[^"]*" Version="1.5.2"' Directory.Packages.props
3
```

1. **The paths.** The 52 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only BASE...HEAD
CritterCabs.slnx
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-3-report.md
docs/state.md
src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
src/CritterCabs.Dispatch/Features/CabRide/LapseOffer.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
```

2. **The hashes.** All 48 are the handoff's. `diff --strip-trailing-cr` against them printed nothing, once the `*` that Git Bash prints was taken out.

```text
$ sha256sum <the 48 files>
03922f85f6a3733a7676d57ca49c9351831c7c10f52d01578a3f97a2ce918ae5 *src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
773bd34f1540de3d33c2b857f3accdcc179d5129c7d4d97dfbd0071ab55c2316 *tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
e33ca1d5219c6ef34533aacca505450baf5c75ce3eaf4063f6ca6af9d18fe9b7 *tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs
2c9f7561c2c9337b9e72815aa1812b488b72f1d82254cbc906925a1e21ef0734 *src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
b57bffa3b1e1eb3337fde7976f8274f2b67a889e5bc08ff72976dbaff17c20aa *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
fa4782a4c4e1d2bffca2c79cb4722f74c47408e24c34f250acdbc53b43540ed3 *src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
3d46e03460b72bf22284b0f3438e83a41a807ddaeec0b3b6f1fe6034795f0400 *src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
aa58c0aaee37862e5afb197cbea7979f6f4a1e88b68f8a069cfe2416c7bffd46 *src/CritterCabs.Dispatch/Features/CabRide/LapseOffer.cs
b7ee08e1382f89690225412459e3ff7513c6c0cad04894b01939aa7bc914a616 *src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
9242f843e32b2ed71097196c410f46154487b6d00c49e75f87a06d4e7e36c190 *src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
e80aaf0252dff2a095d00bc942a107342ffce932bec7b5b96785fa83747b6362 *src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
757efae7d17a8a4289dc6fba6f148c4c60f8f746bb6bcb0ff42cb7d58e61d006 *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
51760ab1bba67ee4a950cb401052df7b7fbf0b507e9104b9c537ef2612b32040 *src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
d811c73e8116d8796ae1fd0710b9f420119ac1fea36d3d783b0a58ce69be91a3 *src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
6c310dd9266616e2de4cba816502dd273eb233cc5e5626ca954882b0c1b42bb8 *src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
f06ed8eca784ba852882f6095caadca5f77e0baf0bb7d8bdc83524d4088274bc *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
798aee067c0035a40d389768bb1561fba23849d4cabcfb3e08caf418ad7eb815 *src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
6e21b64b8cf86c39bc964c39184cd8cd9fa7038b903ff0b9af439260d67d09a0 *src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
c179e3cf074f787466e5a67d359fdc54e70fac631935b974388100ac9084f3ff *src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
ccab05a46d399ba77ae186ff7a95dda1787665ca95ceeb588e35ac9129a66b95 *src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
7d5bd4e0e702758b6fede9d7c677e5b43419d47bd9568bb2673cedf999e53f9d *src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
a0cfbc4a4a1403716e6f3b176171b0494aec3ee98101f14bb19e367e2cd7cf4a *src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
b41e58cf7a2c30faa1332b01b6492e06d3659a82c3401faf2b41fc05e8028402 *src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
931cb7a1753348c5152af4c996ad304e4f04343965833566ab7033c0b70195f0 *src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
fd722eb6b64181672d3bd40e1134210efc529d665ac4ec074b0cfdde3bd934df *tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
797ed7ca1508fa1d3ddd01f423f9a5e0cb2d13aa0b3be5df2baa6236bd585567 *tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
f6935091315c682be1e41215efd207ddc44180c9b1632911e7ebc559552cd420 *tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
d2f6c613c5b8bcda327308c9a93823c1a409c8542889e5c2288c8a8e252afc20 *tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
bcaa773bf2d78db0c57ffc1fbe0452f4c62f097fdb5d9696ef5e43c34082ac40 *tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
35125b45783c3e0a531c2b67e9964f742bf18e9fc3117b9fd7b2d03a10fa04bd *tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
d3271df86f5c277277ba075737214d0b3ac76cee2a01dd61b97bbb02ee8757be *tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
1c54080c6d764f8dae7d976c4857ba1d086db8923553bfaac87fa5d6cb78256f *tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
554fc70994da8f8735434c710d8c82f21021cb442e382f44cfdb9f9469b0d85b *tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
4e2f2412b16c0b3950f08e1e5670596311b27eacf66a6d65b65cb57240c2cabc *tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
a5936012bdd0d8ba2ecc04f832cb932f94d49b3c094003eeb4838ad5ae0339f6 *tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
974200c285b19033a3dd91f0d01be62f1ed031e6ce92cc934dca173d9f01dafe *tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
a7fa4edf5b93a9b3298f12f63ee46fddde093dfd9adfc8535c15ae2b595c5a19 *tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
f2e8d1e2de4c2ec4e9e2c7f9319db24e1f47dee2a5e8e49f1cd3b0812375dc93 *tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
95e85283d8ac7dd3ef57e4c735e350d0717fb3fcf11bc731baa52d47b68ec658 *tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
1951911de2c81a813fab32421ab9600daccc0fbdcaaafd39feaacf6cba7378c2 *tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
6f5caf0ab071d31542f2d8047edc5605e8c8117043e852efc6525ac9b6391b57 *tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
edbec36c11e870065545cccb736abbb117adacd21b98180d48a3bf065cf9a5fd *tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
ae0c2d64c1e75c1ede7f3af2e0ef31e099c40a7f04c8a510cedaf2e8f6948d93 *CritterCabs.slnx
54b8602f2318f6d7f926e659c1905ddd60f7e6a65f5b91afd1b0c620e6b7596e *src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
f0ea134144a1e8ab0bbbb8d90ae5a4e4b7b0f7a062bd2bd43afbb1a75c751430 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
344f056157d626188e1163bc6fa4fb8d7e966ed53572f2d960d46fa621a28ed6 *tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
f2e79aaf3c82cdb3ddccd1f92536ae37b12b0a15ae282204b59dc45fc6c70885 *tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
f65dd7432c49960aed393a4f62a6f113df754f7de9b095fa89dbece5a2d94adc *tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
```

3. **The edits.** The handoff's lines with 2026-12-24 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 10 in code are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and not yet declared. Box 2 finishes chapter 1 and declares the ride. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. So far it is one service, Fleet, reached over HTTP, and no ride can be asked for yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 18 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. So far one service runs, Fleet, reached over HTTP. The other, Dispatch, is only declared, so no ride can be asked for yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
-critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out <folder>
-critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out <folder>
+critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out src/CritterCabs.Dispatch
+critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out src/CritterCabs.Fleet
-Both were tried on 2026-12-24 with critterstack 1.0.0. They gave nine slices and 60 specs, and nine slices and 74. The C# of each compiled against Marten 10.7.0. The first prints two lines to check, that `OfferTurnedDown` and `OfferLapsed` are on the ride's stream, and both guesses are right.
+Both were tried on 2026-12-24 with critterstack 1.0.0. They gave nine slices and 60 specs, and nine slices and 74. The C# of each compiled against Marten 10.7.0. The first prints two lines to check, that `OfferTurnedDown` and `OfferLapsed` are on the ride's stream, and both guesses are right. The C# is in the repo since box 2's pass 3, and is edited by hand from then on.
-- Fleet's import writes `Cab.cs`, `ShiftStarted.cs`, `ZoneEntered.cs` and `ShiftEnded.cs` again, since its specs start from chapter 1's events. The ones in `Features/CabShift` stay, and these four go.
-- Chapter 1's eight new specs go into its C# by hand, with the view's two new fields. An import of the changed file guesses that End a shift works on two streams that don't exist, `Offer` and `Ride`.
+- Fleet's import needs `Cab`, `ShiftStarted`, `ZoneEntered` and `ShiftEnded`, since its specs start from chapter 1's events. With `src/CritterCabs.Fleet` as `--out` it finds the ones in `Features/CabShift`, uses them and says so. With an empty folder it writes them again.
+- **What the import loses,** and pass 3 put back: the 39 outcomes of this chapter's specs that expect nothing to be recorded, the mark of 11 events' own id as their identity, the stream of `CabCommissioned` in 78 Givens, and the empty address in "Refuses a ride with no address".
+- Chapter 1's eight new specs went into its C# by hand, with the view's two new fields. An import of the changed file into the same folder leaves the eight out without a word. It also guesses that End a shift works on two streams that don't exist, `Offer` and `Ride`.
-Box 2: seven sessions, two spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, three spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-3. The ride modelled on the canvas and declared in code, with its specs pending. It comes before the next two, since it says when a cab is free and what an end does during a ride.
+3. The ride modelled on the canvas and declared in code, with its specs pending. Met on 2026-12-24, with 18 slices and 134 specs. It comes before the next two, since it says when a cab is free and what an end does during a ride.
+| 2 | 3 | 2026-12-24 | The ride modelled in 18 slices, and declared in code with its 134 specs pending |
-| Chapter 1's eight new specs, and the status and the ride id in its view of cabs on shift. They are in the board file and not in the C#, so See the cabs on shift and End a shift are declared without them | The handoff that declares the ride |
-| 2, a ride | Request a ride, in Dispatch | Modelled |
-| 2, a ride | Find a free cab, in Fleet | Modelled |
-| 2, a ride | Offer the ride to a cab, in Dispatch | Modelled |
-| 2, a ride | Put the offer to the cab, in Fleet | Modelled |
-| 2, a ride | See the terminal, in Fleet | Modelled |
-| 2, a ride | Accept an offer, in Fleet | Modelled |
-| 2, a ride | Assign the ride, in Dispatch | Modelled |
-| 2, a ride | Confirm the ride to the cab, in Fleet | Modelled |
-| 2, a ride | Decline an offer, in Fleet | Modelled |
-| 2, a ride | Take a cab's no, in Dispatch | Modelled |
-| 2, a ride | Let an offer lapse, in Dispatch | Modelled |
-| 2, a ride | Pick the customer up, in Fleet | Modelled |
-| 2, a ride | Record the pick-up, in Dispatch | Modelled |
-| 2, a ride | Drop the customer off, in Fleet | Modelled |
-| 2, a ride | Record the drop-off, in Dispatch | Modelled |
-| 2, a ride | Cancel a ride, in Dispatch | Modelled |
-| 2, a ride | Release a cab, in Fleet | Modelled |
-| 2, a ride | See a ride, in Dispatch | Modelled |
+| 2, a ride | Request a ride, in Dispatch | Declared |
+| 2, a ride | Find a free cab, in Fleet | Declared |
+| 2, a ride | Offer the ride to a cab, in Dispatch | Declared |
+| 2, a ride | Put the offer to the cab, in Fleet | Declared |
+| 2, a ride | See the terminal, in Fleet | Declared |
+| 2, a ride | Accept an offer, in Fleet | Declared |
+| 2, a ride | Assign the ride, in Dispatch | Declared |
+| 2, a ride | Confirm the ride to the cab, in Fleet | Declared |
+| 2, a ride | Decline an offer, in Fleet | Declared |
+| 2, a ride | Take a cab's no, in Dispatch | Declared |
+| 2, a ride | Let an offer lapse, in Dispatch | Declared |
+| 2, a ride | Pick the customer up, in Fleet | Declared |
+| 2, a ride | Record the pick-up, in Dispatch | Declared |
+| 2, a ride | Drop the customer off, in Fleet | Declared |
+| 2, a ride | Record the drop-off, in Dispatch | Declared |
+| 2, a ride | Cancel a ride, in Dispatch | Declared |
+| 2, a ride | Release a cab, in Fleet | Declared |
+| 2, a ride | See a ride, in Dispatch | Declared |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  Restored C:\Code\CritterCabs\src\CritterCabs.Dispatch\CritterCabs.Dispatch.csproj (in 593 ms).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\CritterCabs.Dispatch.Specs.csproj (in 593 ms).
  Restored C:\Code\CritterCabs\src\CritterCabs.Fleet\CritterCabs.Fleet.csproj (in 593 ms).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\CritterCabs.Fleet.Specs.csproj (in 593 ms).
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.62
$ echo $?
0
```

5. **The specs.** 199 in all, 47 passed, 152 skipped and none failed, on the only run. The summary:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+1/x0/?60] (610ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+46/x0/?92] (7s 931ms)

  total: 199
  failed: 0
  succeeded: 47
  skipped: 152
  duration: 8s 111ms
```

The pending specs, counted in the second file:

```text
$ grep -c 'acceptance spec, not yet passing: System.NotImplementedException' $S/test.txt
152
```

The text of the specs under `RequestRide` and `ConfirmRide`, from the first file, without its colour codes:

```text
Feature: RequestRide
═════════════════════

  does nothing the second time ACCEPTANCE: FAILING
  ──────────────────────────────────────
    · Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00 — declared
    · When  RequestRide: ride a1, Harbour, 1 Quay Street — declared
    · Then  the ride handles it and records nothing, and it is no refusal — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)


  refuses a ride with no address ACCEPTANCE: FAILING
  ────────────────────────────────────────
    · Given nothing — declared
    · When  RequestRide: ride a1, Harbour, no address — declared
    · Then  it is refused: "A ride needs an address" — declared
    · And   nothing is recorded — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)


  refuses a zone dispatch does not know ACCEPTANCE: FAILING
  ───────────────────────────────────────────────
    · Given nothing — declared
    · When  RequestRide: ride a1, Moon, 1 Quay Street — declared
    · Then  it is refused: "There is no zone called Moon" — declared
    · And   nothing is recorded — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)


  requests a ride ACCEPTANCE: FAILING
  ─────────────────────────
    · Given the clock says 08:00:00 — declared
    · When  RequestRide: ride a1, Harbour, 1 Quay Street — declared
    · Then  RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00 — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)
```

```text
Feature: ConfirmRide
═════════════════════

  does nothing the second time ACCEPTANCE: FAILING
  ──────────────────────────────────────
    · Given CabCommissioned: cab 12, Jan 1, 09:00 — declared
    · And   ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00 — declared
    · And   OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00 — declared
    · And   OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10 — declared
    · And   RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11 — declared
    · When  ConfirmRide: cab 12, offer f1, ride a1, 1 Quay Street, sent Jan 4, 08:00:11 — declared
    · Then  the cab handles it and records nothing, and it is no refusal — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)


  gives the cab the address ACCEPTANCE: FAILING
  ───────────────────────────────────
    · Given CabCommissioned: cab 12, Jan 1, 09:00 — declared
    · And   ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00 — declared
    · And   OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00 — declared
    · And   OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10 — declared
    · When  ConfirmRide: cab 12, offer f1, ride a1, 1 Quay Street, sent Jan 4, 08:00:11 — declared
    · Then  RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11 — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 15ms (steps 0ms)


  ignores a confirmation that comes after the release ACCEPTANCE: FAILING
  ────────────────────────────────────────────────────────────
    · Given CabCommissioned: cab 12, Jan 1, 09:00 — declared
    · And   ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00 — declared
    · And   OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00 — declared
    · And   OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10 — declared
    · And   CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:00:20 — declared
    · When  ConfirmRide: cab 12, offer f1, ride a1, 1 Quay Street, sent Jan 4, 08:00:11 — declared
    · Then  the cab handles it and records nothing, and it is no refusal — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 15ms (steps 0ms)


  refuses a cab fleet does not know ACCEPTANCE: FAILING
  ───────────────────────────────────────────
    · Given nothing — declared
    · When  ConfirmRide: cab 99, offer f1, ride a1, 1 Quay Street, sent Jan 4, 08:00:11 — declared
    · Then  it is refused: "There is no such cab" — declared
    · And   nothing is recorded — declared

    Pending: declared before the behaviour it describes.

  acceptance: failing — not yet passing, does not fail the build (Rights: 0, Wrongs: 0, Errors: 1). BOBCAT_LIFECYCLE=strict makes it a 
failure.
  Duration: 14ms (steps 0ms)
```

6. **Every spec has an outcome, and the 35 still pass.** The counts are the handoff's: 60, 74 and 53 twice, then 22, 17 and 12.

```text
$ grep -c 'LinksToSpecification' src/*/Features/*/Cab*Model.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs:60
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs:74
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs:53
$ grep -c 'Outcomes =' src/*/Features/*/Cab*Model.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs:60
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs:74
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs:53
$ grep -c 'NothingEmitted()' src/*/Features/*/Cab*Model.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs:22
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs:17
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs:12
```

`diff --strip-trailing-cr` of the 35 lines against the handoff's printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 48 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-3.md --base BASE --against HEAD
docs/handoffs/box-2-pass-3.md at 650cba9, against docs/handoffs/template.md at 650cba9
docs/handoffs/box-2-pass-3.md:693: note: same at b57d6d7: src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
docs/handoffs/box-2-pass-3.md:694: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
docs/handoffs/box-2-pass-3.md:695: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs
docs/handoffs/box-2-pass-3.md:696: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
docs/handoffs/box-2-pass-3.md:697: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-2-pass-3.md:698: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
docs/handoffs/box-2-pass-3.md:699: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
docs/handoffs/box-2-pass-3.md:700: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/LapseOffer.cs
docs/handoffs/box-2-pass-3.md:701: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
docs/handoffs/box-2-pass-3.md:702: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
docs/handoffs/box-2-pass-3.md:703: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
docs/handoffs/box-2-pass-3.md:704: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-2-pass-3.md:705: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
docs/handoffs/box-2-pass-3.md:706: note: same at b57d6d7: src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
docs/handoffs/box-2-pass-3.md:707: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
docs/handoffs/box-2-pass-3.md:708: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-2-pass-3.md:709: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
docs/handoffs/box-2-pass-3.md:710: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
docs/handoffs/box-2-pass-3.md:711: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
docs/handoffs/box-2-pass-3.md:712: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
docs/handoffs/box-2-pass-3.md:713: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
docs/handoffs/box-2-pass-3.md:714: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
docs/handoffs/box-2-pass-3.md:715: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
docs/handoffs/box-2-pass-3.md:716: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
docs/handoffs/box-2-pass-3.md:717: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
docs/handoffs/box-2-pass-3.md:718: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
docs/handoffs/box-2-pass-3.md:719: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
docs/handoffs/box-2-pass-3.md:720: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
docs/handoffs/box-2-pass-3.md:721: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
docs/handoffs/box-2-pass-3.md:722: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
docs/handoffs/box-2-pass-3.md:723: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
docs/handoffs/box-2-pass-3.md:724: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
docs/handoffs/box-2-pass-3.md:725: note: same at b57d6d7: tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
docs/handoffs/box-2-pass-3.md:726: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
docs/handoffs/box-2-pass-3.md:727: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
docs/handoffs/box-2-pass-3.md:728: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
docs/handoffs/box-2-pass-3.md:729: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
docs/handoffs/box-2-pass-3.md:730: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
docs/handoffs/box-2-pass-3.md:731: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
docs/handoffs/box-2-pass-3.md:732: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
docs/handoffs/box-2-pass-3.md:733: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
docs/handoffs/box-2-pass-3.md:734: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
docs/handoffs/box-2-pass-3.md:735: note: same at b57d6d7: CritterCabs.slnx
docs/handoffs/box-2-pass-3.md:736: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
docs/handoffs/box-2-pass-3.md:737: note: same at b57d6d7: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
docs/handoffs/box-2-pass-3.md:738: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
docs/handoffs/box-2-pass-3.md:739: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
docs/handoffs/box-2-pass-3.md:740: note: same at b57d6d7: tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **CI.** [Run 51650282189](https://github.com/erikshafer/CritterCabs/actions/runs/51650282189) passed at `b57d6d7`, the last commit pushed before this Summary was written.

```text
$ gh pr checks 43
build-and-specs	pass	52s	https://github.com/erikshafer/CritterCabs/actions/runs/51650282189/job/159654298014	
```

### Deviations

1. critterstack 1.0.0 was already in the handoff's temporary folder, so its install command installed nothing. The version is the one the handoff names, and the 21 files from its two imports have the handoff's hashes.
2. The handoff's longer commands were taken out of its text by a small script and run from there, so that none was retyped.
3. The handoff doesn't say how to make the edits in the three files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.
4. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
5. For the finding on the import, critterstack also ran on made-up boards in a temporary folder outside the repo, and a one-line program there printed the names of `TriggerKind`.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 5 to 15.
- **Compute:** As projected, with a few small imports more for the finding. The tool needed no install.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The handoff and the four skills took the largest part of it.
- **The record:** 43 new files, this report among them, and 9 edited ones, in four commits, with one pull request, as projected.
- **Scope:** The 52 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
