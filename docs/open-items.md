# Open items

*What we know and have not settled, grouped by the moment it comes due. An item leaves when it is settled, and the ruling, the spec or the note that settles it takes its place. What was decided against for now is on `cut-list.md`.*

When a handoff is written for a slice, read its group here first.

## Before the ride's slices

### The next call between the services, the drop-off

- **Keep `TriggerKind.MessageHandler`** on the slices that still have to cross, where a handler turns the `.proto` request into the slice's own command. `TriggerKind.Grpc` gave a disagreement in a trial on WolverineFx 7.4.2. Change it only where the call carries the command itself.
- **The notice of a drop-off** has to be sent until it arrives too, or the customer never reads that the ride ended. `SendUntilItArrives` in `Calls.cs` does it. It needs a line in the test that holds it, `What_a_cab_says_is_sent_until_Dispatch_has_answered`.
- **An accepted message can still be lost after a failed save, and nobody is told.** A driver ends the shift, gets a 202 and goes home. The save fails, Fleet sets the end aside as a dead letter, and the cab stays on the office's board as Free. Tried on 2026-12-24 with a save made to fail with a serialization error. Since box 3's pass 5 a message waits when PostgreSQL is away or has too many connections, or when Wolverine stopped it after a minute, in both services. Any other failure still ends so. So does a cab's message, a driver's yes too, that clashes with another one for the same cab on its second try or a later one. The first try can have been a clash too, or have failed since PostgreSQL was away or Wolverine stopped it. An actor has its own rule for a clash, which gives the message one more try and wins over the rules in `Program.cs`. As far as the code shows, a clash takes two copies of Fleet that hold the cab at once, and the AppHost starts one. Seen on 2026-12-26 and 2026-12-27 with a save made to clash, on WolverineFx 7.4.2.
- **A time that can't be read is refused as the wrong kind.** Dispatch answers `FailedPrecondition` to a pick-up with such a time, and not `InvalidArgument`, and Fleet's rule would send that call again for ever. Fleet can't make such a time, so it takes another caller. The drop-off's call has a time too. One check for both, beside `CheckIds` in `Calls.cs`, put it right in a trial on 2026-12-27.

### Decline an offer

- **The second at which an offer's time is over.** It is over at that very second. The office's board, the terminal's screen, Find a free cab, Put the offer to the cab and Accept an offer all ask `OfferTime.IsOver`. Decline an offer has to ask there too, and needs a spec with that second as its example.
- **A no frees the cab at once,** for an offer of another ride in the same 30 seconds. The cab's code does that already, but no spec holds it, since nothing can say no yet.
- **`CabNo` doesn't say who said no.** Until a driver can, every no that crosses is Fleet's, and `CabNoHandler` in Dispatch writes "Fleet". Decline an offer has to add a field for it to `dispatch.proto`, or the cab is asked again for the same ride.
- **A no that reaches Dispatch after the lapse is ignored.** The cab can be asked again for the ride, and its driver has to say no again.

### Drop the customer off

- **A drop-off can come before the cab has recorded the pick-up,** which was answered 202. It is then refused with "The customer is not on board", though the driver said so. In a trial the cab had recorded each pick-up within 0.14 seconds, with two copies of Fleet within 4.2, and within 73 when Fleet was killed meanwhile, alone or with Dispatch. In one trial with both killed, half of the cabs took more than 40 seconds. Until then the screen says "On the way".
- **A mistaken pick-up can't be undone.** After it a cancel is refused. The way out is a drop-off that never happened, and the customer has to ask again.
- **The time of a pick-up is not checked, and the drop-off's has no rule yet.** A pick-up is recorded with the time its terminal gives, also one that is hours off, since the customer is on board all the same. So a ride could end before it began. Nothing reads either time yet.
- **A drop-off that gets to Dispatch before its pick-up leaves the ride without a time at which it began.** The ride is completed all the same, and the pick-up that comes later changes nothing, as ruled. It is likeliest after Dispatch was away for longer than the ride took, since each of the two is then tried every 5 seconds on its own. The drop-off's call could carry the time of the pick-up too. From reading the code. Nothing reads that time yet.
- **The cab forgets a ride once it is over.** So a driver whose answer got lost, and who sends the pick-up again after the drop-off, gets a 409, "Cab 12 does not have this ride", though it was recorded. Tried on 2026-12-27. A drop-off sent again would get the same, unless the cab remembers its last ride, as `docs/event-model/README.md` asks. An end of a shift sent again gets its 202, since the cab remembers its shifts.

### Cancel a ride

- **A release can get to the cab before the pick-up.** The customer cancels, then gets in. The cab refuses the pick-up with "Cab 12 does not have this ride". So it counts as free, and gets offers, with a customer on board. "A pick-up beats a cancel" holds only when the cab records the pick-up first. It can't happen before this slice is built, since nothing cancels a ride that a cab has.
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
- **It has to ask for its screen again and again.** Nothing tells a terminal that an offer has come, and the driver has 30 seconds to answer. Asked once a second by 24 cabs in a trial, the screen showed an offer 0.6 seconds after the cab had it, as the median, and 1 at most. Nothing was tried with more cabs, and no way to push it was built.
- **It can't go by its own clock for the time that is left.** The screen says until when the offer holds, and Fleet's clock decides. Each answer over HTTP has Fleet's time in its `Date` header, so a terminal can work with that.
- **The screen can lag behind the driver's yes.** It shows what the cab has recorded, and the 202 says only that the message is saved. With one copy of Fleet that was no more than a second, and with two up to 5. In another trial Dispatch and Fleet were killed with yeses on their way. For 6 of 24 drivers the offer then left the screen when its time was over, and it said Free. Up to 33 seconds after the yes it said Waiting, or that the yes was too late. So the terminal has to remember that its driver said yes.
- **Each look at a screen is a trace in Aspire's dashboard,** which would soon hold little else. `Defaults.cs` can leave them out, as it leaves out the health check. That comes from reading the code, and was not tried.
- **A driver who said yes waits for Dispatch.** The address comes with Dispatch's confirmation, 0.02 seconds after the yes in a trial. While Dispatch is down the driver waits until it is back, can't end the shift, and is told nothing.
- **A clock that ran ahead and is put right** has its true positions ignored until the time passes the newest one. Measured at 4 minutes.
- **A clock that is hours behind** has its positions answered 202 and ignored, and the cab stays in its old zone on the board. Tried on 2026-12-24 with a clock that fell back 7 hours during a shift. Only a time too far ahead is refused.
- **Nothing gives a terminal the driver's id,** which a start has to name. A driver has a number, and only the answer to the office's call holds the id.

### The first program that asks for a ride, such as a page for the customer or a simulator

- **It makes the ride's id, one for each ride, and keeps it until it has the answer.** The same request sent again is then the same ride. A program that makes a new id for each try asks for two rides, and two cabs come.
- **A customer can't correct the address.** The same id with another address is refused with 409, and names the first one. A new id is a second ride, and the first can't be cancelled until Cancel a ride is built.
- **Whoever has the id can read the ride,** and with it the customer's address. Nothing in v1 has a sign-in, and none is on the cut list either.
- **A ride stops at "On board"** until the drop-off is built, and one whose customer never gets in stops at "On the way" until the cancel is. Its cab can't take another ride or end its shift.
- **A cab that comes free can stand for half a minute while customers wait.** When there are more rides than cabs, a ride looks every 30 seconds, and a free cab waits until one does. In a trial on 2026-12-25 with 90 rides and 30 cabs that came one by one, the 30 cabs had their rides after 64 seconds. For a single cab it was 23 seconds, as the median, and up to 47. Nothing tells the rides that a cab came free. `NextLook`, shorter than 30 seconds, would shorten it.
- **Many rides that look at the same instant ask the same cab first.** One gets it, and each of the others gets a no and looks on. With 30 rides and 30 free cabs at one instant, that was about 200 noes until all 30 had a cab. It costs calls. Fleet could hand out several cabs at once, or mark one as asked. Neither was tried.
- **An outage looks like no cab.** Dispatch takes no answer from Fleet as "no cab", logs a warning, and the ride looks again. So if Fleet is down for 10 minutes, the customer reads "No cab found", though cabs stood free.

### A service by itself, without the AppHost

The AppHost of box 3's pass 3 gives the settings below itself.

- **What it needs.** A connection string with the service's name, Fleet or Dispatch. Each also needs the address where the other takes gRPC calls, `Services:Fleet` for Dispatch and `Services:Dispatch` for Fleet, and stops at start without it. Neither has to run for the other to start.
- **Each needs two ports.** Without TLS, a port takes gRPC calls only if it speaks nothing but HTTP/2, and then it takes no ordinary HTTP. Tried with these settings, as environment variables: `Kestrel__Endpoints__Http__Url`, `Kestrel__Endpoints__Grpc__Url`, and `Kestrel__Endpoints__Grpc__Protocols` set to `Http2`. They win over `--urls`.
- **In Production, and on an older database.** In Production a service needs code that `codegen write` has written ahead, or it stops at start, as both did in a trial. A Fleet database with shifts from before the office's board, from before Find a free cab or from before See the terminal needs `projections rebuild` once. Until then the board leaves those cabs out, Dispatch is told of none of them, or their screens say Off shift. Tried on 2026-12-24, and for the screen on 2026-12-26.
- **When Fleet stops.** A database in which a driver is on shift in two cabs stops it at start, and `docs/event-model/README.md` says what to do. Started with `--urls`, it ends with exit code 0 even so, and whatever runs it takes that for a clean end.

### A service on anything but one's own PC

- **Anyone who reaches a service's port can send it messages.** Wolverine's HTTP transport, with which CritterWatch reaches the services, has two addresses, `/_wolverine/batch/…` and `/_wolverine/invoke`, and neither asks who calls. They are there only when a service has an address for CritterWatch. The console asks nobody to sign in either.
- **CritterWatch needs a licence key for its actions** outside Development, such as sending a dead letter again. Looking is free. A service needs code written ahead there.
- **A report is lost while the console is down,** since the HTTP transport saves nothing. The services go on without it, and the console knows them again within half a minute of its own start. But the AppHost starts a service only once the console runs, so one that is started meanwhile waits. Tried on 2026-12-25.

- **A call that can never work is tried for ever, and only the log says so.** That is right as it is: a table was taken away from Dispatch's database for 21 seconds, and 6 seconds after it was back the waiting cab was confirmed, with nobody doing anything. But meanwhile each try only leaves an error in Fleet's log, and nothing goes to the dead letters. So someone has to watch that log. Tried on 2026-12-26.
- **Whoever has a cab's id can read its screen,** and with it the customer's address. The office's board gives out the ids of all cabs on shift. A terminal that was replaced can still read the screen too.

### The first data that is kept

- **A yes that Dispatch refuses leaves its cab at Waiting for good.** Dispatch refuses one for a ride it doesn't know, as when its database was put back to an older state and Fleet's was not. Fleet sets the message aside as a dead letter, and deletes it there after 10 days. The office's board and the cab's screen go on saying Waiting, and the driver can't end the shift. Until it is deleted the message can be sent again: with the ride back in place, the cab was then confirmed. Tried on 2026-12-26.

- **Nothing the AppHost starts is kept.** Its PostgreSQL has no volume, so each start has empty databases. A volume brings the items under "An update of a service on a database that is kept".

- **The driver's screen doesn't say which events it is made from.** So a rebuild reads every event of Fleet, and each position saves the screen again, unchanged. A list with `IncludeType<T>()` stops both: with 60,607 events a rebuild took 0.5 seconds, not 2.1. But an event left out of the list never reaches the screen, and no spec shows it, since a spec saves all its events at once. Without `ShiftStarted` a cab on shift read Off shift, and all 13 specs passed. Tried on 2026-12-27. The office's board and the list of free cabs are written the same way.

### The first run with two nodes of a service

- **Which timings the nodes run on.** Spike 5 supports the short ones for a cab whose handlers make no calls. Most of the waits of up to 5 seconds above have one cause: that is how often a copy looks into its queue. A `PollingInterval` of 250 milliseconds, or `EnableQueueNotifications`, cut one to about half a second in a trial. The code is in `docs/handoffs/box-2-pass-2.md`, under Context.

### An update of a service on a database that is kept

- **An older copy of Fleet takes a newer index away.** Marten drops any index that its own code doesn't declare, and nothing says so. With the older copy started last, 26 of 40 drivers were on shift in two cabs, and the new copy could not start again. So stop every old copy before the first new one starts. `AutoCreate.None` in the old code did not help. The likely reason is `AddResourceSetupOnStartup()`: JasperFx's own guidance says that applying the tables on purpose turns `None` into `CreateOrUpdate`.
- **An older copy of Fleet leaves the newer rows as they were.** One from before Find a free cab ran last on the new database. A cab that ended its shift there could still be found for a ride, and one that started there could not. `projections rebuild` put both right. Tried on 2026-12-25.
- **The ids on events change a function in the database.** Marten's docs say that an older copy that still saves events can fail once a newer one has turned them on. Not tried. Events saved before have no ids, and never get them.
- **A ride from before Offer the ride to a cab is never offered to a cab.** Nothing in it was saved that starts the search. The customer has to ask again. A ride whose offer is open during the update to Accept an offer looks no more once it lapses, and a yes to that offer fails. The older snapshots of the ride and the cab don't hold what the new code asks for. That comes from reading the code, and was not tried.
- **A ride that got its cab before Pick the customer up stays at "On the way" for its customer.** Its snapshot doesn't say which cab has it, so Dispatch ignores the pick-up, and nothing says so. The cab's screen says "On board". Tried on 2026-12-26. A rebuild of the ride's snapshot before the pick-up should help, and was not tried.
- **No spec shows an old Fleet with a new Dispatch,** since both compile the same `.proto` project. It comes due when one is first deployed without the other.

## When someone first needs it

| Item | Trigger |
|---|---|
| An end sent by a clock that is behind is recorded before its own start, since an end's time is not checked. Nothing reads that time yet, nor the time of a pick-up, which isn't checked either | The first thing that counts a driver's hours or a ride's length |
| No view shows which terminal a cab has, so the office can't see that a cab ignored an install that was answered 202. It can send the install again, and a refusal names the cab that has the terminal. But that is a real install: an older terminal sent again puts the newer one out, and a start from the newer one is then refused. So it may only send the newest it knows of | The office first has to look up which terminal a cab has |
| A queue between Dispatch and Fleet, in place of a gRPC call. Erik is open to it. A PostgreSQL queue would need a database that both services reach | gRPC turns out not to suit a crossing, or what a crossing does has to change |
| A message in Dispatch whose save fails for two reasons at once goes to the dead letters, and a yes that is lost this way leaves its cab claimed. Marten then throws one exception that holds both, and the rule in `Program.cs` for two messages at once doesn't see the clash in it. It was only ever forced: in 1,096 real clashes on 2026-12-26 it never came up, since each save there is of one ride. `.OrInner<ConcurrencyException>()` in that rule helps only when the clash is the first of the two, which is a gap in WolverineFx 7.4.2 | A message in Dispatch that saves the events and views of more than one ride |
| A cab's stream never closes, so Wolverine never archives it. It also holds the zones of every driver who had the cab | A rule on how long to keep a driver's positions, or a cab that leaves the company |

## Tools, versions and process

| Item | Trigger |
|---|---|
| **The `expert-review` skill has two known misses,** each in three runs of three: a message between the services that never arrives, and a spec that passes when the code trusts the wrong clock. Both rules stand in `docs/event-model/README.md`, which it reads last. Until it is mended, tell its reviewer to read that file with the board files, to ask of every crossing who is stuck when it never comes, and to name for every comparison of two times the spec in which they differ. **Its first use on a box's close, box 2's, showed three more gaps:** it doesn't say what to read for a box, its report has no place for the good states, the retrospective or the open items, and it never asks the reviewer to break running code, which found two things. A clean test also needs a reviewer who isn't shown the project's notes | The skill's next use. Mending it needs Erik's yes, since a test costs about 13 to 34 dollars and passes the cap of 110 |
| JasperFx issues, drafted and none opened. Two on `ThenHandled` and a gRPC call are in spike 4's note, and four on `.proto` contracts in spike 6's. Two from the move to 7.4.2 are in `docs/research/wolverine-7.4.2.md`, and one bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. What Bobcat's import loses is in `docs/event-model/README.md` and in `docs/handoffs/box-2-pass-3.md`, under Context, and its advice to delete another chapter's slices is in that pass's report. Three smaller gaps are in `docs/handoffs/`: a check of a refusal's extra fields (`box-2-pass-1.md`), the docs on an actor's order (`box-2-pass-2.md`) and the wording of a step (`box-2-pass-4-report.md`). A failed start that exits with code 0 is in `docs/handoffs/box-2-pass-7.md`, under Context, five from the tries of Offer the ride to a cab are in `docs/handoffs/box-3-pass-4.md`, under Context, one on two messages for one actor is in `docs/handoffs/box-3-pass-5.md`, under Context, and one on an exception that holds two is in the table above | Erik says whether to open them |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Packages not yet pinned, such as WolverineFx.Postgresql | A project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0`, in the specs and in the AppHost | Its next release; moving it is a ruled step |
| CritterWatch 2.2.0, which needs WolverineFx 7.4.3. The two move together | Erik says when. It was put off on 2026-12-24 |
| The pin and the reference on YamlDotNet, which are there only since Aspire 17.0.2 brings a version with a security flaw | An Aspire release that brings YamlDotNet 18.1.2 or later: take both out |
| The `HttpClientHandler` in `AddCallsTo`, which is there only since two first calls at the same instant can leave a gRPC client unable to connect ([grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777)). No test holds it | A pin on a Grpc.Net.Client that fixes the issue: take it out |
| Aspire sends usage data to Microsoft unless two settings turn it off, and the README names them. The AppHost could turn off the dashboard's by itself, with one line in its `launchSettings.json`. The command line's it can't, since the first build runs that | Erik says whether it should |
| `WolverineFx.ServiceDefaults`, a package that could replace part of `Defaults.cs`: OpenTelemetry, the health checks and Marten's meters. It has neither the rule on which requests start a trace nor the reports to CritterWatch | Erik says whether to pin it |
| The first build on a Windows PC that doesn't have the `aspire` command. Erik's had it, at 13.3.5, and the build took the dashboard from there. Without it the build downloads it, which was tried on Linux only | Someone first builds on such a PC |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| A check that the spec names on the canvas match the board files. All 225 did on 2026-12-26, by a throwaway script, after the change for box 3's pass 7 | The next change to the canvas or to a board file |
| A script for the NuGet check, as CritterCards has. It has been done by hand on three pin moves | The next pin move |
