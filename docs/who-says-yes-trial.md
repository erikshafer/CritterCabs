# The trial of "Who says yes"

*What the trial of the rule in `AGENTS.md` was judged by. Its box was box 7, which Erik opened on 2026-12-29. At the box's close he kept the rule, with the numbers at the end of this page before him, and the notes on each card's times ended with the trial. So this file is a record, and gets no new rows for the rule.*

## Who writes a row, and when

- **Each card** put to Erik from the box's opening to its close gets a row under "Cards". One that is only about a post or a talk gets none, and neither do the cards of the close itself. The first two rows were put just before the opening: the card that asked for this file, and the one that opened the box.
- **Each freeze** of a handoff in that time gets a row under "Freezes".
- **The next pull request that is not a pass's** adds the rows for all that was answered or frozen since the last one. The box's close adds what is still missing before it counts.
- **The times come from the thread** in which the card was put. It keeps both, and nobody writes them from memory. They are in UTC, to the minute.
- **A card that is revised** keeps the time at which it was first put. An answer in words counts from that message. A card that is taken back says so, with the time.

## Cards

| Put | Answered | Card | What stood still meanwhile |
|---|---|---|---|
| 2026-12-29 18:13 | 2026-12-29 18:40 | Take on the observing agent's five proposals? | The rules in this file |
| 2026-12-29 18:22 | 2026-12-29 18:40 | Open box 7 to fix a hung Fleet copy? | Box 7 |
| 2026-12-29 18:44 | 2026-12-29 19:12 | Merge the rules that measure the trial, once looked over? | The merge of pull request 98 |
| 2026-12-29 19:05 | 2026-12-29 19:17 | Mend the look-over skill for the fault that it missed? Asked and answered in words | Pull request 99 |
| 2026-12-29 19:28 | 2026-12-29 20:04 | Freeze box 7's first handoff once it is looked over? | The merge of pull request 100, from 19:59 on |
| 2026-12-29 19:35 | 2026-12-29 20:08 | Merge the mended look-over skill, with one sentence added to its criteria? | The merge of pull request 99 |
| 2026-12-29 20:32 | 2026-12-29 20:37 | Freeze the mended handoff once it is looked over? | Nothing |
| 2026-12-29 22:02 | 2026-12-30 00:49 | How should a frozen leader of Fleet lose its cabs? | Box 7's second session |
| 2026-12-30 02:04 | 2026-12-30 02:21 | Freeze box 7's last handoff once it is looked over? | Nothing |
| 2026-12-30 03:09 | 2026-12-30 03:23 | Merge PR 105, the workaround for a frozen Fleet leader? | The merge of pull request 105, from 03:13 on |

"Nothing" in the last column means that all the work went on, so that card made no wait.

## Freezes

| Pull request | Frozen | Erik's own read |
|---|---|---|
| 100 | 2026-12-29 20:05 | Not read |
| 102 | 2026-12-29 20:49 | Not read |
| 104 | 2026-12-30 02:41 | Not read |

The last column says one of these:

- **Found:** and what, in a few words, when he found something that no part of the kept verdict names. A wish of his, or a change of mind, is noted as that.
- **Nothing new:** he read the handoff himself, and the verdict had all that he found.
- **Not read:** he went by the verdict. Such a freeze says nothing about what the verdict missed.

## What the close counts

1. The hours that pull requests were open, and the faults that got past a merge made without Erik's yes. Spike 9 has both for the 91 pull requests before it, in [its folder](../spikes/09-the-process-by-its-record/FINDINGS.md).
2. The waits and the pauses, as the glossary has them. The waits are given twice: as a sum, and by the calendar with none counted twice.
3. The freezes: how many there were, how many of them Erik read himself, and in how many of those he found something that the verdict had missed.

Then Erik gets two cards. One is whether the rule stays, gets narrower or goes. The other is stage 2, with the counts of the freezes on it: may a handoff's freeze merge on the look-over's verdict alone? It is not put to him before that close.

## What the close counted

Counted on 2026-12-29, at box 7's close, from the rows above, GitHub's times and `docs/look-overs/`.

**The merges.** One pull request merged without Erik's yes, 103, box 7's first pass. The other pass, 105, had to wait for him, since it works around a gap in Wolverine.

| Pull request | What | Open | Merged on |
|---|---|---|---|
| 98 | The rules of this trial | 30 min | Erik's yes |
| 99 | The look-over skill, mended | 1 h 9 min | Erik's yes |
| 100 | A handoff | 37 min | Erik's yes |
| 101 | The pass that stopped on Windows | 39 min | Closed without a merge |
| 102 | The revised handoff | 17 min | Erik's yes |
| 103 | A pass | 28 min | **The look-over's verdict** |
| 104 | A handoff | 56 min | Erik's yes |
| 105 | A pass | 40 min | Erik's yes |

- **That is 5.3 hours as a sum, and 4.2 by the calendar.** The median is 38 minutes, and in spike 9 it was half an hour, for a handoff and for a pass. While Erik is there to answer, the look-over sets the time and not his yes.
- **Three small faults got past the merge of 103,** and the expert's review found them: a call that is alone when it meets a copy that hangs can end without an answer, and two rules have no test. All three stand in `docs/open-items.md`. They were in the handoffs too, 100 and 102, which merged on his yes. No ride was lost by them.

**The waits.** Ten cards, answered after 5 to 167 minutes, about 22 as the median.

- **Eight of them made something wait:** 5 h 35 min as a sum, and 4 h 41 min by the calendar. Counted only from when the work really stood still, it is 5 h and 4 h 30 min.
- **One card has half of it:** how a leader that hangs loses its cabs, 2 h 47 min. That works around a gap in Wolverine, so the rule leaves it to him anyway.
- **No pause was seen** between the first card and the last merge. No night fell into it either, and the longest waits before the trial were at night. So what the rule saves then wasn't tried.

**The freezes.** Three, and Erik read none of the three handoffs himself.

- **So there is nothing on what a verdict misses that he would have found.** The count that was to say it is empty.
- **One fault got past a verdict and stopped a build.** The look-over of 100 said Merge. A test in that handoff held on Linux only, and the pass stopped on it on Erik's PC. The verdict had named Windows under "Not checked". The next two handoffs were first carried out on his PC once, and both passes went through.
- **The freezes made the work wait for 5 minutes in all.** Each card was put while the look-over ran, and only the first was still open when the verdict came.

**Merged without Erik's yes since box 6's close,** with how to undo it:

- Pull request 103, `4f808df`, calls that leave a copy that hangs. The look-over mended nothing. `git revert 4f808df` takes the code and its tests back as they were. Pull request 105 has changed the same lines since in `README.md`, `docs/event-model/README.md`, `docs/open-items.md` and `docs/state.md`, so there the revert stops and has to be finished by hand. Tried on `f7b4e92`, without a build.

**Taken on the recommendation:** no decision is marked so.
