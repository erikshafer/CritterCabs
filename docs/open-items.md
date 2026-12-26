# Open items

*What we know and have not settled, grouped by the moment it comes due. An item leaves when it is settled, and the ruling, the spec or the note that settles it takes its place. What was decided against for now is on `cut-list.md`.*

When a handoff is written for a slice, read its group here first.

## Before the ride's slices

### Put the offer to the cab, the first call that records something

- **It needs a service written by hand.** Find a free cab lets Wolverine write the class that takes the call and hands it to the handler. For a message that a cab handles, that class runs it beside the cab's mailbox, as spike 1 measured. So this call has to send the message to the cab and answer at once.
- **Keep `TriggerKind.MessageHandler`** on the seven slices that cross, where a handler turns the `.proto` request into the slice's own command. `TriggerKind.Grpc` gave a disagreement in a trial on WolverineFx 7.4.2. Change it only where the call carries the command itself.
- **An accepted message can be lost after a failed save, and nobody is told.** A driver ends the shift, gets a 202 and goes home. The save fails, Fleet sets the end aside as a dead letter, and the cab stays on the office's board as Free. Tried on 2026-12-24 with a save made to fail: one try for a serialization error, and four within a second for too many connections. All of the cab's messages in chapter 1 are like this, and the ride counts on messages being sent again.
- **No spec holds "sent again until they arrive, with no limit"** for a confirmation, a release or a notice to Dispatch. Without it the driver is stuck until the office cancels.
- **Where a service claims an idempotency key:** in its handler, which spike 2's measurements support, or on the gRPC method with a lease. Find a free cab only reads, so it needs none.

### Offer the ride to a cab

- **What the ride has to do.** Find a free cab brings the asking end, which nothing uses yet. The ride sends `AskForCab` inside `OutgoingMessages`, since anything else that a saga returns is saved as an event, and it handles `FleetAnswered`. When there is no cab, it sends itself a `FindCab` that is due in 30 seconds. A stand-in that did this was killed twice over, and forgot no ride of 100 (`docs/handoffs/box-3-pass-2.md`, under Context).
- **An outage looks like no cab.** Dispatch takes no answer from Fleet as "no cab", logs a warning, and the ride looks again. So if Fleet is down for 10 minutes, the customer reads "No cab found", though cabs stood free.
- **Two rides can find the same cab.** Fleet answers each question by itself and holds nothing back, so two rides that ask at the same instant are told of the same cab. One of the two offers is then refused, and that ride looks again.
- **Does a driver keep the place in the line after a wasted drive?** The customer of a ride in another zone does not come, or the driver says no to a ride there. As ruled, a cab that enters another zone starts its wait again, for whatever reason it went there. Erik has been asked whether such a driver should keep the old place. If so, the wait is worked out in one place, `FreeCabProjection`.
- **A newer customer can get a cab before one who has waited longer.** Each ride looks for a cab by itself, every 30 seconds. Ann asks at 08:00:00 and finds none. Cab 12 comes free at 08:05:05, Ben asks at 08:05:10 and gets it, and Ann's ride looks again at 08:05:30. The 30 seconds are ruled. The order of customers never came up, so it needs a card.
- **No spec holds the 6 extra seconds.** The offer sets the timer for its lapse, and no spec says when that is due. "Lets the offer lapse after 36 seconds" hands the timer's message in by itself, so code that sets it to 30 passes. In the simulation 30 seconds lost 22% of the yeses, against 2%.
- **Nothing says what a second `FindCab` does once a cab has the ride.** The specs have an open offer and a cancelled ride. Careless code would send another cab to the same door.

- **No test shows that the AppHost gives Dispatch the right port of Fleet.** With the HTTP port in place of the gRPC one, all tests of box 3's pass 3 pass, since no ride asks Fleet yet, and each search would then read as "no cab". Once a ride asks, `WholeCompany` needs a test in which a ride finds a cab.

### Every slice that judges an offer: Put the offer to the cab, Accept an offer, Decline an offer, and See the terminal

- **The second at which an offer's time is over.** It is over at that very second. The office's board and Find a free cab both ask `OfferTime.IsOver`. The other four slices have to ask there too, or the board says Free while the driver can still say yes, and each needs a spec with that second as its example.

### See the terminal

- **Fields that can be empty.** A cab's terminal has no ride until there is one, but the C# declares those fields as always filled. `"optional": true` in the board file settled it for See the cabs on shift and See a ride.

### Accept an offer, and Take a cab's no

- **A yes that comes after the end of the shift.** No spec has it, so a driver who has gone home could get the ride. Such a yes also stays with the cab: its next shift can't end, with "Cab 12 has a ride", while the board says Free. And an offer outlives its shift: a next shift can start while it is open, and the board then says Free. Both were tried on 2026-12-24.
- **A yes in time at the check can be late at the cab.** The driver says yes at 08:00:28, and with two copies of Fleet it can get to the cab at 08:00:33, after the offer's end. No spec says that the cab still takes it. `AcceptOffer` carries only the terminal's time, so the cab can't tell when Fleet took the call.
- **How long a claimed cab waits when Dispatch is down.** It has a ride until Dispatch answers, so it can't end its shift.
- **A no that reaches Dispatch after the lapse is ignored.** The cab can be asked again for the ride, and its driver has to say no again.

### Pick the customer up

- **A release can get to the cab before the pick-up.** The customer cancels, then gets in. The cab refuses the pick-up with "Cab 12 does not have this ride". So it counts as free, and gets offers, with a customer on board. "A pick-up beats a cancel" holds only when the cab records the pick-up first.
- **The office has no spec for recording a pick-up,** as it has for a drop-off. When a terminal dies before the customer gets in, a drop-off is refused with "The customer is not on board", and what is left is a cancel that isn't true.
- **A mistaken pick-up can't be undone.** After it a cancel is refused. The way out is a drop-off that never happened, and the customer has to ask again.
- **The time of a pick-up or a drop-off is not checked.** A start or a position more than 5 minutes ahead is refused.

### Cancel a ride

- **No spec says that a cancel is refused once no cab was found.** The canvas says it, and the board file's example has only a completed ride.
- **A cab that can't come stands free after the cancel,** and is offered the next ride, until the office ends its shift.
- **"Cab can't come" meets a trigger on the cut list,** the one for handing a ride back: the customer still waits, and their ride is over. Queensland's guidance is to [issue such a job again, with priority](https://www.business.qld.gov.au/industries/transport/personalised-transport/inclusive-bookings/dispatching). That source is newer than the ruling.

## When something first runs outside the specs

### The first program that starts a shift, such as a terminal or a simulator

An answer of 202 means that the message is saved, not that the cab has acted on it. `docs/event-model/README.md` has the measurements. The program has to know this:

- **It sends again, with a limit.** A position, an end or a next start can be refused until the cab has caught up: up to 0.23 seconds with one copy of Fleet, 5 with two, and 60 after a copy was killed.
- **For about 13 seconds after Fleet starts, no cab takes a message.** Fleet answers calls after about 4 seconds, but Wolverine first has to hand out the cabs' slots. An install gets its 202 and waits, and a start is refused with "There is no such terminal" until the cab has the install. Measured on 2026-12-25, 12 starts on one copy: 12.5 to 13.3 seconds, with CritterWatch and without.
- **A start can be ignored after its 202,** and then no position ever gets through. Sending the start again tells: when another cab has the driver, it is refused with that cab's number, 134 times in 134. But it is a real start, and is taken once the other cab's shift is over.
- **An end can be ignored after its 202,** when the driver's yes to a ride got to the cab first: 27 of 72, for both sent at the same instant. The driver has to end the shift again after the ride, and nothing says so.
- **A clock that ran ahead and is put right** has its true positions ignored until the time passes the newest one. Measured at 4 minutes.
- **A clock that is hours behind** has its positions answered 202 and ignored, and the cab stays in its old zone on the board. Tried on 2026-12-24 with a clock that fell back 7 hours during a shift. Only a time too far ahead is refused.
- **Nothing gives a terminal the driver's id,** which a start has to name. A driver has a number, and only the answer to the office's call holds the id.

### The first program that asks for a ride, such as a page for the customer or a simulator

- **It makes the ride's id, one for each ride, and keeps it until it has the answer.** The same request sent again is then the same ride. A program that makes a new id for each try asks for two rides, and two cabs come.
- **A customer can't correct the address.** The same id with another address is refused with 409, and names the first one. A new id is a second ride, and the first can't be cancelled until Cancel a ride is built.
- **Whoever has the id can read the ride,** and with it the customer's address. Nothing in v1 has a sign-in, and none is on the cut list either.
- **A ride stays at "Looking for a cab"** until the slices that find and assign one are built.

### A service by itself, without the AppHost

The AppHost of box 3's pass 3 gives the settings below itself.

- **What it needs.** A connection string with the service's name, Fleet or Dispatch. Dispatch also needs `Services:Fleet`, the address where Fleet takes gRPC calls, and stops at start without it.
- **Fleet needs two ports.** Without TLS, a port takes gRPC calls only if it speaks nothing but HTTP/2, and then it takes no ordinary HTTP. Tried with these settings, as environment variables: `Kestrel__Endpoints__Http__Url`, `Kestrel__Endpoints__Grpc__Url`, and `Kestrel__Endpoints__Grpc__Protocols` set to `Http2`. They win over `--urls`.
- **In Production, and on an older database.** In Production a service needs code that `codegen write` has written ahead, or it stops at start, as both did in a trial. A Fleet database with shifts from before the office's board, or from before Find a free cab, needs `projections rebuild` once. Until then the board leaves those cabs out, or Dispatch is told of none of them. Tried on 2026-12-24.
- **When Fleet stops.** A database in which a driver is on shift in two cabs stops it at start, and `docs/event-model/README.md` says what to do. Started with `--urls`, it ends with exit code 0 even so, and whatever runs it takes that for a clean end.

### A service on anything but one's own PC

- **Anyone who reaches a service's port can send it messages.** Wolverine's HTTP transport, with which CritterWatch reaches the services, has two addresses, `/_wolverine/batch/…` and `/_wolverine/invoke`, and neither asks who calls. They are there only when a service has an address for CritterWatch. The console asks nobody to sign in either.
- **CritterWatch needs a licence key for its actions** outside Development, such as sending a dead letter again. Looking is free. A service needs code written ahead there.
- **A report is lost while the console is down,** since the HTTP transport saves nothing. The services go on without it, and the console knows them again within half a minute of its own start. But the AppHost starts a service only once the console runs, so one that is started meanwhile waits. Tried on 2026-12-25.

### The first data that is kept

- **Nothing the AppHost starts is kept.** Its PostgreSQL has no volume, so each start has empty databases. A volume brings the items under "An update of a service on a database that is kept".
- **An event does not say which request caused it.** Marten can save a correlation id and a causation id with each event, and that is off. Events saved before it is turned on never get them.

### The first run with two nodes of a service

- **Which timings the nodes run on.** Spike 5 supports the short ones for a cab whose handlers make no calls. Most of the waits of up to 5 seconds above have one cause: that is how often a copy looks into its queue. A `PollingInterval` of 250 milliseconds, or `EnableQueueNotifications`, cut one to about half a second in a trial. The code is in `docs/handoffs/box-2-pass-2.md`, under Context.

### An update of a service on a database that is kept

- **An older copy of Fleet takes a newer index away.** Marten drops any index that its own code doesn't declare, and nothing says so. With the older copy started last, 26 of 40 drivers were on shift in two cabs, and the new copy could not start again. So stop every old copy before the first new one starts. `AutoCreate.None` in the old code did not help. The likely reason is `AddResourceSetupOnStartup()`: JasperFx's own guidance says that applying the tables on purpose turns `None` into `CreateOrUpdate`.
- **An older copy of Fleet leaves the newer rows as they were.** One from before Find a free cab ran last on the new database. A cab that ended its shift there could still be found for a ride, and one that started there could not. `projections rebuild` put both right. Tried on 2026-12-25.
- **No spec shows an old Fleet with a new Dispatch,** since both compile the same `.proto` project. It comes due when one is first deployed without the other.

## When someone first needs it

| Item | Trigger |
|---|---|
| An end sent by a clock that is behind is recorded before its own start, since an end's time is not checked. Nothing reads that time yet | The first thing that counts a driver's hours |
| No view shows which terminal a cab has, so the office can't see that a cab ignored an install that was answered 202. It can send the install again, and a refusal names the cab that has the terminal. But that is a real install: an older terminal sent again puts the newer one out, and a start from the newer one is then refused. So it may only send the newest it knows of | The office first has to look up which terminal a cab has |
| A queue between Dispatch and Fleet, in place of a gRPC call. Erik is open to it. A PostgreSQL queue would need a database that both services reach | gRPC turns out not to suit a crossing, or what a crossing does has to change |
| A cab's stream never closes, so Wolverine never archives it. It also holds the zones of every driver who had the cab | A rule on how long to keep a driver's positions, or a cab that leaves the company |

## Tools, versions and process

| Item | Trigger |
|---|---|
| **The `expert-review` skill has two known misses,** each in three runs of three: a message between the services that never arrives, and a spec that passes when the code trusts the wrong clock. Both rules stand in `docs/event-model/README.md`, which it reads last. Until it is mended, tell its reviewer to read that file with the board files, to ask of every crossing who is stuck when it never comes, and to name for every comparison of two times the spec in which they differ. **Its first use on a box's close, box 2's, showed three more gaps:** it doesn't say what to read for a box, its report has no place for the good states, the retrospective or the open items, and it never asks the reviewer to break running code, which found two things. A clean test also needs a reviewer who isn't shown the project's notes | The skill's next use. Mending it needs Erik's yes, since a test costs about 13 to 34 dollars and passes the cap of 110 |
| JasperFx issues, drafted and none opened. Two on `ThenHandled` and a gRPC call are in spike 4's note, and four on `.proto` contracts in spike 6's. Two from the move to 7.4.2 are in `docs/research/wolverine-7.4.2.md`, and one bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. What Bobcat's import loses is in `docs/event-model/README.md` and in `docs/handoffs/box-2-pass-3.md`, under Context, and its advice to delete another chapter's slices is in that pass's report. Three smaller gaps are in `docs/handoffs/`: a check of a refusal's extra fields (`box-2-pass-1.md`), the docs on an actor's order (`box-2-pass-2.md`) and the wording of a step (`box-2-pass-4-report.md`). A failed start that exits with code 0 is in `docs/handoffs/box-2-pass-7.md`, under Context | Erik says whether to open them |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Packages not yet pinned, such as WolverineFx.Postgresql | A project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0`, in the specs and in the AppHost | Its next release; moving it is a ruled step |
| CritterWatch 2.2.0, which needs WolverineFx 7.4.3. The two move together | Erik says when. It was put off on 2026-12-24 |
| The pin and the reference on YamlDotNet, which are there only since Aspire 17.0.2 brings a version with a security flaw | An Aspire release that brings YamlDotNet 18.1.2 or later: take both out |
| Aspire sends usage data to Microsoft unless two settings turn it off, and the README names them. The AppHost could turn off the dashboard's by itself, with one line in its `launchSettings.json`. The command line's it can't, since the first build runs that | Erik says whether it should |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| A check that the spec names on the canvas match the board files. All 202 did on 2026-12-24, by a throwaway script, after the change for box 3's pass 2 | The next change to the canvas or to a board file |
| A script for the NuGet check, as CritterCards has. It has been done by hand on three pin moves | The next pin move |
