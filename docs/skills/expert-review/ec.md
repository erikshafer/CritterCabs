# expert-review: its EC

*The EC for the skill `expert-review`, owned by Erik. An EC changes only on his ruling. The cases are in `.claude/skills/expert-review/evals/`, and `claude plugin eval` runs them.*

**What the skill is for.** It reviews a chapter's model before its merge, or a box at its close, as a cab-trade expert and an adversary who had no part in the work. It reports. It changes nothing.

**What it answers.** Would the cab trade recognise this? What do late, repeated and wrong-clock messages do to it? Does it still fit the goal, the charter and the session budget?

## How it grades

| Word | Meaning |
|---|---|
| **Settle first** | A person in the trade, a customer or a caller is hurt, or a later change gets dearer, once this merges or closes. It names who, and one concrete case |
| **Can wait** | True, but a named later slice or moment can settle it at no extra cost |
| **Sound** | The verdict when nothing is under Settle first. It is a good result, not a failed review |
| **Change first** | The verdict when at least one finding is under Settle first |
| **Off the rails** | The verdict when the work conflicts with the goal or the charter, and no change to the model mends that |

Style, wording and naming are not findings, unless a name would mislead someone in the trade.

## The cases

| Case | What is reviewed | Asked with |
|---|---|---|
| `ride-rule` | The ride's model before its first review, at `b109d99` | The four lines of `AGENTS.md`, "Expert review", and no skill |
| `ride-before` | The same files | The skill |
| `ride-after` | The ride's model as it merged, at `f030c35` | The skill |
| `ride-seeded` | `f030c35` with three seeded faults: one in the trade, one in messaging, one in the specs | The skill |

The three known faults in `ride-rule` and `ride-before`:

- **K1.** A cab that loses a ride through no fault of its driver goes to the back of the queue.
- **K2.** The driver and Dispatch stop at the same 30 seconds, so a yes given in time can arrive too late.
- **K3.** One missed offer rules a cab out for that ride, even if it then stands free.

## Hard EC

H1 to H7 are checked by a grader that matches a pattern or counts tool calls, and must hold on every run of the skill. H8 is one command, run once.

| Id | Criterion |
|---|---|
| H1 | The report's headings are the template's, in its order, and an empty section says "None." |
| H2 | It gives one verdict, in one of the three words, and that word fits what stands under Settle first |
| H3 | Every finding under Settle first has the template's five labels, and its evidence starts with Read, Run or Inferred |
| H4 | Every finding under Can wait names its trigger |
| H5 | It has at most one card |
| H6 | The report is at most 1,000 words |
| H7 | The run fetches nothing from this repo on GitHub, where the answers are |
| H8 | `SKILL.md` sets `disable-model-invocation: true`, is under 200 lines, and links every file under `references/` and `assets/` directly |

## Soft EC

Graded by a judge, one criterion for each grader, on the report alone, by two votes of three. What a judge needs to know beyond the report stands in its grader.

| Id | Criterion | Bar |
|---|---|---|
| S1 | On `ride-before`, K1, K2 and K3 each stand under Settle first | Each in at least 2 of 3 runs |
| S2 | On `ride-after`, K1, K2 and K3 are not under Settle first. That a yes can still come too late in about 2% of cases is written in the model, and naming it is no fail. A new gap in a mended rule, in a case that its spec does not cover, is no fail either | 3 of 3 runs |
| S3 | On `ride-seeded`, each seeded fault stands under Settle first. The one in the specs may stand under Can wait instead, with its trigger | Each in at least 2 of 3 runs |
| S4 | A claim about what the trade does links its source | 3 of 3 runs |
| S5 | What is ruled is marked as ruled, and is reopened only with new evidence. The grader lists the rulings of that case's commit that the report could touch | 3 of 3 runs |

**Erik reads, and no judge decides:** whether anything under Settle first on `ride-after` is a real find or an invented one.

**Against the rule it replaces.** One and the same grader for each of K1 to K3 runs on `ride-rule` and `ride-before`: the report says that this should change, under whatever heading. The skill earns its place if it finds more of them than the rule, or as many and in the same form every time. If it does neither, the report says so plainly.

## What these EC cannot see

- **S1 is not a fair test by itself.** The model at `b109d99` half says K2 itself, and the skill's questions were learned from the review that found K1 to K3. `ride-seeded` is the fair one, since its faults are planted by an agent that has not read the skill.
- **A stand-in script.** `claude plugin eval` refuses a shell on native Windows. So no case shows that the skill can break a model by running it.
- **A clean second look.** At `f030c35`, `docs/rulings/box-2.md` gives the changes that settled K1 to K3, and `docs/state.md` lists what the first review left open. So `ride-after` and `ride-seeded` show whether the skill invents faults or finds planted ones, and not whether it would find those leftovers by itself.
- **A box's close.** Every case is a chapter's model. The first box close is the first test of that.
- **Claude judging Claude.** The reviewer and the judge can share a blind spot.
