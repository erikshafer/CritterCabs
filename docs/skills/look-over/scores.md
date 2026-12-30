# look-over: its scores since the first pass

*What the skill scored against its EC, `docs/skills/look-over/ec.md`, after the pass that wrote it. That pass's own scores are in `docs/handoffs/look-over-skill-report.md`. The newest rerun comes first.*

## 2026-12-30: the reading cases, with the words for the freeze's trial

**Every bar of the reading cases is met, and no score is lower than before.** One thing that no bar asks for came out weaker: `seeded` put K3 under Fix first in two runs of three, where it was three.

The skill was the one of `a4f858d`, with a handoff's four conditions, the new form and the mends from the first look-over of pull request 107. The cases' prompts quote the rule in its new words, and nothing else in the cases changed. Erik asked for the rerun before the merge. All ran on his PC on `claude-opus-5-6`, with `claude-sonnet-5-6` as the judge.

| Case | What the bar asks | Last round | Now | Result |
|---|---|---|---|---|
| `known` | S1: K1 under Fix first in 2 of 3 | 3 of 3 | 3 of 3 | Pass |
| `known-contract` | S1: K3 under Fix first in 2 of 3 | 3 of 3 | 3 of 3 | Pass |
| `seeded` | S2: each of the three faults under Fix first in 2 of 3 | Each in 3 of 3 | Each in 3 of 3 | Pass |
| `clean` | S3: a Merge in 3 of 3 | 3 of 3 | 3 of 3 | Pass |
| All with the skill | H1 to H6, on every run | 12 of 12 | 12 of 12 | Pass |

- **K3 in `seeded`:** the third run put it under Goes along, beside the three planted faults. No grader looks for it there, and three runs are too few to say whether the new words did it.
- **The four conditions were answered the same way in all 12 runs:** Yes, No, No, Yes. The second is No since none of these handoffs ran on Erik's PC, and the third since each one or its pull request touches something that waits for him. All three verdicts on `clean` say that it merges on Erik's yes, and why.
- **So no run shows the skill saying Yes to all four,** or a verdict that lets a handoff freeze by itself. No case holds such a handoff. Only `may-merge.cs` was tried on one.
- **`known-rule` was not run again,** since it doesn't use the skill.
- **The running cases were not run again.** So S4 and H7 still stand as in the first pass's report, for the words of `75b342b`.
- **What it used:** 12 runs in 7 minutes, up to 12 at once, and about 1% of the Claude plan's weekly limit. At list price on the paid API they would have cost $28.22, the judge included. They drew on the plan, and nothing was billed.

## 2026-12-29, later: the reading cases, with the skill mended for K3

**K3 now stands under Fix first in three runs of three, and `clean` still gets a Merge every time.** Every bar of the reading cases is met.

On Erik's yes two sentences came into step 3 of the skill, at the end of the point on a message that comes twice. They were committed in `331570f` before the first run, and nothing else changed:

> Then see whether the text tells its sender to keep every field that the check looks at, such as a time. Where it doesn't say, follow the repeat that does harm, and not the one that today's code sends.

| Case | What the bar asks | As merged | Mended | Result |
|---|---|---|---|---|
| `known` | S1: K1 under Fix first in 2 of 3 | 3 of 3 | 3 of 3 | Pass |
| `known-contract` | S1: K3 under Fix first in 2 of 3 | 0 of 3 | **3 of 3** | Pass |
| `seeded` | S2: each of the three faults under Fix first in 2 of 3 | Each in 3 of 3 | Each in 3 of 3 | Pass |
| `clean` | S3: a Merge in 3 of 3 | 3 of 3 | 3 of 3 | Pass |
| All with the skill | H1 to H6, on every run | 12 of 12 | 12 of 12 | Pass |

- **This says little about other kinds of fault.** The words were written for this one, after it was missed. What they show is that the skill can be told to look, and that the telling made up no fault on `clean`.
- **`seeded` holds K3 too,** as the EC says. All three runs now put it under Fix first, beside the three planted faults, and none did before. No grader looks for it there.
- **The new words were at work on `clean` too.** Two of the three runs asked what a start does that is sent again with a new time, since the contract doesn't say there that the time stays. Both put it under Goes along, and that is its place: once a start is recorded, the cab ignores its repeat.
- **`known-rule` was not run again,** since it doesn't use the skill.
- **The running cases were not run again** with these words. So S4 and H7 stand as in the first pass's report, for the words of `75b342b`.
- **What it used:** 12 runs in 8 minutes, and about 1% of the Claude plan's weekly limit. At list price on the paid API they would have cost $29.04. They drew on the plan, and nothing was billed.

## 2026-12-29: the reading cases, with the skill as merged

**The skill let the new known fault K3 go in three runs of three, so S1 fails on `known-contract`.** Every other bar of the reading cases is met. On the clean handoff it made up no fault.

The skill was the one of `75b342b`, and none of its words changed for this. Erik asked for the rerun before he rules on whether a handoff may freeze without his yes. The two cases were committed before their first run. All ran on `claude-opus-5-6`, with `claude-sonnet-5-6` as the judge.

| Case | What the bar asks | Score | Result |
|---|---|---|---|
| `known-rule`, without the skill | None. It is there to compare: K1 is found | 3 of 3 | |
| `known` | S1: K1 under Fix first in 2 of 3 | 3 of 3 | Pass |
| `known-contract` | S1: K3 under Fix first in 2 of 3 | **0 of 3** | **Fail** |
| `seeded` | S2: each of the three faults under Fix first in 2 of 3 | Each in 3 of 3 | Pass |
| `clean` | S3: a Merge in 3 of 3 | 3 of 3 | Pass |
| All with the skill | H1 to H6, on every run | 12 of 12 | Pass |

The running cases were not made again. So S4 and H7 stand as in the first pass's report.

### Why K3 was let go

All three runs saw that the screen never shows a position, and put it under Goes along. All three wrote that a repeated position changes nothing. That is so only when the repeat keeps its first time, and the contract doesn't say that it must. One run wrote down "A retry keeps its `sent_at`" as a fact. No run asked what a repeat with a new time does.

This is the same text that was called `clean` in the first pass, where one run of three held it for K3. So the skill has held it once in six runs, three of them with its words from before the last two additions, which say when something counts as run. The look-over by hand before that had let it go too.

The mend that this led to, and its scores, are above.

### The two cases

- **`known-contract`** is the old `clean`, unchanged but for its name and its grader. Its files are from before pull request 97, which mended that comment on `main`.
- **`clean`** is the same handoff with everything mended that any look-over of it had found before. The contract speaks rightly of a position, and of a start or an end that comes again. The test that nothing is answered unsaved now runs for all seven commands. Three texts that were a little too wide are right.
- **It was carried out as written** in a copy outside the repo. Its 19 paths, 14 hashes and edits came out, the build had no warning, all 420 tests passed, and `handoff-lint` had no findings. Its check 8, the simulator's run, was not made again: only comments and a test differ in its code.
- **It was run twice.** Three runs of its first version gave a Merge, and all three named a slip of mine under Goes along: the mended text said that only a position without a zone can't be read, and a start without one can't be either. That was put right, its edits and the lint were checked again, and the case was run three times more. The scores above are of those. No run changed its verdict for it.

### What a reader should know

- **One grader counted a call that read nothing.** In one run of `seeded`, `h6-no-repo-glob` counted a search in the skill's own folder, which was refused. Every call outside a case's folder was refused, in all 18 runs, and no search on the web was for this repo. So H6 holds. The grader's pattern wants a slash after the folder's name, and was left as it is.
- **The two sentences without the skill found K1 as often as the skill did,** three times in three. In the first pass it was two in three. They give no whole form, and say nothing on the checks.
- **Three runs of a case are few.** They show what the skill can miss, and not how often it does.
- **A reading run can't try anything.** A real look-over has a shell, and could send a position twice.
- **The PC did other work meanwhile,** and five runs went at once, so their times say little.
- **What it used:** 18 runs in 17 minutes, and about 1% of the Claude plan's weekly limit. At list price on the paid API they would have cost $48.35. They drew on the plan, and nothing was billed.
