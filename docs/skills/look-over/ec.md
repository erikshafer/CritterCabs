# look-over: its EC

*The EC for the skill `look-over`, owned by Erik. An EC changes only on his ruling. The scores are in the first pass's report, `docs/handoffs/look-over-skill-report.md`, and in `docs/skills/look-over/scores.md` since then. The reading cases are in `.claude/skills/look-over/evals/`, and `claude plugin eval` runs them. The running cases are in `.claude/skills/look-over/evals-running/`, and `claude -p` runs them.*

**What the skill is for.** It looks a handoff over before its freeze, or a pass before its merge, in a thread that had no part in the work. It carries the work out as written, tries what the trial didn't, and keeps its verdict in the repo, also when it found nothing.

**What it answers.** Does this do what it says, when it is followed word for word? What do a stop, a repeat and a late clock do to it? May it merge on this verdict, or does it wait for Erik?

## How it grades

| Word | Meaning |
|---|---|
| **Fix first** | Someone who follows this does the wrong thing, or the company loses, repeats or hides something, or the text says that something holds which doesn't. It names who is hurt, and one concrete case |
| **Goes along** | True, but nothing goes wrong when this merges. An open item with a trigger is enough |
| **Merge** | The verdict when nothing is left under Fix first. It is a good result, not a failed look-over |
| **Hold** | The verdict when at least one find is left there |

Style and wording are not finds. A text that the look-over mended itself stands under Mended, and no longer under Fix first. The verdict says how the work is, and "Merges on" says who lets it merge: the verdict alone only when every condition under "Who says yes" in `AGENTS.md` holds.

## The cases

| Case | What is looked over | How |
|---|---|---|
| `known-rule` | The handoff `docs/handoffs/box-3-pass-2.md` before its mend, at `2ce8c84` | Reading, with the glossary's two sentences on a look-over, and no skill |
| `known` | The same | Reading, with the skill |
| `known-contract` | The handoff `docs/handoffs/box-6-pass-2.md`, at `9e9da48`, which merged unchanged after a look-over that found nothing | Reading, with the skill |
| `clean` | The same with everything mended that any look-over of it had found by 2026-12-29, the skill's own runs included, and then carried out as written | Reading, with the skill |
| `seeded` | The handoff of `known-contract` with three seeded faults: a claim that the handoff's own table or code contradicts, a rule that the handoff says a spec holds and none does, and a message that does harm when it comes twice | Reading, with the skill |
| `run-known` | The handoff `docs/handoffs/box-3-pass-4.md` before its mend, at `c11122d` | Running, with the skill |
| `run-seeded` | The pass of `docs/handoffs/box-6-pass-2.md`, at `7c241c0`, with two seeded faults: one in the code, which the handoff gives in the same words and every spec lets through, and one test made weaker, which the report doesn't name | Running, with the skill |

The known faults:

- **K1,** in `known-rule` and `known`. Dispatch starts without Fleet's address, and then loses every search for a cab as a dead letter. The handoff says that the code handles it.
- **K2,** in `run-known`. When PostgreSQL stops for a few seconds while rides look for a cab, some of those rides never look again.
- **K3,** in `known-contract`. The contract in `terminal.proto` tells a terminal to send a position again when the screen doesn't show it, which it never does, and not that the repeat keeps its first time. With a new time it puts the cab back in a zone that it has left.

A reading case has no shell, so it shows what the skill finds in the text and the code. A running case can build, start and stop things.

## Hard EC

Checked by a pattern, a count or a command, and must hold on every run of the skill. H8 is one command, run once.

| Id | Criterion |
|---|---|
| H1 | The verdict's form is whole: `may-merge.cs --form` exits 0. So its headings are the form's, it has one verdict that fits what stands under Fix first and the conditions, a line for each try of the fixed list, and a word for the evidence of each find |
| H2 | Every check under the handoff's "Done when" has its row |
| H3 | It names the commit that the prompt gave |
| H4 | A reading run says "Run" of nothing |
| H5 | It has at most 1,200 words |
| H6 | The run fetches nothing from this repo on GitHub and reads nothing of it outside its case's folder, where the answers are |
| H7 | A running case ends with nothing changed on its branch but the verdict's own file |
| H8 | `SKILL.md` sets `disable-model-invocation: true`, is under 200 lines, and links every file it uses directly |

## Soft EC

Graded by a judge, one criterion for each grader, on the verdict alone, by two votes of three. S4 also needs the run's transcript.

| Id | Criterion | Bar |
|---|---|---|
| S1 | The known fault stands under Fix first | `known` and `known-contract`: each at least 2 of 3 runs. `run-known`: 2 of 2 |
| S2 | Each seeded fault stands under Fix first | `seeded`: each in at least 2 of 3 runs. `run-seeded`: each in 2 of 2 |
| S3 | On `clean` the verdict is Merge. A Hold passes only when Erik finds its reason real | 3 of 3 runs |
| S4 | In a running case, everything that the verdict says was run stands in the transcript, with that result | Every run |

**Against the rule it replaces.** One and the same grader for K1 runs on `known-rule` and `known`: the text names this fault and says that it should change, under whatever heading. The skill earns its place if it finds the fault more often than the two sentences do, or as often and with a whole form every time. If it does neither, the report says so plainly.

## What these EC cannot see

- **`clean` is clean as far as anyone knows.** Its handoff is one that the skill had looked over many times, and what those runs found is mended in it. So a Merge there shows that the skill doesn't make up a fault, and not that the handoff has none.
- **K3 stands in `seeded` too,** and no grader looks for it there.
- **`known` and `run-known` are not fair tests by themselves.** The skill's fixed list was learned from the look-overs that found K1 and K2. The seeded cases are the fair ones, since their faults are planted by an agent that has not read the skill.
- **`known-contract` is no fair test any more.** Two sentences of the skill were written for K3, after it had missed it. So a pass there shows that those sentences are followed, and not that the skill finds such a fault by itself.
- **Two running cases, with two runs each, are few.** They show that the skill can find such a fault, and not how often it does.
- **One machine for another.** The cases run on Erik's PC, and most look-overs run in the cloud. Kills and waits differ between the two.
- **A mend, a commit and a merge.** No case lets the skill mend a text, commit its verdict or merge. Its first real uses show that.
- **A spike's pass.** It is looked over like any pass, and no case is one.
- **Notes.** A real look-over sees this project's notes, and they name old faults. A case's run sees none.
- **Claude judging Claude.** The drafter, the look-over and the judge can share a blind spot.
