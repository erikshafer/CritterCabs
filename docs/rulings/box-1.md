# Rulings of box 1

One entry per ruling, as in `pre-footing.md`.

## Pass 1's findings

- TUnit stays at 1.95.1 for now, with 1.95.6 on NuGet. It moves, with the other pins, in the handoff that adds the first project that needs it. (Pass 1, 2026-12-18; Erik's own.)

## Proposed in spike 1's handoff, and ruled by its freeze

- WolverineFx.Marten and WolverineFx.RuntimeCompilation are pinned at 7.2.0, the newest on NuGet. (Spike 1, 2026-12-18.)
- The PostgreSQL image is `postgres:19.0`, the newest release of 19 on Docker Hub. Moving it is a ruled step. (Spike 1, 2026-12-18.)
- Spike 1 measures code-first contracts only. Which contract style CritterCabs uses stays with the charter. (Spike 1, 2026-12-18.)

## Proposed in spike 2's handoff, and ruled by its freeze

- Spike 2 measures code-first contracts only, and adds no pin. Whether CritterCabs' services use typed contracts or Wolverine's gRPC message transport stays with the charter. (Spike 2, 2026-12-18.)

## Proposed in spike 3's handoff, and ruled by its freeze

- TUnit moves from 1.95.1 to 1.95.9, the newest on NuGet on 2026-12-20, since spike 3 is the first project that needs it. Every other pin is already the newest, so none moves with it. (Spike 3, 2026-12-20.)
- Spike 3 adds no package. The clock its shape B moves is the spike's own code, not Microsoft.Extensions.TimeProvider.Testing. (Spike 3, 2026-12-20.)
- Spike 3's pass picks its JasperFx AI skills from those listed on Erik's PC that cover Bobcat specs, Wolverine actors, or event-sourced or time-based testing, and logs them by name, since the handoff was drafted where the skills are not. (Spike 3, 2026-12-20.)

## Proposed in spike 4's handoff, and ruled by its freeze

- Spike 4 stays on WolverineFx 7.3.0 and moves no pin, though 7.4.0 is on NuGet. (Spike 4, 2026-12-22.)
- Spike 4 measures code-first contracts only, and adds no package. Its control over a real connection uses what Alba already brings with it. (Spike 4, 2026-12-22.)
- Spike 4's pass picks its JasperFx AI skills from those listed on Erik's PC that cover Alba, gRPC, or tests over more than one host, and logs them by name, since the handoff was drafted where the skills are not. (Spike 4, 2026-12-22.)

## Proposed in spike 5's handoff, and ruled by its freeze

- Five packages are pinned that CritterWatch 2.1.0 brings with it: WolverineFx.AI, WolverineFx.Http, WolverineFx.Http.Marten and WolverineFx.SignalR at 7.4.1, and Marten.PgVector at 10.6.0, the newest on NuGet. Without the pins they would stay at 7.2.0 and 10.3.1, older than the rest. No pin moves. (Spike 5, 2026-12-22.)
- Spike 5 runs CritterWatch in `Development`, without a licence key, and sends its telemetry over PostgreSQL queues, since v1 has no broker. When CritterWatch comes into CritterCabs stays with the charter. (Spike 5, 2026-12-22.)
- Spike 5's pass picks its JasperFx AI skills from those listed on Erik's PC that cover actors, more than one node, PostgreSQL queues or CritterWatch, and logs them by name, since the handoff was drafted where the skills are not. (Spike 5, 2026-12-22.)

## Proposed in spike 6's handoff, and ruled by its freeze

- Grpc.Tools is pinned at 2.86.0, the newest on NuGet, since a `.proto` file needs it to become C#. No pin moves. Google.Protobuf and the Grpc.Net packages stay at the versions WolverineFx.Grpc brings with it, and are not pinned. (Spike 6, 2026-12-23.)
- Spike 6 compares `.proto` contracts with spikes 1 and 4, run again as they stand on the same pins. It does not repeat spike 1's kills, since Wolverine generates the same line of code for both kinds of contract. (Spike 6, 2026-12-23.)
- Spike 6's pass uses the JasperFx AI skill `wolverine-integrations-grpc`, and picks any others from those listed on Erik's PC that cover `.proto` contracts, message serialization or tests over more than one host, and logs them by name. (Spike 6, 2026-12-23.)

## Wolverine 7.3.0

- The six WolverineFx packages move from 7.2.0 to 7.3.0, the newest on NuGet. (2026-12-21; Erik's own.)

Proposed in the upgrade's pull request, and ruled by its merge:

- Marten moves with them, from 10.4.0 to 10.5.0, the newest on NuGet, since WolverineFx.Marten 7.3.0 needs 10.5.0 or later. No other pin moves. (2026-12-21.)
- Spike 3 runs from `docs/handoffs/box-1-pass-4-revised.md`. The first handoff, `box-1-pass-4.md`, was never run, and its appendix would move the pins back to 7.2.0. (2026-12-21.)

## Wolverine 7.4.1

- The six WolverineFx packages move from 7.3.0 to 7.4.1, and Marten from 10.5.0 to 10.6.0, which WolverineFx.Marten 7.4 needs. Spike 3 runs again on them. (2026-12-22; the option Claude recommended.)

Proposed in the handoff, `docs/handoffs/box-1-pass-6.md`, and ruled by its freeze:

- TUnit stays at 1.95.9, with 1.95.10 on NuGet, so that a change in spike 3's results can only come from Wolverine or Marten. (2026-12-22.)
- Spike 3's project gains two switches, for a reset before each spec and for running the specs on Bobcat's clock in parallel. Without them it runs as before. (2026-12-22.)

## Wolverine 7.4.2

Erik asked on 2026-12-23 to move to the latest. Proposed in the upgrade's pull request, and ruled by its merge:

- The ten WolverineFx packages move from 7.4.1 to 7.4.2, and Marten and Marten.PgVector from 10.6.0 to 10.7.0, which WolverineFx.Marten 7.4.2 needs. (2026-12-23.)
- TUnit moves from 1.95.9 to 1.95.10. Every pin is then the newest on NuGet. (2026-12-23.)
- The spikes' notes stay as they are. What was run again is in `docs/research/wolverine-7.4.2.md`. (2026-12-23.)

## The GitHub page

- CritterCabs is licensed MIT, as CritterCards is, with the same copyright line. (2026-12-19; Erik's own.)
- The repo's description, website, topics and settings follow CritterCards': merges are squash only and the wiki is off. (2026-12-19; the option Claude recommended.)

## The charter

Ruled on cards on 2026-12-23, and written into `docs/charter.md`:

- V1 has two services, Dispatch and Fleet. Fleet holds the cab, the actor, and Dispatch holds the ride, the saga, so every offer of a ride crosses gRPC into an actor. (Charter, 2026-12-23; the option Claude recommended.)
- V1's scope is a shift and a ride, from the start of the shift to the drop-off, with offers that are declined, lapse or are cancelled. It exits when that runs end to end across both services, with every slice's specs green. It is backend only, reached over HTTP. Anything else is parked with a trigger. The cap on boxes is ruled when box 1 closes. (Charter, 2026-12-23; the option Claude recommended.)
- Each cab is stored as a Marten event stream. Whether a stream covers one shift or the cab's whole life is left for the modelling session. (Charter, 2026-12-23; the option Claude recommended.)
- The gRPC contracts are `.proto` files. They are called through typed clients, not Wolverine's gRPC message transport, which lost the cab's message in all 10 kills of spike 2. (Charter, 2026-12-23; not the option Claude recommended, which was C# interfaces.)
- A small sixth spike measures `.proto` contracts before the first slice that uses gRPC, while chapter 1 is modelled and built. This narrows the ruling that spikes run before modelling, for this spike alone. (Charter, 2026-12-23; the option Claude recommended.)
- Every message to a cab carries the time its sender sent it. The cab remembers the newest it has seen and ignores an older position. An offer that comes too late, or after the shift ended, is an ordinary case and not an error. (Charter, 2026-12-23; the option Claude recommended.)
- The Event Model is drawn on a Claude whiteboard. A board file is written from it for `critterstack import-event-model`, which is tried on chapter 1. If that fails, the chapter is declared by hand. The specs are written by hand on TUnit, since Wolverine 7.4.1's `write-specs` creates xUnit projects only. (Charter, 2026-12-23; the option Claude recommended.)
- Three rules of CritterCards' charter carry over unchanged: the stages Modelled, Declared, Handed off and Green; "Verified" as the commands a handoff names, with their output pasted in the report and rerun at the look-over; and one GitHub Actions workflow that builds and runs the specs on each pull request, added with the first specs, which does not run the spikes. (Charter, 2026-12-23; the option Claude recommended.)
- Aspire and CritterWatch come in with the first slice that uses both services. (Charter, 2026-12-23; the option Claude recommended. Changed on 2026-12-25, see "Find a free cab" in `box-3.md`.)
- CritterCards' `handoff-lint` comes into this repo before the first slice, in a small pass. A handoff that names it counts as Erik's message naming it. (Charter, 2026-12-23; the option Claude recommended.)
- Box 1's sessions are counted by result. The footing is the first, the five spikes the second and the charter the third, which leaves four. (Charter, 2026-12-23; not the option Claude recommended, which was to count by day.)
- The cab company is called CritterCabs, the same as the repo. (Charter, 2026-12-23; the option Claude recommended.)

Proposed in the charter's pull request, and ruled by its merge:

- Fares and payment are parked on the cut list until a scenario first needs a price on a ride. (Charter, 2026-12-23.)
- Two questions the spikes left open wait for a trigger, in `docs/open-items.md` since box 2's close: where a service claims an idempotency key, and which of the measured timings the nodes run on. (Charter, 2026-12-23.)

## Where scripts live

- A script that a skill owns lives in that skill's folder, `.claude/skills/<skill>/scripts/`. `scripts/` is for scripts that no skill owns. `handoff-lint`'s tool, which pass 8 had placed in `scripts/`, moves into its skill's folder. (Pass 8's thread, 2026-12-23; Erik's own.)

## Proposed in the handoff checker's handoff, and ruled by its freeze

- `handoff-lint` comes in as two files, its tool and its `SKILL.md`. Its EC, its eval set and its harness stay in CritterCards. A change to the tool here is first run through that harness. (Pass 8, 2026-12-23.)
- The tool gains one change: a handoff with no appendix needs no awk line, since it places no file. Two of box 1's handoffs, for spikes 2 and 4, have none. (Pass 8, 2026-12-23.)
- From pass 8 on, a handoff ends with the template's report skeleton, as the template asks. The seven that were frozen without it, of passes 2 to 7 and pass 4's revised one, are `handoff-lint`'s known findings, and none of them is edited. (Pass 8, 2026-12-23.)
- The triage of skills is kept in `docs/skills/triage.md`. (Pass 8, 2026-12-23.)

## Modelling chapter 1

Ruled by Erik on 2026-12-23, on cards unless an entry says otherwise. The model is on the canvas, and `docs/event-model/` links to it:

- One event stream covers a cab's whole life. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- A cab says where it is by zone, not by coordinates. The zones are Harbour, Old Town, Station and Airport. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- Chapter 1 has these slices: start a shift, enter a zone, see the cabs on shift, end a shift. It has no timed step. The entries below add three more. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- A call is checked against the cab's saved state before it is answered, and a refusal comes back in the same call. The cab still ignores a second start that gets past the check. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- Fleet has to know a cab and its driver before a shift, so commissioning a cab and onboarding a driver are slices. (Modelling chapter 1, 2026-12-23; not the option Claude recommended, which was to take both as given.)
- Fleet keeps a driver's number and no name. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- A driver who is on shift in one cab is refused a start in another, at the endpoint's check. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- A cab and a driver are known by a generated id, and the number is one of their facts. (Modelling chapter 1, 2026-12-23; not the option Claude recommended, which was the number itself.)
- All six points of the review of the model are taken. Fleet makes the ids of cabs and drivers, time-ordered, and no two cabs or drivers share a number. The office can end a shift, since the view shows its id. A message for a shift the cab never had is refused. Sent times put positions in order, within one shift, and nothing else; a shift that ended never starts again; and a time too far ahead is refused. A spec that expects nothing to be recorded also states that the cab handled the message. A cab's reminders are set when a shift starts and cancelled when it ends, never declared on its type. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- A second cab with a number in use is refused at once. (Modelling chapter 1, 2026-12-23; Erik's own, in the project chat.)
- Each terminal is installed in one cab, and a start from another cab's terminal is refused, so that a cab set up as the wrong one is caught. It is a slice of chapter 1. (Modelling chapter 1, 2026-12-23, in the project chat; not what Claude recommended, which was the cut list.)
- A start from a terminal that was replaced is refused, and Start a shift has a spec for it. Installs are not put in order by sent time, so a late repeat of an old one can still undo a replacement, and the office then installs the new terminal again. (Modelling chapter 1, 2026-12-23; the option Claude recommended.)
- Names come from the cab trade's own language where they can, without copying the trade one to one. (Modelling chapter 1, 2026-12-23; Erik's own, in the thread.)
- A cab is commissioned, a driver is onboarded and a terminal is installed, in place of add and register. (Modelling chapter 1, 2026-12-23; the option Claude recommended. "Onboard" is Erik's.)

Proposed in the model's pull request, and ruled by its merge:

- The five specs of Install a terminal, and two of Start a shift: it refuses a terminal that belongs to another cab, and a terminal Fleet doesn't know. All seven were written after Erik's yes to the model. A cab has one terminal, and installing another replaces it. Only a start is checked against the terminal. A position and an end need the shift's id, which a terminal set up as the wrong cab doesn't have. A terminal that is replaced during a shift does have it: it can go on reporting and end that shift. The new terminal cannot take the shift over, so the office ends it. (Modelling chapter 1, 2026-12-23.)
- The cab's terminal makes a shift's id, time-ordered, so that a start sent twice is known for a repeat. (Modelling chapter 1, 2026-12-23.)
- A time is too far ahead when it is more than 5 minutes ahead of Fleet's clock. Starts and positions are checked for it, and an end is not, so that a wrong clock cannot keep a shift open. (Modelling chapter 1, 2026-12-23.)
- `ShiftStarted` carries the cab's and the driver's numbers beside their ids, as they were at the start. (Modelling chapter 1, 2026-12-23.)
- Start a shift is the first slice built, with what comes before it given as events. (Modelling chapter 1, 2026-12-23.)

## Proposed in the handoff that declares chapter 1, and ruled by its freeze

- Fleet's code goes in `src/CritterCabs.Fleet` and its specs in `tests/CritterCabs.Fleet.Specs`. Fleet is a library with no host until the first slice needs one. (Pass 10, 2026-12-23.)
- Bobcat.Generators is pinned at 1.5.2, the newest on NuGet. Without it Bobcat does not see which slice a spec belongs to. No pin moves, though newer versions of WolverineFx, Marten and TUnit are out. (Pass 10, 2026-12-23.)
- critterstack, the tool that runs the import, is not kept in the repo. The pass installs 1.0.0 in a temporary folder. (Pass 10, 2026-12-23.)
- A pending spec is an acceptance spec, as in CritterCards: its body holds its Given, When and Then as comments, and throws until its slice is built. (Pass 10, 2026-12-23.)
- A spec's name in the code is the one the import gives it, such as `StartShift/starts a shift`. One test, the audit, fails when the names in the code and in the model differ. (Pass 10, 2026-12-23.)
- Good state 4, chapter 1 modelled and declared, is box 1's fourth session, since sessions are counted by result. (Pass 10, 2026-12-23.)
- Pass 10 picks its JasperFx AI skills from those listed on Erik's PC that cover Event Modeling or Bobcat specs, and logs them by name, since the handoff was drafted where the skills are not. (Pass 10, 2026-12-23.)

## The first slice, Start a shift

Ruled on a card on 2026-12-23:

- Fleet's specs share one host, run one at a time, and start from a reset. They move Bobcat's clock. (Pass 11, 2026-12-23; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- A start is posted to `/cabs/{cabId}/shifts`. When it passes the check it is answered 202, with no body, once the message to the cab is saved. The address says which cab it is, whatever the command says. (Pass 11, 2026-12-23.)
- A refusal is a problem answer whose detail is the reason, as the specs word it. An unknown cab is 404. A zone, a sent time, a driver or a terminal that cannot be right is 400. A clash with something as it stands now is 409: the cab or the driver is on shift already, or the terminal is another cab's. (Pass 11, 2026-12-23.)
- A start the cab has had before is not checked again. It goes to the cab, which ignores it, and it is answered 202. (Pass 11, 2026-12-23.)
- A command that leaves a field out is refused by Wolverine, with 422, and is not read as an empty id or the year 1. (Pass 11, 2026-12-23.)
- The cab is kept in four slots, on PostgreSQL queues. The number is not tuned. (Pass 11, 2026-12-23.)
- `scaffold` is not used for a slice on the cab. On WolverineFx 7.4.2 it writes an HTTP endpoint that appends to the cab's stream beside the cab's mailbox. The code is written by hand. (Pass 11, 2026-12-23.)
- WolverineFx.Bobcat.Http is pinned at 7.4.2, with the rest of WolverineFx. It has the steps that post a command and read the answer. (Pass 11, 2026-12-23.)
- `ShiftEnded`'s cab id gets the identity mark in the model that the import lost. (Pass 11, 2026-12-23.)
- Good state 5, the first slice built, is box 1's fifth session, since sessions are counted by result. (Pass 11, 2026-12-23.)
- Pass 11 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as pass 10 did. (Pass 11, 2026-12-23.)

## The second slice, Commission a cab

Ruled on cards on 2026-12-23:

- Commission a cab is the slice built after Start a shift. (Pass 12, 2026-12-23; the option Claude recommended.)
- A start that names two different cabs, one in its address and one in its command, is refused with 400, and a test covers the 422 for a field that is left out. This replaces "The address says which cab it is, whatever the command says", under "The first slice, Start a shift" above. (Pass 12, 2026-12-23; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- The refusal of two cabs reads "The address and the command name two cabs", and is checked before anything else. A later endpoint that has a cab's id in its address does the same. (Pass 12, 2026-12-23.)
- A cab is commissioned by a post to `/cabs`. The endpoint writes `CabCommissioned` itself, and answers 201 once the cab is saved. The body is the cab's id, and the `Location` header is `/cabs/{cabId}`, which nothing answers yet. (Pass 12, 2026-12-23.)
- A number in use is refused with 409. The endpoint looks for the number first, and a unique index on the cab's snapshot refuses the second of two at the same instant with the same answer. (Pass 12, 2026-12-23.)
- A rule that belongs to no slice, or that needs more than one act, is tested by a plain TUnit test beside the specs, and the audit does not count it. (Pass 12, 2026-12-23.)
- Commission a cab is box 1's sixth session, since sessions are counted by result. (Pass 12, 2026-12-23.)
- Pass 12 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 10 and 11 did. (Pass 12, 2026-12-23.)

## The third slice, Onboard a driver

Ruled on cards on 2026-12-23:

- Onboard a driver is the slice built after Commission a cab. (Pass 13, 2026-12-23; the option Claude recommended.)
- The Event Model gets a spec for two commissions of one cab number at the same instant, and the same one for a driver, in this slice's pass. Chapter 1 has 44 specs with them. (Pass 13, 2026-12-23; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- A driver is onboarded by a post to `/drivers`. The endpoint writes `DriverOnboarded` itself, and answers 201 once the driver is saved. The body is the driver's id, and the `Location` header is `/drivers/{driverId}`, which nothing answers yet. (Pass 13, 2026-12-23.)
- A driver's number in use is refused with 409, "There is already a driver 4", by a look and by a unique index on the driver's snapshot, as a cab's number is. (Pass 13, 2026-12-23.)
- That spec is named "Refuses the second of two at the same instant", and a note on it says what the other call saves, since the model has no field for it. A driver gets no plain test beside it, and the one for a cab stays. (Pass 13, 2026-12-23.)
- Onboard a driver is box 1's seventh session, and its last, since sessions are counted by result. (Pass 13, 2026-12-23.)
- Pass 13 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 10 to 12 did. (Pass 13, 2026-12-23.)

## Box 1's close

Ruled on cards on 2026-12-23:

- Box 1 closes, with its deliverable met and its seven sessions spent. Its retrospective is `docs/retros/box-1.md`. (Box 1's close, 2026-12-23; the option Claude recommended.)
- V1's cap is four boxes in all, box 1 included. If v1 reaches the cap before its exit, scope is cut and the cap stays. (Box 1's close, 2026-12-23; the option Claude recommended.)
- Box 2 is seven sessions with one goal: finish chapter 1 and model the ride. The order is Install a terminal, Enter a zone, the ride modelled and declared in code, See the cabs on shift, End a shift. If the box runs short, the goal is cut and the box isn't extended. (Box 1's close, 2026-12-23; the option Claude recommended, after a review that Erik asked for held the goal against real cab work.)
