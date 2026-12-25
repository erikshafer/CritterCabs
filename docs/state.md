# State

*Rewritten in place. Kept to one page.*

## Box

Box 2: seven sessions, six spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.

Box 1 closed on 2026-12-23, with its deliverable and all five of its good states met, in seven sessions. Its retrospective is `docs/retros/box-1.md`. V1's cap is four boxes in all.

## Plan: box 2's good states, cut from the bottom

1. Install a terminal, green. Met on 2026-12-24: a shift can now start outside the specs.
2. Enter a zone, green. Met on 2026-12-24: a cab on shift says where it is.
3. The ride modelled on the canvas and declared in code, with its specs pending. Met on 2026-12-24, with 18 slices and 134 specs. It comes before the next two, since it says when a cab is free and what an end does during a ride.
4. See the cabs on shift, green. Met on 2026-12-24: the office sees every cab at work, and which are free.
5. End a shift, green. Met on 2026-12-24: a driver or the office ends a shift, but not during a ride. All seven slices of chapter 1 are built.

A slice is counted as one session, and so are the ride's model and the fix of one driver in two cabs. The one that is left could begin to connect the two services.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-18 | The pass 1 handoff, pass 1 and the PR 1 merge: good state 1 |
| 1 | 2 | 2026-12-18 to 2026-12-23 | The five spikes, with their handoffs, merges and pin moves: good state 2 |
| 1 | 3 | 2026-12-23 | The charter's cards and its pull request: good state 3 |
| 1 | 4 | 2026-12-23 | Chapter 1 modelled, and declared in code with its specs pending: good state 4 |
| 1 | 5 | 2026-12-23 | The first slice, Start a shift, built with its 14 specs green: good state 5 |
| 1 | 6 | 2026-12-23 | The second slice, Commission a cab, built with its 2 specs green |
| 1 | 7 | 2026-12-23 | The third slice, Onboard a driver, built with its 3 specs green |
| 2 | 1 | 2026-12-24 | The fourth slice, Install a terminal, built with its 6 specs green |
| 2 | 2 | 2026-12-24 | The fifth slice, Enter a zone, built with its 9 specs green |
| 2 | 3 | 2026-12-24 | The ride modelled in 18 slices, and declared in code with its 134 specs pending |
| 2 | 4 | 2026-12-24 | The sixth slice, See the cabs on shift, built with its 12 specs green |
| 2 | 5 | 2026-12-24 | The seventh slice, End a shift, built with its 13 specs green, and chapter 1 finished |
| 2 | 6 | 2026-12-24 | One driver, one cab: a gap in Start a shift that the review of the decisions had found, closed with one more spec |

## Open items

| Item | Trigger |
|---|---|
| What spike 6 measured has to reach the first gRPC slice's handoff: the "For the model" list in `spikes/06-proto-contracts/FINDINGS.md`. Above all, one extra registration for each client, or every call arrives under one wrong correlation id and without a tenant | The handoff for the first slice that uses gRPC |
| The seven ride slices that cross by gRPC say `TriggerKind.MessageHandler`, which the import wrote. Keep it when a handler turns the `.proto` request into the slice's own command: Wolverine sees a message handler there too, and `TriggerKind.Grpc` gave a disagreement in a trial on WolverineFx 7.4.2. Change it only where the call carries the command itself | The handoff for the first slice that uses gRPC |
| Fields of a view that can be empty. A cab's terminal has no ride until there is one, and a ride has no cab before it is assigned, but the C# declares those fields as always filled. In See the cabs on shift, `"optional": true` on the field in the board file settled it | The handoffs for See the terminal and See a ride |
| How many sessions the ride's slices take. One session a slice is 18, and v1 has 16 left after box 2's last two slices. With both ends of a crossing built in one session it is 8 at best, and 10 to 12 likely, which is an estimate | Box 2's close |
| A queue between Dispatch and Fleet, in place of a gRPC call. Erik is open to it. A PostgreSQL queue would need a database that both services reach | gRPC turns out not to suit a crossing, or what a crossing does has to change |
| How long a claimed cab waits when Dispatch is down. It has a ride until Dispatch answers, so it can't end its shift | The handoff for Accept an offer |
| The second at which an offer's time is over. The office's board counts it as over, and no spec of any slice has that second as its example. The slices that judge an offer have to agree on it, or the board says Free while the driver can still say yes | The handoffs for See the terminal and Accept an offer |
| No spec says that a cab's wait goes by Fleet's clock. Every example has one time for both clocks, so code that used the terminal's time would pass | The handoff for Find a free cab |
| No spec says that a cancel is refused once no cab was found. The canvas says it, and the board file's example has only a completed ride | The handoff for Cancel a ride |
| A driver's no that reaches Dispatch after the lapse is ignored. So the cab can be asked again for the ride although its driver said no, and the driver has to say no again | The handoff for Take a cab's no |
| A cab that can't come stands free after the cancel and is offered the next ride, until the office ends its shift | The handoff for Cancel a ride |
| The time of a pick-up or a drop-off is not checked. A start or a position more than 5 minutes ahead is refused | The handoff for Pick the customer up |
| No view shows which terminal a cab has, so the office can't see by itself that a cab ignored an install that was answered 202. It can send the install again: if another cab has the terminal, that is refused with that cab's number, as it was in 16 of 16 rounds of a trial. But sending it again is a real install. When a newer terminal was put in the cab since, the old one is the cab's again, and a start from the newer one is refused with "There is no such terminal". That was tried on 2026-12-24. So the office may only send again the newest install it knows of | The office first has to look up which terminal a cab has |
| How a cab's terminal learns the driver's id, which a start has to name. A driver has a number, and only the answer to the office's call holds the id | The first program that starts a shift, such as a terminal or a simulator |
| Issues on Bobcat's import: the lost outcome of a spec that expects nothing, described in `docs/event-model/README.md`, and those named in `docs/handoffs/box-2-pass-3.md` under Context. Some are drafted outside the repo, and none is opened | Erik says whether to open them |
| Packages not yet pinned, such as WolverineFx.Postgresql, the gRPC tooling and Aspire. WolverineFx.Http is pinned by spike 5's pass | A spike or a project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0` | Its next release; moving it is a ruled step |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| Where a service claims an idempotency key: in its handler, which spike 2's measurements support, or on the gRPC method with a lease | The first slice in which one service calls the other |
| Which timings the nodes run on. Spike 5's measurements support the short ones for a cab whose handlers make no calls. With two copies of Fleet, a shift's first position can be refused for up to 5 seconds after its start was answered, since that is how often a copy looks into its queue. Either of two Wolverine settings cut that to about half a second in a trial: a `PollingInterval` of 250 milliseconds, or `EnableQueueNotifications`. Their code is in `docs/handoffs/box-2-pass-2.md`, under Context | The first run with two nodes of a service |
| What a terminal does when a position is refused because the cab has not recorded its start yet. It has to send the position again, and it needs a limit. The refusal reads the same as one for a wrong shift, and as one for a start that was answered 202 and then ignored by the cab, where sending the position again never helps. Sending the start again tells: when another cab has the driver, it is refused with that cab's number, as it was in 134 of 134 tries. But it is a real start. Once the other cab's shift is over, it is taken. After a copy of Fleet was killed, the wait was up to 54 seconds | The first program that starts a shift, such as a terminal or a simulator |
| What a terminal does around the end of a shift, when Fleet answered 202 and the cab has not recorded it yet. With two copies of Fleet about half the cabs met each of these waits, for up to 5 seconds, and with one copy they took up to 0.23. An end right after its start is refused with "Cab 12 has no such shift". An end right after a drop-off is refused with "Cab 12 has a ride". A next start right after an end is refused, in the same cab and in another. After a copy was killed, a next start was refused for up to 60 seconds. The terminal has to send again, with a limit | The first program that starts a shift, such as a terminal or a simulator |
| An end that was answered 202 and then ignored. When the driver's yes to a ride gets to the cab first, the cab keeps its shift for the ride, as ruled, and nothing tells the driver that the end did not count. With both sent at the same instant, that was 27 of 72. The office's board still shows the cab. The driver has to end the shift again after the ride | The first program that starts a shift, such as a terminal or a simulator |
| A yes that comes after the end. A shift can end while an offer is open, and no spec of Accept an offer has a cab whose shift is over. Without a check, a driver who has gone home could get the ride. Two more consequences were tried on 2026-12-24, by putting the events on a cab. A yes recorded after the end stays with the cab: its next shift can't end, with "Cab 12 has a ride", while the office's board says Free and shows no ride. And an offer outlives its shift: when the next shift starts before the offer's time is over, the board says Free, although the offer was the last driver's | The handoff for Accept an offer |
| What a terminal does when its clock ran ahead, by less than the limit of 5 minutes, and is then put right. The cab ignores its true positions, which are answered 202, until the true time passes the newest one. Measured at 4 minutes | The first program that starts a shift, such as a terminal or a simulator |
| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them |
| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead. A database with shifts from before the office's board needs `projections rebuild` once, or the board leaves those cabs out. One in which a driver is on shift in two cabs stops Fleet at start, and `docs/event-model/README.md` says what to do then. Started with `--urls`, Fleet ends with exit code 0 even so, and whatever runs it takes that for a clean end | Fleet first runs outside its specs, as with Aspire |
| An older copy of Fleet takes a newer index away. Marten drops any index that its own code doesn't declare. When a copy from before the driver's index started last, on the same database, the index went and nothing said so. After that, 26 of 40 drivers were on shift in two cabs, and the new copy could not start again. That was tried on 2026-12-24. So stop every old copy before the first new one starts. `AutoCreate.None` in the old code did not help | Fleet is first updated, or taken back to older code, on a database that is kept |
| A cab's stream never closes, so Wolverine's archiving of completed streams never applies to it. It also holds the zones of every driver who had the cab | A rule on how long to keep a driver's positions, or a cab that leaves the company |
| Both services compile the same `.proto` project, so no spec shows an old Fleet with a new Dispatch | The first time one service is deployed without the other |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Two issues on Bobcat's `ThenHandled` and a gRPC call, drafted for JasperFx/wolverine in spike 4's note and not opened | Erik says whether to open them |
| An issue on JasperFx, drafted for JasperFx/jasperfx outside the repo and not opened. With `--urls` among its arguments, a service that fails to start still ends with exit code 0. Its cause and its fix are in `docs/handoffs/box-2-pass-7.md`, under Context | Erik says whether to open it |
| Four issues on WolverineFx.Grpc and `.proto` contracts, drafted for JasperFx/wolverine in spike 6's note and not opened | Erik says whether to open them |
| A check that the spec names on the canvas match the board files. On 2026-12-24 all 195 did. It was done with a throwaway script, and nothing does it by itself | The next change to the canvas or to a board file |
| Scripts for the NuGet check and the state page, as CritterCards has | Done by hand a third time |
| Confirm that a new thread starts with `AGENTS.md` loaded through `CLAUDE.md`'s import | Pass 2's first message |

## Slice stages

The four stages are in `docs/charter.md`. The slices are in chapter order, not the order they are built in.

| Chapter | Slice | Stage |
|---|---|---|
| 1, a cab's shift | Commission a cab | Green |
| 1, a cab's shift | Onboard a driver | Green |
| 1, a cab's shift | Install a terminal | Green |
| 1, a cab's shift | Start a shift | Green |
| 1, a cab's shift | Enter a zone | Green |
| 1, a cab's shift | See the cabs on shift | Green |
| 1, a cab's shift | End a shift | Green |
| 2, a ride | Request a ride, in Dispatch | Declared |
| 2, a ride | Find a free cab, in Fleet | Declared |
| 2, a ride | Offer the ride to a cab, in Dispatch | Declared |
| 2, a ride | Put the offer to the cab, in Fleet | Declared |
| 2, a ride | See the terminal, in Fleet | Declared |
| 2, a ride | Accept an offer, in Fleet | Declared |
| 2, a ride | Assign the ride, in Dispatch | Declared |
| 2, a ride | Confirm the ride to the cab, in Fleet | Declared |
| 2, a ride | Decline an offer, in Fleet | Declared |
| 2, a ride | Take a cab's no, in Dispatch | Declared |
| 2, a ride | Let an offer lapse, in Dispatch | Declared |
| 2, a ride | Pick the customer up, in Fleet | Declared |
| 2, a ride | Record the pick-up, in Dispatch | Declared |
| 2, a ride | Drop the customer off, in Fleet | Declared |
| 2, a ride | Record the drop-off, in Dispatch | Declared |
| 2, a ride | Cancel a ride, in Dispatch | Declared |
| 2, a ride | Release a cab, in Fleet | Declared |
| 2, a ride | See a ride, in Dispatch | Declared |

## Pinned list

- Turn the expert review into a skill, so that its behaviour is reproducible: how it grades, how it responds, and a contract for the format of its report. Until then the rule in `AGENTS.md` holds. Pass 6 built it, and pass 8 mends the two criteria it missed, before pull request 49 merges. This stays until Erik has read its scores. Comes up again at box 2's close. (Erik, 2026-12-24.)
