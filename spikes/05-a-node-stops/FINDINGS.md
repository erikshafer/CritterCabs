# Spike 5: a node stops

*Measured on 2026-12-22 (US Central) on Erik's PC, with WolverineFx 7.4.1, Marten 10.6.0, CritterWatch 2.1.0, SDK 11.0.101 and `postgres:19.0`. Two nodes of one cab service, four slots on PostgreSQL queues, ten databases side by side. The look-over ran it again on 2026-12-23 in a cloud container with four cores, and corrected five places in this note, each marked "look-over". The lines below are Erik's PC's.*

## Question

With two nodes sharing actor slots on PostgreSQL queues, what happens to a cab actor when its node stops, and what does CritterWatch show?

## Built

- **`Cab/`**, the cab service. The cab is an `EventSourcedActor` on Marten, in `DurabilityMode.Balanced`. Each event says which node handled it, which message caused it, and when. A node takes its commands, `stop` among them, from standard input.
- **`Console/`**, the CritterWatch console, on `127.0.0.1` and in `Development`, with its telemetry on PostgreSQL queues.
- **`Run/`**, which starts the others as processes, stops or kills them, and prints the lines below. Each run has a database, its nodes and a console of its own.
- **`repro/`**, three small programs for the Wolverine issues below.
- **`pages/`**, eight pictures of CritterWatch.

Run it from the repo root, with Docker running. It takes about 9 minutes:

```sh
dotnet run --project spikes/05-a-node-stops/Run
```

`-- only 3 5` runs only those measures, and `at-once 4` sets how many databases run side by side. `-- hold` starts one service with its console and keeps it open: type `clean` or `kill` to stop a node, and `end` to finish.

## Measured

**In short.** Times count from the stop.

| | Clean, own timings | Clean, short | Kill, own timings | Kill, short |
|---|---|---|---|---|
| The cab is silent for | 6.5 to 11.6 s | 1.0 to 2.0 s | 56 to 71 s | 2.9 to 3.4 s |
| With no node stopping | 4.9 s | 1.0 s | 4.9 s | 1.0 s |
| Its slot is on the other node after | 6.5 to 9.7 s | 0.2 to 1.1 s | 56 to 68 s | 2.8 to 3.3 s |
| Lost, or saved twice | 0 | 0 | 0 | 0 |
| Runs with late messages | 2 of 9 | 0 of 6 | 9 of 9 | 0 of 6 |
| Late messages in such a run | 35 and 53 | none | 96 to 594 | none |

The own timings count measures 1 and 7 together, and the short ones measure 1. The cab on the other node was never silent for more than 0.1 s and never had a late message.

- **Order (1 and 2).** Where it broke, one to seven new messages went ahead of everything that had waited for the slot. The cab then handled the backlog in its own order, up to 59.5 s after it was sent. In the seven runs of measure 1 where that happened, every message that jumped ahead was sent on the surviving node just after it had taken the slot, and was never seen in the slot's queue.
- **Repeats disagree on order.** On the short timings no run of measure 1 had a late message. An earlier trial of the same measures, one repeat with 24 databases side by side, had them in one of two clean stops and in both kills. There, a second cause showed too: messages that the stopping node had taken in came back after later ones, 9 of them in the clean stop and 4 in a kill, one of them after 47 later messages. Measure 6 also had late messages on the short timings, in all three repeats.
- **A message being handled (3).** The cab saved one event each time, but its handler ran more than once in all nine runs. In a clean stop that left it time to finish it started three times, twice on the other node. The stopping node was thrown out as dead while it was still finishing.
- **Work handed on (4).** Nothing was lost or saved twice. After a clean stop, work that was running finished on the stopped node, and waiting work ran on the other after 7 to 8 s on the short timings and 14 s on Wolverine's own. After a kill, running work started again on the other node after 7 to 8 s, or 80 s.
- **Reminders (5).** All 240 one-time reminders fired once each, on the other node, at most 1.8 s late after a clean stop and 4.6 s after a kill. The recurring one never had a gap over 5.2 s. A handler that sets two reminders keeps neither: see issue 1.
- **The node comes back (6).** The new process took two of the four slots each time, the cab's among them, with no late message. Replacing both nodes then moved the cab once on Wolverine's own timings and twice on the short ones, and late messages came with it in some slots of every repeat, up to 66 in one. Over the whole run one cab moved three times, or four.
- **CritterWatch (7).** It differed from the database for 2 to 4 s after a change, and for 9 s in the leader and the slots' owners in a clean stop. It never showed a slot without an owner, though the database had one for 6 to 7 s in each clean stop. It raised no alert in about 185 s. After a kill, 2 or 3 of some 20 reads of the counts failed.
- **Its actor history (7)** has the late messages in the order they were handled, and nothing marks them as late or says when they were sent. It gives at most 200 entries. In one clean stop it left out the 14 messages that the stopping node handled last, and still called itself complete.

"Caught up" is when the last message that had waited over a second was handled, so "never" means that none waited that long.

**CritterWatch's own pages**, seen in two clean stops and two kills on Wolverine's own timings, in Chrome. In each, the node that stopped was the leader.

| Page | Before | While the cab is silent | After it has moved |
|---|---|---|---|
| Cluster, clean | Node 1, leader, with two slots. Node 2 with two | In one of the two, node 1 still there at +4 s. Then only node 2, with its own two slots and no leader. Nothing says that two slots have no owner | Node 2, leader, with all four |
| Cluster, kill ([before](pages/1-kill-before-cluster.png)) | The same | Both nodes green, and the dead one's last health check "0s ago", up to +60 s ([at 40 s](pages/2-kill-40s-cluster.png)). The live one said up to 11 s | Node 1 amber, "1m ago", with no slots ([at 70 s](pages/3-kill-70s-cluster.png)), and gone at +80 s |
| Actor Explorer, as opened | "cabs cannot count its actors", though it can, and the right list | The list as it was | The list as it was, with the stopped node as owner ([25 s after a clean stop](pages/6-clean-25s-actors-not-refreshed.png)) |
| Actor Explorer, after Refresh | Counts and list, right | Node 1 as owner still, 10 s after a clean stop. After the kill, "did not answer within 30 seconds" ([at 40 s](pages/4-kill-40s-actors-refreshed.png)) | Right within 20 s of the clean stop ([picture](pages/7-clean-20s-actors-refreshed.png)). After the kill, not until +95 s |
| Timeline, as opened | The service's registration | Nothing about nodes | Nothing about nodes ([picture](pages/8-clean-reloaded-timeline-as-it-opens.png)) |
| Timeline, with "Agent & node lifecycle" ticked | Slots started | "Node 1 left" after a clean stop, "Node 2 assumed leadership" | Slots started on node 2, and after a kill "Dormant node 1 ejected" ([picture](pages/5-kill-80s-timeline-lifecycle-shown.png)) |

Where the pages differ from the API: the API gives the counts that "At a glance" says it can't, and its timeline lists the nodes' entries without being asked. The other facts agree, once the Actor Explorer is refreshed. The Actor Explorer goes unanswered after a kill because the service takes the console's requests on its leader's node only. In the two kills looked at, that listener started on the new leader 80 and 88 s after the kill, though the leader itself had changed within 8 s.

**Every line**, as number, way, timing, what, repeat and result. "A" and "B" are the first two nodes, and "C" to "E" those started later.

```text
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
```

## Finding

When its node stops, a cab goes on at the other node by itself, and nothing is lost or saved twice. A clean stop costs it about 10 seconds of silence on Wolverine's own timings, half of which it has anyway, and a kill costs it about a minute. On the short timings those are 2 and 3 seconds. What does not hold is the order: after every kill on Wolverine's own timings, and after some clean stops, the newest messages were handled first and then up to a minute of older ones. The repeats disagree on when that happens, so a run in which the order held proves nothing. A handler that was running when its node stopped ran again, even when the stop was clean and it had time to finish.

CritterWatch shows the move within seconds and keeps a true record of it. But for the first minute after a kill it shows the dead node as healthy, it raises no alert, and nothing in it says that a cab is silent or that its messages came late.

## For the model

**What a cab's handlers must allow for:**

- **Late and out of order.** A message has to say when its sender sent it, or carry a number, and the cab's state has to remember the newest it has seen. Arrival order can't stand in for it, not even in a deployment.
  - *A cab's position:* keep the newest, and ignore an older one. Otherwise the cab jumps forward and then drives the last minute again.
  - *An offered ride:* the offer can come after its own withdrawal, or a minute after it was made. It needs an id and a time until which it holds, and the cab checks both on arrival.
  - *The end of a shift:* it can come before positions and offers sent earlier. Those then find a cab that is off shift, and that has to be an ordinary case and not an error. What Wolverine does with a message for a finished actor was not measured here.
- **Twice.** The cab's own events are safe, since only one of the runs saves. Anything else that a handler does is not, and it can happen three times. So a cab's handler only decides, and a call goes to the durable local queue, as spike 2 has it. That work can start twice as well, after a kill, so the call needs its deduplication. *Look-over:* on the slower machine it also started twice after a clean stop, in all three repeats on the short timings, and was saved once.
- **Reminders.** They survive the move and fire once, but late: by seconds on the short timings, and by over a minute after a kill on Wolverine's own, as the handoff's trial had it. One handler can set only one reminder until issue 1 is fixed.

**How long a cab can be silent, and what short costs.** On Wolverine's own timings a cab can be silent for 12 s in a deployment, 17 s when both nodes are replaced, and 71 s after a kill. On the short ones it is 2.4 s and 3.4 s. Short costs two things:

- Each node polls and checks its health every second and not every 5 or 10.
- A node that says nothing for 3 to 4 s counts as dead. A clean stop goes quiet while it waits for its handlers, so any handler that needs longer than that runs a second time beside the first (issue 3). A node that merely stalls that long was not measured.

For a cab the measurements support the short timings, as long as its handlers end well within `StaleNodeTimeout`, which they do when they make no calls. Where a service has handlers that take seconds, they support a `StaleNodeTimeout` longer than its `DrainTimeout`, as Wolverine's own are. Neither choice repairs the order. Two things were not measured: timings between the two, and `EnableQueueNotifications()`, which wakes a PostgreSQL queue's listener without a poll and may take away most of the 5 s that a message to the other node waits even when nothing stops.

**What CritterWatch is good for here.** Who owns a cab's slot, how many cabs each node holds, which nodes left and when, right to within seconds, and a timeline to read afterwards. It would not have told us:

- that a cab was silent, or for how long;
- that a node was dead, in the first minute. The database doesn't know it either in that time;
- that messages came late or that a handler ran twice;
- anything by itself, as no alert came.

So a cab that must not be silent needs a check of its own, such as a reminder that expects a position, and it is not CritterWatch's to give.

**What the measurements contradict:**

- Wolverine, `docs/guide/durability/actors.md`, line 16: an actor "processes its own messages strictly one at a time, in order". Not when its slot moves, on a clean stop too.
- The same page, lines 319 and 320: the old owner waits for the running messages, "and only then lets the slot go". In measure 3 the slot went, and the message ran on the other node, while the old owner's handler was still running, with a `StaleNodeTimeout` shorter than the handler. *Look-over:* `docs/guide/messaging/partitioning.md`, lines 1057 to 1060, says that this wait keeps a group from running in two places at once, but only of slots with native acknowledgement, which this spike does not use. So it is not contradicted here.
- CritterWatch, `docs/ui/actor-explorer.md`, line 166: the history "never presents a short list as the whole story". In one run it did.
- CritterWatch, `docs/ui/services.md`, line 268, and its page: the last health check of a node, while the node is dead.

Nothing contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`. `partitioning.md`, line 422, promises only best effort for the order after a crash, and the kills agree. The handoff's trial had the dead node's own messages come last. In this run's kills the late ones were nearly all messages sent after the stop.

## For JasperFx

Seven issues drafted, none opened. A search of both trackers on 2026-12-22 found none of them reported. *Look-over:* number 5 is reported, in CritterWatch's own tracker, as JasperFx/CritterWatch#1763, and closed on 2026-12-20. The newest CritterWatch on NuGet is still 2.1.0, which has it. Causes given as "read in the source" were read at `V7.4.1` and not proved by a fix.

### 1. JasperFx/wolverine: an actor's handler that changes two reminders always fails on Marten

With WolverineFx.Marten 7.4.1, a handler that calls `ScheduleReminder` twice fails with `42601: cannot insert multiple commands into a prepared statement`. It is retried and then dead-lettered, so neither the reminders nor the actor's state are saved. `docs/guide/durability/actors.md` shows reminders as something a handler sets freely.

Read in the source: `ApplyActorReminderChanges.ConfigureCommand` writes every change into one command, each with its own semicolon. With one change it works, which may be why no test saw it. *Look-over:* any two changes fail, not only two calls to `ScheduleReminder`. A handler that cancels one reminder and sets another fails the same way, and so does the message that creates an actor with an `[ActorReminder]`, if it sets one more.

Repro: `repro/two-reminders.cs`. It prints:

```text
A handler that sets 1: 1 kept
A handler that sets 2: 0 kept
Dead letter: Open, 42601: cannot insert multiple commands into a prepared statement
```

Suggested: start a new command between two changes.

### 2. JasperFx/wolverine: after a slot moves, new messages overtake those waiting in its queue, on a clean stop too

With global partitioning over PostgreSQL queues, messages that are sent while no node owns a slot wait in the slot's queue. Once the sending node takes the slot, what it sends next goes straight to its companion local queue, and is handled before the older messages are read. Read in the source: `GlobalPartitionedRoute` takes that shortcut as soon as the slot is local, without looking at what still waits.

`actors.md`, line 16, promises an actor its messages "in order", and `partitioning.md` limits that only for a crash. JasperFx/wolverine#4863 and #4862 were about order as well, with other causes, and are closed.

Repro: `repro/overtaken.cs`, one clean stop on Wolverine's own timings. The numbers differ in each run:

```text
Handled 1501 of 1501, 268 of them after a later one
The first of those: 61 came after 329. The order there: 61 62 63 64 65 66 67 68 69 70 71 72
```

Suggested: keep to the queue until the slot's backlog has been read once. If that costs too much, say on both pages that the order is best effort whenever a slot moves. A smaller second cause may need a fix of its own: messages that a stopping node had taken in are handed back, and come after later ones.

### 3. JasperFx/wolverine: a node that stops cleanly is ejected as dead while it drains, and its message runs beside itself

A stopping node ends its health checks before it waits for its handlers. If a handler needs longer than `StaleNodeTimeout`, the leader ejects the node, gives its slot away and releases its messages, and the other node runs the same message while the first run goes on. The actor's version check keeps the second save out, but not what else the handler does. In measure 3 a handler that was given time to finish started three times. It takes a `StaleNodeTimeout` shorter than the drain, and the node must not be the leader. On Wolverine's own timings, 1 minute against 30 s, it should not happen, unless `DrainTimeout` is raised.

Repro: `repro/drained-twice.cs`, a clean stop during 12 s of work, with a `StaleNodeTimeout` of 3 s and `DrainTimeout` as it is. It prints:

```text
Node two had stopped after 12.0 s
starts on node two at +0.0 s
starts on node one at +8.5 s
ends on node two at +12.0 s
ends on node one at +20.5 s
```

Suggested: go on with the health checks until the drain has ended. Or warn at startup when `StaleNodeTimeout` is shorter than `DrainTimeout`.

### 4. JasperFx/ProductSupport: a killed node's "Last health check" says "0s ago" for a minute

CritterWatch 2.1.0. After a node is killed, the Cluster tab goes on showing its last health check as "0s ago", with a green dot, until its agents are moved. The living node beside it says up to 11 s at the same moments. *Look-over:* in two more kills the text went up to 24 s and then back to "0s ago". It went back just as the console sent the page an `agent_health_changed` message that held the dead node's agents beside the living node's. The living node's own report held only its own agents. So it looks as if the console sends its stored results again, and the page takes each arrival as a new check. The dot is as documented, green for 60 s, but the text makes a dead node look healthier than a living one.

Repro: this spike, with `-- hold`. Open `/service/cabs?tab=cluster` at the address it prints, type `kill`, and watch node 1 for a minute.

Suggested: go by the time at which the node itself last reported, and not by when the page got the message.

### 5. JasperFx/ProductSupport: Actor Explorer's "At a glance" says that a service on 2.1.0 needs a newer client

The Actor Explorer opens with "cabs cannot count its actors by type, node and slot: that needs a newer Wolverine.CritterWatch 2.0 on Wolverine 7.0.1 or later". The service is on 2.1.0 and 7.4.1 and announces `actor-summary`, and the API gives the counts. The text stays until someone presses Refresh, and reloading the page brings it back. It looks as if the page decides once, as it opens, before the service's features have reached the browser.

Repro: this spike, with `-- hold`, and `/actors?service=cabs` opened by its address.

Suggested: decide again once the features arrive, and say "loading" until then.

### 6. JasperFx/ProductSupport: an actor's history calls itself complete without the last messages of a node that stopped

In one of three clean stops, the actor had handled 156 messages and its history listed 142, with `partial` false. The missing 14 were handled by the stopping node in its last moment. In the other two stops that node had handled nothing for four seconds, and nothing was missing. So what a node has captured and not yet sent seems to be lost when it stops, and the history doesn't notice.

Repro: this spike, with `-- only 7`, which prints the counts. It takes a message handled just before the stop, so it does not show in every run.

Suggested: send what is captured before the node ends. Or compare with the messages that the service has recorded as handled, and mark the history as partial.

### 7. JasperFx/ProductSupport: docs, the console's side of a database queue is missing

`docs/architecture/transport-channels.md` shows how a service sends its telemetry over PostgreSQL queues. Its "CritterWatch-side configuration" covers HTTP and gRPC, and not that the console needs `ListenToPostgresqlQueue("critterwatch")`. Without that line the console starts, lists no services and logs nothing about it. In a check, 57 messages were waiting in its queue after 25 s.

Repro: this spike, with the environment variable `SPIKE_NO_LISTENER=1` and `-- hold`.

Suggested: add the line to the page, and a warning in the console's log when nothing listens for telemetry.

## Posts

None yet.
