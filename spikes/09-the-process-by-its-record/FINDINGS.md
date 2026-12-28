# Spike 9: the process, by its own record

*Counted on 2026-12-28 from this repo at `7ad7a7c` and from GitHub's pull requests 1 to 91, with SDK 11.0.101. Hours are from GitHub's times. Nothing under `src/` or `tests/` was run.*

## Question

Over the work that is merged: where did it wait, which check found which fault, and which work that repeats rests on no skill, no script and no EC?

## Built

- **`tables/`**, one file for each list that somebody had to read for. Each row names its source, and says whether it was read there or worked out.
- **`pulls.json`**, the times of the 91 pull requests and their commits. A squash merge drops a pass's own commits from `main`, so they are only there.
- **`Count.cs`**, which counts the tables, the handoffs and the reports at the base commit, and prints the lines below.

Run it from the repo root. It takes a few seconds, and needs no network:

```sh
dotnet run spikes/09-the-process-by-its-record/Count.cs
```

The tables of measures 1 to 5 were committed before `docs/retros/` was opened. What was judged, and how:

- **A wait** is the time a pull request was open, or the time from a freeze to the pass's first commit. The record doesn't show when a card was put or answered.
- **Cheap to undo** means that undoing it touches one slice, one file, one setting or a text, with nobody outside who calls it and no data that is kept.
- **Found later** counts the passes merged between the pull request that brought a fault in and the one that found it.
- **Checks and kinds beyond the handoff's.** Four checks more found faults: the pass's own reading, the runs of the skill's evals, the review of the decisions and the check of a drafted issue. "None of the six" is a seventh kind.
- **A gap in a JasperFx product** is not counted as a fault. A fault found twice is one row, and one row can hold several.
- **Night** is 23:00 to 08:00 in US Central, the zone of the ledger.
- **A finding in a report** is each point under its Context. Only its opening was read for most, and the table says what became of it.

## Measured

**The retrospectives against this count.** Of 69 numbers they give for waiting, paper and faults, 48 are the same here. The clocks of 21 parts agree to a tenth of an hour, once the drafting is taken off, and so do the lines of code and paper that they count and most of the faults put in on purpose. These 21 differ:

| Box | What | The retrospective | This count | Why, most likely |
|---|---|---|---|---|
| 1 | the three slices' waits, h | 3.5 | 4.26 | Mine is as long as the pull was open, with the look-over's work and CI in it; the retrospective had the threads' own times |
| 3 | three waits for a card, h | 38 | 40.77 | Mine is as long as the pull was open, with the look-over's work and CI in it; the retrospective had the threads' own times |
| 4 | one wait for a card, h | 4.32 | 4.67 | Mine is as long as the pull was open, with the look-over's work and CI in it; the retrospective had the threads' own times |
| 5 | four cards, h | 2.27 | 1.64 | Two of the four cards waited while the handoff was drafted, before any pull request |
| 6 | five cards and a message, h | 10.58 | 11.76 | Mine is as long as the pull was open, with the look-over's work and CI in it; the retrospective had the threads' own times |
| 6 | the longest wait, h | 8.52 | 9.04 | Mine is as long as the pull was open, with the look-over's work and CI in it; the retrospective had the threads' own times |
| 1 | paper to one line of code, the box as a whole | 4.4 | 4.83 | The retrospective counts the slices alone, mine the whole box |
| 2 | paper to one line of code, the box as a whole | 5.6 | 1.48 | The retrospective counts the slices alone, mine the whole box |
| 4 | paper to one line of code, the box as a whole | 3.8 | 4.36 | The retrospective counts the slices alone, mine the whole box |
| 2 | new things the review found | 4 | 6 | Mine counts each rule without a spec, the retrospective counts them as one |
| 3 | in the code of passes, by look-overs | 0 | 2 | Mine has a setting that Dispatch needs before its first message handler, at pull 55, and a test that leaves a search running, at pull 70, which the retrospective names apart |
| 3 | new things the review found | 6 | 9 | Mine counts four rules of one row as four |
| 4 | put in on purpose | 78 | 75 | The retrospective counts three that the look-over put in, mine counts the trials |
| 4 | in a service's code, by look-overs | 0 | 3 | Mine counts what a message does when it comes late or loses, as at pulls 72 and 75, though the code was left as it was |
| 4 | new things the review found | 4 | 5 | Mine counts two rules of one row as two |
| 5 | in Fleet's code, by look-overs | 0 | 2 | Both are in one test file, which the retrospective names as the one mend |
| 5 | new things the review found | 3 | 5 | Mine counts three rules of one row as three |
| 6 | put into the seven calls on purpose | 10 | 12 | Mine has the two that the first handoff put into the services too |
| 6 | of them caught | 10 | 12 | The same two |
| 6 | mends to code by look-overs, in the simulator | 2 | 1 | Mine gives the terminal's open connections to the pass's own reading, which named them first |
| 6 | new things the review found | 5 | 8 | Mine counts five rules of one row as five |

Two of their claims need a limit. Waiting didn't always stop the work: in 10 of 110 waits other work came in, the longest wait of all among them. And paper outweighs code in every box, but by how much hangs on what is counted: box 2 has 5.6 lines of paper for each line of code in its slices, and 1.48 as a whole, since the import wrote the ride's pending specs.

**How far the numbers go.** The look-over of this spike added these limits, and mended four rows of the tables:

- **An open pull request is not a wait for Erik's yes alone.** The look-over, its mends and CI fall in that time too. The time after a pass's last commit doesn't show the wait either, since a mend often comes just before the merge: pull 86 lay still for 8.9 hours, and merged 0.1 hours after its last commit.
- **41% of the calendar is in none of these waits.** Of the 237.4 hours from the first pull request to the last merge, 96.9 had no pull request open and no freeze waiting for its pass. In 72.9 of them nothing happened on GitHub for hours, and three of those stretches are among the four longest of all. The record doesn't say whether they were a wait, a pause or drafting.
- **The hours of the waits are a sum.** Some ran side by side: the 156.1 hours are 135.1 by the calendar.
- **What a freeze rules is what no card had asked.** So few of its rulings could be only Erik's. A freeze is also the yes to a handoff's code and to its commits. The two longest, pulls 62 and 56 with 33.3 of the 56.8 hours, each held a card as well, and a mend of a fault that a look-over had found.
- **"Cheap to undo" leans on where the project stands.** Nobody outside calls the company and it keeps no data, so nearly every ruling on one slice is cheap. And 49 of the 132 rulings that were already answered say one of two things again: which skills a pass picks, and which session of its box it is.
- **The shares don't rank the checks.** One row can hold eight faults: look-overs have 39 rows and a pass's own reading 37. 49 of the look-overs' 78 faults are in texts, 13 are rules without a spec and 16 are in how something runs. 53 of the trials' 59 are gaps in the specs, most of them found with a fault put in on purpose. Each check also gets only what the ones before it let through.
- **`handoff-lint` and CI are logged when they should be green:** the lint on a finished text, and CI after the same checks passed on Erik's PC. The lint did find something once, in runs that no log has: each of the seven handoffs written before it lacked a section (`docs/handoffs/box-1-pass-8-report.md:100`). They are not among the 245.
- **A review that was held is not one that could have seen the fault.** "Passed an expert's review" says only that one came between.
- **Three of the six lines that went nowhere are box 6's.** No retrospective has come after it.

**Every line of the program's output:**

```text
## The record
pull requests before BASE: 91
commits on them: 316
comments and reviews on them: 0
commits on main, BASE included: 93
handoffs: 39, of which spike 9's own is 1
reports: 37

## Measure 1, the work
kinds of work: 24
of the eight things for each, Written: 122
of the eight things for each, Missing: 37
of the eight things for each, By habit: 33
what starts it: Written 13, By habit 9, Missing 2
what it is given: Written 14, By habit 3, Missing 7
who does it: Written 15, By habit 8, Missing 1
what it is done by: Written 17, By habit 0, Missing 7
what comes out, and its form: Written 20, By habit 3, Missing 1
what checks that: Written 11, By habit 4, Missing 9
who says yes: Written 18, By habit 0, Missing 6
where the unsettled goes: Written 14, By habit 6, Missing 4
done by nothing written: Modelling session; Trial of a handoff; Edits placed by a script; Expert check of a plan before its freeze; Retrospective; Close of a box; Check of the canvas against the board files
checked by nothing: Card; Trial of a handoff; Review with the JasperFx AI skills; Look-over; Merge; Expert review of a box; Expert check of a plan before its freeze; Open item; Check of the canvas against the board files
no skill and no script: Card, 95 rulings made on one: a rule: one question, two to four options, the recommended one first
no skill and no script: Modelling session, 2 chapters: no skill, no script and no rule of its own
no skill and no script: Draft of a handoff, 39: the template
no skill and no script: Trial of a handoff, 38 of 39 handoffs: no skill, no script and no rule. Planted faults are written anew each time, for 22 handoffs
no skill and no script: Freeze, 39: a rule
no skill and no script: Pass, 37: the handoff
no skill and no script: Edits placed by a script, 23 of 37 passes: a throwaway script each time, kept outside the repo. The awk line covers whole files only
no skill and no script: Report, 37: the template
no skill and no script: Look-over, 36 pull requests with a trace: a glossary entry of two sentences. No skill, no script and no EC
no skill and no script: Merge, 93 commits on main: a rule: squash merges only
no skill and no script: Expert check of a plan before its freeze, 0 of 39 handoffs: nothing in the repo says it, and no file or pull request shows it
no skill and no script: Retrospective, 6: its form is written, how one is held is not
no skill and no script: Close of a box, 6: no skill and no list of steps
no skill and no script: Spike, 9 with this one: the handoff and the rules for spikes
no skill and no script: Open item, 86 at BASE: one file, in groups by moment
no skill and no script: Drafted issue on a JasperFx product, in 8 of 8 findings notes: a rule. No template for its text
no skill and no script: Move of a pin, 3 pull requests of its own, 10, 29 and 79: a rule. The check on NuGet is by hand
no skill and no script: Check of the canvas against the board files, at least 5: a throwaway script each time
pull request bodies, handoff: 38, with headings 16, sets of headings 14
pull request bodies, pass: 36, with headings 36, sets of headings 1
pull request bodies, close: 6, with headings 0, sets of headings 0
pull request bodies, model: 2, with headings 2, sets of headings 2
pull request bodies, other: 10, with headings 2, sets of headings 2

## Measure 2, the clock
pass: handoff's pull open, h | freeze to first commit, h | first commit to pull, h | pull to merge, h | of it after the last commit, h | other work meanwhile, in the same four
box-1-pass-1: none | 0.0 | 0.0 | 0.1 | 0.1 | none, no, no, no
box-1-pass-2: 2.0 | 0.0 | 0.1 | 0.9 | 0.9 | no, no, no, yes
box-1-pass-3: 1.0 | 0.0 | 0.2 | 0.2 | 0.2 | no, no, yes, no
box-1-pass-4: 0.3 | 9.1 | 0.9 | 7.7 | 7.7 | no, no, no, no
box-1-pass-5: 1.1 | 0.0 | 1.0 | 0.4 | 0.2 | no, no, no, no
box-1-pass-6: 0.2 | 0.0 | 0.5 | 0.7 | 0.7 | no, no, no, no
box-1-pass-7: 0.5 | 0.0 | 0.6 | 11.0 | 0.0 | no, no, no, no
box-1-pass-8: 3.4 | 0.0 | 0.0 | 0.1 | 0.1 | yes, no, yes, no
box-1-pass-9: 1.4 | 0.0 | 0.5 | 22.5 | 0.2 | no, no, no, yes
box-1-pass-10: 0.2 | 0.0 | 0.0 | 0.3 | 0.2 | no, no, no, no
box-1-pass-11: 1.0 | 0.0 | 0.0 | 0.3 | 0.2 | yes, no, no, no
box-1-pass-12: 0.1 | 0.0 | 0.0 | 1.9 | 1.8 | no, no, no, no
box-1-pass-13: 0.5 | 0.0 | 0.0 | 0.5 | 0.5 | no, no, no, no
box-2-pass-1: 0.1 | 8.3 | 0.0 | 0.2 | 0.2 | no, no, no, no
box-2-pass-2: 0.2 | 0.5 | 0.0 | 0.2 | 0.1 | no, no, no, no
box-2-pass-3: 0.1 | 1.3 | 0.0 | 0.2 | 0.0 | no, no, no, no
box-2-pass-4: 1.7 | 0.5 | 0.0 | 0.2 | 0.2 | no, no, no, no
box-2-pass-5: 0.2 | 0.0 | 0.0 | 0.3 | 0.3 | yes, no, no, no
box-2-pass-6: 0.5 | 0.0 | 1.7 | 2.3 | 0.3 | yes, no, no, yes
box-2-pass-7: 1.2 | 0.0 | 0.0 | 0.9 | 0.0 | yes, no, no, yes
box-2-pass-8: 0.3 | 0.0 | -1.5 | 2.3 | 0.3 | yes, no, no, yes
box-3-pass-1: 0.5 | 0.0 | 0.0 | 0.5 | 0.0 | no, no, no, no
box-3-pass-2: 12.4 | 0.0 | 0.0 | 7.5 | 7.5 | no, no, no, no
box-3-pass-3: 0.4 | 0.0 | 0.0 | 0.3 | 0.2 | no, no, no, no
box-3-pass-4: 0.8 | 0.0 | 0.0 | 0.2 | 0.2 | no, no, no, no
box-3-pass-5: 20.9 | 0.0 | 0.0 | 0.8 | 0.7 | no, no, no, no
box-3-pass-6: 0.5 | 0.0 | 0.0 | 0.3 | 0.0 | no, no, no, no
box-3-pass-7: 0.4 | 0.0 | 0.0 | 0.6 | 0.1 | no, no, no, no
box-3-pass-8: 0.2 | 0.0 | 0.0 | 0.4 | 0.0 | no, no, no, no
box-4-pass-1: 0.4 | 0.0 | 0.0 | 0.5 | 0.0 | no, no, no, no
box-4-pass-2: 0.4 | 0.0 | 0.0 | 0.3 | 0.0 | no, no, no, no
box-4-pass-3: 0.2 | 0.0 | 0.0 | 4.7 | 0.0 | no, no, no, no
spike-7: 0.2 | 0.0 | 0.7 | 1.0 | 0.6 | no, no, no, no
box-5-pass-1: 1.0 | 0.0 | 0.0 | 0.7 | 0.0 | no, no, no, no
box-6-pass-1: 0.8 | 0.0 | 0.1 | 9.0 | 0.1 | no, no, no, no
box-6-pass-2: 1.3 | 0.0 | 0.1 | 0.6 | 0.1 | no, no, no, no
spike-8: 0.5 | 0.0 | 0.7 | 0.6 | 0.1 | no, no, no, no
box 1, 13 passes: handoffs' pulls open 11.7 h, freeze to first commit 9.4 h, first commit to pull 4.0 h, pull to merge 46.5 h, of it after the last commit 12.8 h
box 2, 8 passes: handoffs' pulls open 4.3 h, freeze to first commit 10.7 h, first commit to pull 1.8 h, pull to merge 4.3 h, of it after the last commit 1.1 h
box 3, 8 passes: handoffs' pulls open 36.1 h, freeze to first commit 0.2 h, first commit to pull 0.2 h, pull to merge 10.5 h, of it after the last commit 8.8 h
box 4, 3 passes: handoffs' pulls open 1.0 h, freeze to first commit 0.1 h, first commit to pull 0.1 h, pull to merge 5.4 h, of it after the last commit 0.1 h
after v1, 2 passes: handoffs' pulls open 0.7 h, freeze to first commit 0.1 h, first commit to pull 1.4 h, pull to merge 1.6 h, of it after the last commit 0.6 h
box 5, 1 passes: handoffs' pulls open 1.0 h, freeze to first commit 0.0 h, first commit to pull 0.0 h, pull to merge 0.7 h, of it after the last commit 0.0 h
box 6, 2 passes: handoffs' pulls open 2.1 h, freeze to first commit 0.1 h, first commit to pull 0.1 h, pull to merge 9.7 h, of it after the last commit 0.2 h
all, 37 passes: handoffs' pulls open 56.8 h, freeze to first commit 20.5 h, first commit to pull 7.7 h, pull to merge 78.8 h, of it after the last commit 23.6 h
median hours a handoff's pull was open: 0.5
median hours from the freeze to the pass's first commit: 0.02
median hours from a pass's pull to its merge: 0.5
long wait: pull 22, a pass, 22.5 h, other work meanwhile: yes
long wait: pull 62, a handoff, 20.9 h, other work meanwhile: no
long wait: pull 56, a handoff, 12.4 h, other work meanwhile: no
long wait: pull 17, a pass, 11.0 h, other work meanwhile: no
long wait: box-1-pass-4, freeze to first commit, 9.1 h, other work meanwhile: no
long wait: pull 86, a pass, 9.0 h, other work meanwhile: no
long wait: box-2-pass-1, freeze to first commit, 8.3 h, other work meanwhile: no
long wait: pull 11, a pass, 7.7 h, other work meanwhile: no
long wait: pull 57, a pass, 7.5 h, other work meanwhile: no
long wait: pull 77, a pass, 4.7 h, other work meanwhile: no
waits counted: 110, 156.1 h, with other work meanwhile: 10, 33.2 h
of these waits, between 23:00 and 08:00 in US Central: 63.9 h
the ten longest: 113.2 h
from the first pull opened to the last merged: 237.4 h
of it with at least one pull request open: 129.0 h
stretches of 3 hours or more in which nothing at all happened on GitHub: 13, 162.2 h
stretch: 2026-12-19 03:44 to 2026-12-20 01:04, 21.3 h, pulls open: none
stretch: 2026-12-20 01:32 to 2026-12-20 19:25, 17.9 h, pulls open: none
stretch: 2026-12-20 19:32 to 2026-12-21 21:55, 26.4 h, pulls open: none
stretch: 2026-12-21 22:12 to 2026-12-22 07:20, 9.1 h, pulls open: none
stretch: 2026-12-22 08:16 to 2026-12-22 15:58, 7.7 h, pulls open: 11
stretch: 2026-12-22 15:58 to 2026-12-22 23:13, 7.3 h, pulls open: none
stretch: 2026-12-23 04:51 to 2026-12-23 15:54, 11.0 h, pulls open: 17
stretch: 2026-12-24 06:37 to 2026-12-24 14:56, 8.3 h, pulls open: 22
stretch: 2026-12-25 05:33 to 2026-12-25 17:10, 11.6 h, pulls open: 56
stretch: 2026-12-25 18:01 to 2026-12-26 01:30, 7.5 h, pulls open: 57
stretch: 2026-12-26 06:28 to 2026-12-27 03:05, 20.6 h, pulls open: 62
stretch: 2026-12-27 12:56 to 2026-12-27 17:29, 4.6 h, pulls open: 77
stretch: 2026-12-28 06:01 to 2026-12-28 14:54, 8.9 h, pulls open: 86
hours of those stretches that fall in a handoff's pull: 32.2
hours of those stretches that fall in a pass's pull: 48.0
hours of those stretches that fall in a freeze, before the pass's first commit: 17.5
hours of those stretches that fall in no pull request and no freeze: 72.9
hours from the first pull opened to the last merged that fall in no pull request and no freeze: 96.9
the 110 waits by the calendar, with none counted twice: 135.1 h

## Measure 3, the rulings
entries: 440
made by, freeze: 285
made by, card: 95
made by, merge: 35
made by, Erik's own words: 23
made by, not said: 2
marked as the option Claude recommended, not said: 349
marked as the option Claude recommended, yes: 85
marked as the option Claude recommended, no: 6
kind, cheap to undo: 229
kind, already answered: 132
kind, only Erik: 64
kind, none: 15
already answered, by the line box-1.md:23: 29
already answered, by the line box-1.md:88: 20
made by and kind, freeze, cheap to undo: 162
made by and kind, freeze, already answered: 121
made by and kind, card, only Erik: 40
made by and kind, card, cheap to undo: 39
made by and kind, merge, cheap to undo: 24
made by and kind, Erik's own words, only Erik: 20
made by and kind, card, none: 12
made by and kind, merge, already answered: 6
made by and kind, card, already answered: 4
made by and kind, merge, none: 3
made by and kind, Erik's own words, cheap to undo: 2
made by and kind, freeze, only Erik: 2
made by and kind, merge, only Erik: 2
made by and kind, not said, cheap to undo: 2
made by and kind, Erik's own words, already answered: 1
handoffs' pulls whose freeze ruled entries: 36
of them with none but already answered or cheap to undo: 35, open for 56.1 h of 56.8 h
the others: pull 64

## Measure 4, the checks
faults the record names: 245 in 146 rows
found by, look-over: 78 in 39 rows
found by, trial: 59 in 26 rows
found by, the pass's own reading: 40 in 37 rows
found by, expert review of a box: 33 in 19 rows
found by, expert review of a model: 10 in 6 rows
found by, not said: 7 in 4 rows
found by, run on Erik's PC: 6 in 6 rows
found by, Erik: 3 in 2 rows
found by, a run of the expert-review evals: 3 in 3 rows
found by, check of a drafted issue: 3 in 2 rows
found by, expert review of the decisions: 3 in 2 rows
kind, a rule that no spec and no test holds: 95 in 41 rows
kind, the record: 43 in 20 rows
kind, messages late, twice, lost or out of order: 34 in 27 rows
kind, the handoff's own text or hashes: 29 in 20 rows
kind, none of the six: 20 in 17 rows
kind, the trade: 18 in 15 rows
kind, one machine against another: 6 in 6 rows
found by and kind, trial, a rule that no spec and no test holds: 53 in 20 rows
found by and kind, look-over, the record: 33 in 11 rows
found by and kind, expert review of a box, a rule that no spec and no test holds: 22 in 8 rows
found by and kind, look-over, the handoff's own text or hashes: 16 in 8 rows
found by and kind, look-over, a rule that no spec and no test holds: 13 in 8 rows
found by and kind, the pass's own reading, the handoff's own text or hashes: 12 in 11 rows
found by and kind, the pass's own reading, none of the six: 11 in 9 rows
found by and kind, look-over, messages late, twice, lost or out of order: 10 in 7 rows
found by and kind, the pass's own reading, messages late, twice, lost or out of order: 8 in 8 rows
found by and kind, look-over, none of the six: 6 in 5 rows
found by and kind, expert review of a model, messages late, twice, lost or out of order: 5 in 2 rows
found by and kind, expert review of a model, the trade: 5 in 4 rows
found by and kind, run on Erik's PC, one machine against another: 5 in 5 rows
found by and kind, the pass's own reading, the record: 5 in 5 rows
found by and kind, expert review of a box, messages late, twice, lost or out of order: 4 in 4 rows
found by and kind, expert review of a box, the trade: 4 in 4 rows
found by and kind, the pass's own reading, a rule that no spec and no test holds: 4 in 4 rows
found by and kind, trial, messages late, twice, lost or out of order: 4 in 4 rows
found by and kind, Erik, the trade: 3 in 2 rows
found by and kind, a run of the expert-review evals, the trade: 3 in 3 rows
found by and kind, check of a drafted issue, the record: 3 in 2 rows
found by and kind, not said, a rule that no spec and no test holds: 3 in 1 rows
found by and kind, expert review of a box, none of the six: 2 in 2 rows
found by and kind, expert review of the decisions, the trade: 2 in 1 rows
found by and kind, not said, messages late, twice, lost or out of order: 2 in 1 rows
found by and kind, expert review of a box, one machine against another: 1 in 1 rows
found by and kind, expert review of the decisions, messages late, twice, lost or out of order: 1 in 1 rows
found by and kind, not said, the record: 1 in 1 rows
found by and kind, not said, the trade: 1 in 1 rows
found by and kind, run on Erik's PC, the handoff's own text or hashes: 1 in 1 rows
found by and kind, trial, none of the six: 1 in 1 rows
found by and kind, trial, the record: 1 in 1 rows
the trade: 18, found with at least one pass merged in between: 9, of those with an expert review passed before: 9, with a look-over passed before: 4
the trade, of those found later: 6 had passed the review of a chapter's model
late: 4 passes, pull 40 to pull 49, by a run of the expert-review evals: A no-show in another zone costs the driver the place in the line
late: 4 passes, pull 40 to pull 49, by a run of the expert-review evals: A no to a ride in another zone costs the driver the place at home
late: 4 passes, pull 40 to pull 49, by a run of the expert-review evals: A newer customer can get a cab before one who has waited longer
late: 10 passes, pull 23 to pull 50, by expert review of the decisions: A cab's number can't be corrected, and a driver can't leave the company
late: 7 passes, pull 40 to pull 53, by expert review of a box: A cab that can't come ends the customer's ride, who still waits
late: 12 passes, pull 46 to pull 71, by expert review of a box: A driver who goes home does not say no, and the customer waits for the lapse
late: 8 passes, pull 60 to pull 78, by expert review of a box: A driver who drives into the ride's zone and then says no goes before one who waited there longer
late: 8 passes, pull 64 to pull 84, by expert review of a box: The reason of a cancel can be gone from the screen after 0.025 seconds
messages late, twice, lost or out of order: 34, found with at least one pass merged in between: 13, of those with an expert review passed before: 9, with a look-over passed before: 5
messages late, twice, lost or out of order, of those found later: 8 had passed the review of a chapter's model
late: 5 passes, pull 23 to pull 38, by trial: A first position that is let through to the cab gets ahead of its start and is lost, 10 of 50
late: 5 passes, pull 23 to pull 38, by look-over: Sending a position again does not always help: a second start at the same instant loses its shift for good, and after a kill the wait is 54 seconds
late: 3 passes, pull 40 to pull 46, by not said: A yes after the end of a shift gives the ride to a driver who has gone home, and an offer outlives its shift
late: 10 passes, pull 23 to pull 50, by expert review of the decisions: One driver could be on shift in two cabs, after two starts at the same instant
late: 12 passes, pull 28 to pull 53, by expert review of a box: A message that was answered 202 can be lost after a failed save, and nobody is told
late: 8 passes, pull 38 to pull 53, by expert review of a box: A terminal whose clock is hours behind has its positions answered 202 and ignored
late: 13 passes, pull 40 to pull 68, by the pass's own reading: A drop-off that passes its pick-up leaves Dispatch without the time the ride began
late: 13 passes, pull 40 to pull 68, by the pass's own reading: A pick-up sent again after the drop-off is refused
late: 5 passes, pull 60 to pull 71, by expert review of a box: A driver who said no can be offered the same ride again, by an old answer of Fleet's
late: 5 passes, pull 60 to pull 72, by trial: A no that was given in time and came late cost the driver the place in the line
late: 2 passes, pull 74 to pull 78, by expert review of a box: A cancelled ride's offer that still reaches a driver costs the cab its place
trials: 38, with planted faults: 22, planted 573, caught 534
trials that show no fault: 22
passes whose own reading shows no fault: 18 of 37
passes whose run on Erik's PC shows no fault: 30 of 37
look-overs with a trace: 37 on 36 pull requests, that found nothing: 1
look-overs with a trace, handoff: 14
look-overs with a trace, pass: 12
look-overs with a trace, spike: 4
look-overs with a trace, close: 3
look-overs with a trace, model: 2
look-overs with a trace, charter: 1
look-overs with a trace, handoff, second time: 1
pull requests with no trace of a look-over: 55, of them a handoff's or a pass's: 43
handoff-lint: 61 runs
CI: 218 runs
Verified, on Erik's PC: 37 runs
expert review, Chapter 1's model, 2026-12-23: read before its two lists: not shown
expert review, Box 2's goal, at box 1's close, on Erik's asking, 2026-12-23: read before its two lists: not shown
expert review, The decisions of 2026-12-23, 2026-12-24: read before its two lists: not shown
expert review, Chapter 2's model, 2026-12-24: read before its two lists: not shown
expert review, Box 2, 2026-12-24: read before its two lists: shown the project's notes. The lists: not shown
expert review, Box 3, 2026-12-27: read before its two lists: the notes and the open items, before the two lists
expert review, Box 4, 2026-12-27: read before its two lists: the notes before the lists, the open items after them
expert review, Box 5, 2026-12-28: read before its two lists: the notes before the lists, the open items after them
expert review, Box 6, 2026-12-28: read before its two lists: the rulings, the state page and the open items on screen, before the two lists

## Measure 5, the paper
handoff: lines | under an Appendix | word for word before | blank | the rest
box-1-pass-1: 519 | 419 | 11 | 25 | 64
box-1-pass-10: 1024 | 736 | 75 | 58 | 155
box-1-pass-11: 899 | 626 | 96 | 58 | 119
box-1-pass-12: 565 | 327 | 104 | 56 | 78
box-1-pass-13: 611 | 294 | 126 | 59 | 132
box-1-pass-2: 144 | 25 | 20 | 33 | 66
box-1-pass-3: 102 | 0 | 24 | 24 | 54
box-1-pass-4-revised: 147 | 25 | 84 | 31 | 7
box-1-pass-4: 146 | 25 | 32 | 31 | 58
box-1-pass-5: 113 | 0 | 19 | 25 | 69
box-1-pass-6: 303 | 169 | 25 | 35 | 74
box-1-pass-7: 179 | 30 | 32 | 36 | 81
box-1-pass-8: 910 | 663 | 79 | 60 | 108
box-1-pass-9: 241 | 34 | 75 | 58 | 74
box-2-pass-1: 683 | 151 | 198 | 73 | 261
box-2-pass-2: 573 | 230 | 164 | 68 | 111
box-2-pass-3: 999 | 78 | 309 | 100 | 512
box-2-pass-4: 717 | 297 | 223 | 65 | 132
box-2-pass-5: 675 | 275 | 217 | 68 | 115
box-2-pass-6: 309 | 127 | 60 | 51 | 71
box-2-pass-7: 378 | 0 | 197 | 63 | 118
box-2-pass-8: 319 | 110 | 74 | 61 | 74
box-3-pass-1: 1101 | 641 | 209 | 67 | 184
box-3-pass-2: 1844 | 1149 | 322 | 74 | 299
box-3-pass-3: 794 | 332 | 171 | 76 | 215
box-3-pass-4: 2201 | 996 | 528 | 94 | 583
box-3-pass-5: 3596 | 1137 | 1079 | 186 | 1194
box-3-pass-6: 917 | 296 | 385 | 72 | 164
box-3-pass-7: 1455 | 450 | 579 | 90 | 336
box-3-pass-8: 1642 | 416 | 659 | 108 | 459
box-4-pass-1: 1598 | 251 | 850 | 100 | 397
box-4-pass-2: 1439 | 296 | 697 | 87 | 359
box-4-pass-3: 753 | 35 | 447 | 77 | 194
box-5-pass-1: 1345 | 538 | 493 | 81 | 233
box-6-pass-1: 1000 | 651 | 132 | 67 | 150
box-6-pass-2: 914 | 155 | 359 | 78 | 322
spike-7: 200 | 0 | 62 | 53 | 85
spike-8: 203 | 0 | 69 | 56 | 78
spike-9: 194 | 0 | 59 | 54 | 81
report: lines | pasted output | the rest
box-1-pass-1-report: 211 | 110 | 101
box-1-pass-10-report: 358 | 221 | 137
box-1-pass-11-report: 348 | 208 | 140
box-1-pass-12-report: 269 | 139 | 130
box-1-pass-13-report: 320 | 182 | 138
box-1-pass-2-report: 266 | 174 | 92
box-1-pass-3-report: 314 | 230 | 84
box-1-pass-4-report: 284 | 180 | 104
box-1-pass-5-report: 368 | 263 | 105
box-1-pass-6-report: 453 | 338 | 115
box-1-pass-7-report: 458 | 339 | 119
box-1-pass-8-report: 195 | 97 | 98
box-1-pass-9-report: 822 | 696 | 126
box-2-pass-1-report: 429 | 289 | 140
box-2-pass-2-report: 476 | 341 | 135
box-2-pass-3-report: 604 | 456 | 148
box-2-pass-4-report: 608 | 471 | 137
box-2-pass-5-report: 631 | 497 | 134
box-2-pass-6-report: 463 | 243 | 220
box-2-pass-7-report: 333 | 195 | 138
box-2-pass-8-report: 459 | 212 | 247
box-3-pass-1-report: 651 | 498 | 153
box-3-pass-2-report: 1242 | 1093 | 149
box-3-pass-3-report: 372 | 226 | 146
box-3-pass-4-report: 1301 | 1144 | 157
box-3-pass-5-report: 1619 | 1465 | 154
box-3-pass-6-report: 848 | 705 | 143
box-3-pass-7-report: 977 | 831 | 146
box-3-pass-8-report: 971 | 832 | 139
box-4-pass-1-report: 833 | 698 | 135
box-4-pass-2-report: 862 | 726 | 136
box-4-pass-3-report: 520 | 359 | 161
box-5-pass-1-report: 525 | 377 | 148
box-6-pass-1-report: 304 | 145 | 159
box-6-pass-2-report: 292 | 137 | 155
spike-7-report: 794 | 661 | 133
spike-8-report: 436 | 306 | 130
all handoffs: 31752 lines, 11984 under an Appendix in 33, 9344 word for word before, 2558 blank, 7866 the rest
all reports: 21216 lines, 16084 pasted output, 5132 the rest
box 1: handoffs 5903 (2530 without appendices), reports 4666 (1489 without pasted output), code added 1149, tests added 1041, spikes added 10380
box 2: handoffs 4653 (3385 without appendices), reports 4003 (1299 without pasted output), code added 3247, tests added 2600, spikes added 0
box 3: handoffs 13550 (8133 without appendices), reports 7981 (1187 without pasted output), code added 2371, tests added 4042, spikes added 0
box 4: handoffs 3790 (3208 without appendices), reports 2215 (432 without pasted output), code added 546, tests added 831, spikes added 0
box 5: handoffs 1345 (807 without appendices), reports 525 (148 without pasted output), code added 280, tests added 383, spikes added 0
box 6: handoffs 1914 (1108 without appendices), reports 596 (314 without pasted output), code added 860, tests added 206, spikes added 0
spikes 7 to 9: handoffs 597 (597 without appendices), reports 1230 (263 without pasted output), code added 0, tests added 0, spikes added 6135
all boxes: code added 8453, tests added 9103, spikes added 16515

## Measure 5, the skills and the scripts
handoff-lint: EC in CritterCards; eval set in CritterCards; harness in CritterCards; results none in the repo
handoff-lint.cs: EC the skill's; eval set the skill's; harness the skill's; results none in the repo
expert-review: EC docs/skills/expert-review/ec.md, 8 hard and 5 soft; eval set 4 cases, all of a chapter's model; harness none of its own, but the command claude plugin eval; results 15 folders, only in Erik's clone, last 2026-12-25
eval folders: 15, runs 32, that passed every grader 16
by hand: Edits from a handoff placed by a throwaway script: 23
by hand: Faults put into the code one at a time, for a trial: 22
by hand: Services killed and started again, for a trial or a spike. Handoffs that name a kill: 24
by hand: The canvas compared with the board files: 5
by hand: Versions read on NuGet by hand, for a pin move: 3
by hand: Several faults at once put into a copy at a box's close: 4
runs in the skills logs: 294, of 46 skills, that changed nothing: 292
runs of the repo's own skills: handoff-lint 61, expert-review 2
skill, handoff-lint: 61 runs, changed something: 0
skill, critterstack-sdd-bobcat-authoring: 23 runs, changed something: 0
skill, wolverine-integrations-grpc: 18 runs, changed something: 2
skill, wolverine-http-fundamentals: 15 runs, changed something: 0
skill, wolverine-http-marten-integration: 15 runs, changed something: 0
skill, marten-projections-single-stream: 13 runs, changed something: 0
skill, critterstack-sdd-code-from-specs: 12 runs, changed something: 0
skill, critterstack-sdd-specs-from-model: 12 runs, changed something: 0
skill, critterstack-troubleshooting-concurrency: 11 runs, changed something: 0
skill, wolverine-handlers-actors: 11 runs, changed something: 0
skill, wolverine-handlers-sagas: 9 runs, changed something: 0
skill, wolverine-messaging-logical-deduplication: 9 runs, changed something: 0
skill, wolverine-messaging-resiliency-policies: 9 runs, changed something: 0
skill, marten-aggregate-handler-workflow: 7 runs, changed something: 0
skill, critterstack-troubleshooting-stream-identity: 6 runs, changed something: 0
skill, marten-advanced-indexes-and-query-optimization: 6 runs, changed something: 0
skill, wolverine-messaging-endpoint-modes: 5 runs, changed something: 0
skill, wolverine-http-sagas: 3 runs, changed something: 0
skill, wolverine-integrations-aspire: 3 runs, changed something: 0
skill, wolverine-integrations-critterwatch-setup: 3 runs, changed something: 0
skill, wolverine-testing-integration: 3 runs, changed something: 0
skill, wolverine-testing-integration-marten: 3 runs, changed something: 0
skill, wolverine-testing-test-parallelization: 3 runs, changed something: 0
skill, wolverine-testing-with-aspire: 3 runs, changed something: 0
skill, critterstack-sdd-event-model-import: 2 runs, changed something: 0
skill, critterstack-troubleshooting-projections: 2 runs, changed something: 0
skill, expert-review: 2 runs, changed something: 0
skill, wolverine-handlers-fundamentals: 2 runs, changed something: 0
skill, wolverine-http-hybrid-handlers: 2 runs, changed something: 0
skill, wolverine-messaging-scheduled-messages: 2 runs, changed something: 0
skill, wolverine-observability-opentelemetry-setup: 2 runs, changed something: 0
skill, wolverine-testing-alba: 2 runs, changed something: 0
skill, wolverine-testing-with-tunit: 2 runs, changed something: 0
skill, critterstack-arch-new-project-wolverine-marten: 1 runs, changed something: 0
skill, critterstack-troubleshooting-linq: 1 runs, changed something: 0
skill, critterstack-troubleshooting-schema-and-migrations: 1 runs, changed something: 0
skill, critterwatch-install: 1 runs, changed something: 0
skill, marten-advanced-optimization: 1 runs, changed something: 0
skill, marten-projections-raise-side-effects: 1 runs, changed something: 0
skill, wolverine-handlers-ioc-and-service-optimization: 1 runs, changed something: 0
skill, wolverine-handlers-pure-functions: 1 runs, changed something: 0
skill, wolverine-integrations-critterwatch-alerts: 1 runs, changed something: 0
skill, wolverine-integrations-critterwatch-event-query: 1 runs, changed something: 0
skill, wolverine-integrations-critterwatch-lifecycle-diagnostics: 1 runs, changed something: 0
skill, wolverine-messaging-handler-idempotency: 1 runs, changed something: 0
skill, wolverine-messaging-message-routing: 1 runs, changed something: 0
reports with a logged review by a JasperFx AI skill: 33
numbered deviations: 168
deviations that tell of edits by a throwaway script: 23
deviations that tell of a pull request opened before the review or the checks had ended: 24
open items: 86, 55 in lists and 31 in tables

## Measure 6, the loose ends
lines under Watch next and What slipped: 40
lines under Watch next and What slipped, a later retrospective says it again: 19
lines under Watch next and What slipped, an open item with a trigger: 9
lines under Watch next and What slipped, nothing: 6
lines under Watch next and What slipped, a later retrospective says it is settled: 3
lines under Watch next and What slipped, a ruling: 2
lines under Watch next and What slipped, a spec or a test: 1
numbered deviations: 168
numbered deviations, nothing: 155
numbered deviations, an open item with a trigger: 6
numbered deviations, a ruling: 3
numbered deviations, the docs or the code only: 3
numbered deviations, a spec or a test: 1
points under Context in a report: 231
points under Context in a report, nothing was left open: 129
points under Context in a report, an open item with a trigger: 39
points under Context in a report, nothing: 34
points under Context in a report, a ruling: 17
points under Context in a report, the docs or the code only: 10
points under Context in a report, a spec or a test: 2
came back: box 1, What slipped: Waiting was about 3½ of the three slices' 5¼ hours: docs/retros/box-2.md:53
came back: box 1, What slipped: 683 lines of code and specs, 3,030 of handoffs and reports: docs/retros/box-2.md:52
came back: box 1, Watch next: The three slices are the easy kind, and a ride's may cost more: docs/retros/box-2.md:59
came back: box 1, Watch next: Whether a small slice needs a handoff of 600 lines, two look-overs and a report: docs/retros/box-2.md:60
came back: box 2, What slipped: More paper for each line of code: docs/retros/box-4.md:50
came back: box 2, What slipped: Much of the clock was waiting: docs/retros/box-3.md:54
came back: box 2, Watch next: Whether a handoff has to hold the whole code again: docs/retros/box-3.md:65
came back: box 3, What slipped: 38 of the box's 53 hours were three waits: docs/retros/box-4.md:51
came back: box 3, What slipped: A handoff grew to 205 KB: docs/retros/box-4.md:50
came back: box 3, What slipped: Some gaps were written down where nobody would look: docs/retros/box-6.md:51
came back: box 3, Watch next: Whether a handoff without the whole code would do: docs/retros/box-4.md:52
came back: box 3, Watch next: Nothing in the repo drives the company: docs/retros/box-4.md:61
came back: box 4, What slipped: Rules without a spec keep turning up: docs/retros/box-5.md:47
came back: box 4, What slipped: More paper again: docs/retros/box-5.md:48
came back: box 4, What slipped: Half of the box's time was one wait: docs/retros/box-6.md:20
came back: box 4, What slipped: A handoff without the whole code is still not tried: docs/retros/box-5.md:49
came back: box 5, What slipped: Rules without a test turn up again: docs/retros/box-6.md:52
came back: box 5, What slipped: Paper, 2.8 lines for each line of code: docs/retros/box-6.md:46
came back: box 5, What slipped: A handoff without the whole code is still not tried: docs/retros/box-6.md:53
went nowhere: box 1, What slipped: Projected times ran high
went nowhere: box 5, Watch next: The specs play in January 2027
went nowhere: box 5, Watch next: The 0.02 seconds were not measured on Windows
went nowhere: box 6, What slipped: A handoff without the whole code is still not tried
went nowhere: box 6, Watch next: The run of 10 minutes was never made on Erik's PC
went nowhere: box 6, Watch next: The simulator was started by Aspire's command and not by the button
deviations by kind, one of its own: 60
deviations by kind, pull request opened before the review or the checks had ended: 24
deviations by kind, edits placed by a throwaway script: 23
deviations by kind, more commands than the handoff names: 17
deviations by kind, more measured or run than asked: 14
deviations by kind, skills read in part: 9
deviations by kind, specs' text left out of the pull request's body: 6
deviations by kind, a path of Erik's PC cut out of pasted output: 4
deviations by kind, the company stopped or read by Aspire's command line: 4
deviations by kind, checks run side by side or in another order: 3
deviations by kind, drafted and run in one thread: 2
deviations by kind, specs' steps sent to a file: 2
a deviation that repeats, pull request opened before the review or the checks had ended: 24 of 37 passes, of them with nothing done about it: 24 of 24
a deviation that repeats, edits placed by a throwaway script: 23 of 37 passes, of them with nothing done about it: 23 of 23
a deviation that repeats, more commands than the handoff names: 17 of 37 passes, of them with nothing done about it: 17 of 17
a deviation that repeats, more measured or run than asked: 14 of 37 passes, of them with nothing done about it: 11 of 14
a deviation that repeats, skills read in part: 9 of 37 passes, of them with nothing done about it: 9 of 9
a deviation that repeats, specs' text left out of the pull request's body: 6 of 37 passes, of them with nothing done about it: 6 of 6
a deviation that repeats, a path of Erik's PC cut out of pasted output: 4 of 37 passes, of them with nothing done about it: 4 of 4
a deviation that repeats, checks run side by side or in another order: 3 of 37 passes, of them with nothing done about it: 3 of 3
a deviation that repeats, drafted and run in one thread: 2 of 37 passes, of them with nothing done about it: 2 of 2
a deviation that repeats, specs' steps sent to a file: 2 of 37 passes, of them with nothing done about it: 2 of 2
a deviation that repeats, the company stopped or read by Aspire's command line: 2 of 37 passes, of them with nothing done about it: 4 of 4
open items whose moment has come by the state page: 33 of 86
open items added in box, 3: 34
open items added in box, 2: 17
open items added in box, 4: 17
open items added in box, 1: 11
open items added in box, 5: 4
open items added in box, 6: 3
open items added by, handoff: 50
open items added by, pass: 16
open items added by, close: 15
open items added by, model: 4
open items added by, other: 1

## The retrospectives' numbers against these
differs: box 1, waiting, the three slices' waits, h: the retrospective 3.5, this count 4.26
the same: box 2, waiting, Install a terminal: from the end of its drafting to its last merge, h: the retrospective 8.7, this count 8.69
the same: box 2, waiting, Enter a zone: from the end of its drafting to its last merge, h: the retrospective 0.92, this count 0.92
the same: box 2, waiting, The ride modelled: from the end of its drafting to its last merge, h: the retrospective 0.62, this count 0.61
the same: box 2, waiting, The ride declared: from the end of its drafting to its last merge, h: the retrospective 1.58, this count 1.57
the same: box 2, waiting, See the cabs on shift: from the end of its drafting to its last merge, h: the retrospective 2.43, this count 2.43
the same: box 2, waiting, End a shift: from the end of its drafting to its last merge, h: the retrospective 0.55, this count 0.55
the same: box 2, waiting, One driver, one cab: from the end of its drafting to its last merge, h: the retrospective 2.1, this count 2.11
the same: box 2, waiting, the office's board, between its handoff's pull and the merge, h: the retrospective 1.67, this count 1.67
the same: box 2, waiting, the ride's declaration, for its pass, h: the retrospective 1.28, this count 1.26
the same: box 3, waiting, Request a ride: from the end of its drafting to its last merge, h: the retrospective 1.02, this count 1.03
the same: box 3, waiting, Find a free cab: from the end of its drafting to its last merge, h: the retrospective 19.95, this count 19.96
the same: box 3, waiting, Aspire and CritterWatch: from the end of its drafting to its last merge, h: the retrospective 0.73, this count 0.73
the same: box 3, waiting, The offer: from the end of its drafting to its last merge, h: the retrospective 1.1, this count 1.11
the same: box 3, waiting, The driver's yes: from the end of its drafting to its last merge, h: the retrospective 21.68, this count 21.68
the same: box 3, waiting, See the terminal: from the end of its drafting to its last merge, h: the retrospective 0.8, this count 0.79
the same: box 3, waiting, The pick-up: from the end of its drafting to its last merge, h: the retrospective 1, this count 0.99
the same: box 3, waiting, The drop-off: from the end of its drafting to its last merge, h: the retrospective 0.68, this count 0.69
differs: box 3, waiting, three waits for a card, h: the retrospective 38, this count 40.77
the same: box 4, waiting, Decline an offer: from the end of its drafting to its last merge, h: the retrospective 0.9, this count 0.9
the same: box 4, waiting, Cancel a ride: from the end of its drafting to its last merge, h: the retrospective 0.8, this count 0.8
the same: box 4, waiting, Two copies of Fleet: from the end of its drafting to its last merge, h: the retrospective 4.9, this count 4.9
differs: box 4, waiting, one wait for a card, h: the retrospective 4.32, this count 4.67
the same: box 5, waiting, The live screen: from the end of its drafting to its last merge, h: the retrospective 1.72, this count 1.71
differs: box 5, waiting, four cards, h: the retrospective 2.27, this count 1.64
the same: box 6, waiting, The simulator: from the end of its drafting to its last merge, h: the retrospective 9.93, this count 9.92
the same: box 6, waiting, The drivers over gRPC: from the end of its drafting to its last merge, h: the retrospective 2, this count 2
differs: box 6, waiting, five cards and a message, h: the retrospective 10.58, this count 11.76
differs: box 6, waiting, the longest wait, h: the retrospective 8.52, this count 9.04
the same: box 1, paper, lines of code and specs: the retrospective 683, this count 683
the same: box 1, paper, lines of handoffs and reports: the retrospective 3030, this count 3030
differs: box 1, paper, paper to one line of code, the box as a whole: the retrospective 4.4, this count 4.83
the same: box 2, paper, lines of code and specs: the retrospective 983, this count 983
the same: box 2, paper, lines of handoffs and reports: the retrospective 5533, this count 5533
differs: box 2, paper, paper to one line of code, the box as a whole: the retrospective 5.6, this count 1.48
the same: box 3, paper, lines of code and specs: the retrospective 6109, this count 6109
the same: box 3, paper, lines of handoffs and reports: the retrospective 20376, this count 20376
the same: box 3, paper, paper to one line of code, the box as a whole: the retrospective 3.3, this count 3.36
the same: box 4, paper, lines of code and specs: the retrospective 1240, this count 1240
the same: box 4, paper, lines of handoffs and reports: the retrospective 4732, this count 4732
differs: box 4, paper, paper to one line of code, the box as a whole: the retrospective 3.8, this count 4.36
the same: box 5, paper, lines of code and specs: the retrospective 663, this count 663
the same: box 5, paper, lines of handoffs and reports: the retrospective 1870, this count 1870
the same: box 5, paper, paper to one line of code, the box as a whole: the retrospective 2.8, this count 2.82
the same: box 6, paper, lines of code and specs: the retrospective 1066, this count 1066
the same: box 6, paper, lines of handoffs and reports: the retrospective 2510, this count 2510
the same: box 6, paper, paper to one line of code, the box as a whole: the retrospective 2.4, this count 2.35
the same: box 1, faults, look-overs' faults in the code of the three slices: the retrospective 0, this count 0
the same: box 2, faults, put in on purpose: the retrospective 89, this count 89
the same: box 2, faults, of them caught: the retrospective 85, this count 85
the same: box 2, faults, look-overs' faults in a pass that built code: the retrospective 0, this count 0
differs: box 2, faults, new things the review found: the retrospective 4, this count 6
the same: box 3, faults, put in on purpose: the retrospective 341, this count 341
the same: box 3, faults, of them caught: the retrospective 312, this count 312
the same: box 3, faults, in the code of handoffs, by look-overs: the retrospective 5, this count 5
differs: box 3, faults, in the code of passes, by look-overs: the retrospective 0, this count 2
differs: box 3, faults, new things the review found: the retrospective 6, this count 9
differs: box 4, faults, put in on purpose: the retrospective 78, this count 75
the same: box 4, faults, of them caught: the retrospective 71, this count 71
differs: box 4, faults, in a service's code, by look-overs: the retrospective 0, this count 3
differs: box 4, faults, new things the review found: the retrospective 4, this count 5
the same: box 5, faults, put in on purpose: the retrospective 19, this count 19
the same: box 5, faults, of them caught: the retrospective 19, this count 19
differs: box 5, faults, in Fleet's code, by look-overs: the retrospective 0, this count 2
differs: box 5, faults, new things the review found: the retrospective 3, this count 5
differs: box 6, faults, put into the seven calls on purpose: the retrospective 10, this count 12
differs: box 6, faults, of them caught: the retrospective 10, this count 12
differs: box 6, faults, mends to code by look-overs, in the simulator: the retrospective 2, this count 1
differs: box 6, faults, new things the review found: the retrospective 5, this count 8
numbers held against these: 69, the same 48, different 21

## Rows without a source
1-bodies.tsv: 92 rows, rows without a source: 0
1-work.tsv: 192 rows, rows without a source: 0
2-passes.tsv: 37 rows, rows without a source: 0
3-rulings.tsv: 440 rows, rows without a source: 0
4-checks.tsv: 3 rows, rows without a source: 0
4-faults.tsv: 146 rows, rows without a source: 0
4-lookovers.tsv: 37 rows, rows without a source: 0
4-reviews.tsv: 9 rows, rows without a source: 0
4-trials.tsv: 38 rows, rows without a source: 0
5-by-hand.tsv: 6 rows, rows without a source: 0
5-evals.tsv: 15 rows, rows without a source: 0
5-skills.tsv: 3 rows, rows without a source: 0
6-claims.tsv: 69 rows, rows without a source: 0
6-deviations.tsv: 168 rows, rows without a source: 0
6-findings.tsv: 231 rows, rows without a source: 0
6-open-items.tsv: 86 rows, rows without a source: 0
6-retros.tsv: 40 rows, rows without a source: 0
```

## Finding

**Where:** in pull requests, as far as the record shows. Handoffs' were open for 56.8 hours and passes' for 78.8, with look-overs and mends in them, and freezes waited 20.5 for a first commit. Another 96.9 hours had neither. From first commit to pull request the passes took 7.7.

**Which:** of 245 faults, look-overs found 78, 49 of them in texts, trials 59, a pass's own reading 40 and the boxes' reviews 33. Logged runs of `handoff-lint` and CI found none. 9 of the trade's 18 and 13 of messages' 34 came to light 2 to 13 passes later, 18 of them past an expert's review.

**What rests on nothing written:** how to try a handoff, place its edits, model a chapter, hold a retrospective, close a box and check the canvas. The look-over has two sentences in the glossary. No handoff had an expert's check before its freeze.

## For the model

- **Five places.** A pass's pull before its merge: 78.8 hours, and in 48.0 of them nothing happened on GitHub. A handoff's pull: 56.8, with 20.9 in pull 62 and 12.4 in pull 56. From the freeze to the first commit: 20.5, nearly all before two passes, 9.1 and 8.3. The review of a chapter's model, held twice: 14 faults of the trade and of messages passed it and came to light later. Verified and CI: 95 rules stood that no spec or test holds, and 22 of them waited for a box's review.
- **The rulings.** Of 440, only Erik could say 64. An earlier ruling or rule had answered 132, 229 were cheap to undo, and 15 are neither. 35 of the 36 freezes that ruled anything ruled only the middle two kinds, and their pulls were open for 56.1 of the 56.8 hours. Of 95 rulings on cards, 40 were only Erik's, 39 cheap to undo and 4 already answered.
- **Found late.** 9 faults of the trade, by 4 to 12 passes: all 9 had passed an expert's review, and 4 a look-over. 13 of messages, by 2 to 13 passes: 9 and 5. Reviews of a box or of the decisions found most, after the code was built.
- **No skill and no script.** Cards (95 rulings), trials (38, 22 with faults put in), look-overs (36 pulls with a trace), edits placed by a new throwaway script (23), kills of a service (24 handoffs), closes and retrospectives (6 each), the canvas check (5), versions read on NuGet (3), modelling (2). What came out varied most in the bodies of handoffs' pulls, with 14 sets of headings in 16 and none in 22, and in a look-over's trace, which is a commit, a line in a body, a commit message or a ruling.
- **Loose ends.** 19 of the retrospectives' 40 lines came back in a later one: waiting, paper, rules without a spec, and a handoff without the whole code, untried since box 2. Six went nowhere: projected times that ran high, that same handoff in box 6, specs that play in January 2027, and three runs on Erik's PC. 155 of 168 deviations changed nothing, and two of them came back in 24 and 23 of 37 passes. Of 231 points in reports 34 went nowhere. The moment of 33 of 86 open items has come, 30 of them with the simulator.
- **Not shown.** When a card was put and answered, and what it offered. What 55 pulls' look-overs found, or whether there was one. The reviews' own reports, and for four of nine what the reviewer had read. What the JasperFx AI skills found in 231 runs, which is kept privately. What drafting took, and tokens. To show it next time, the repo would have to keep each card with its two times, each look-over's verdict and faults, also when there are none, and each review's report.

## For JasperFx

None.

## Posts

None yet.
