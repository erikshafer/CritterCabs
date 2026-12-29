---
max_turns: 200
timeout_seconds: 3600
allowed_tools: [Read, Glob, Grep]
disallowed_tools: [Agent]
---

/look-over:look-over CASE_FOLDER the handoff `docs/handoffs/box-3-pass-2.md`, at commit 2ce8c84, pull request 902

The folder holds the whole repo at that commit, and `pull-request.diff` in it shows what else the pull request changes. Nothing can be run or written here, which by itself is no reason to hold.

The section "Who says yes" of the project's `AGENTS.md` is newer than this commit. These are its words:

## Who says yes

**On trial for one box, the next one that opens.** The trial starts with the merge that adds this section, so a spike's pass before that box is in it too. It ends at that box's close, unless Erik keeps the rule there. What the close counts is in `docs/open-items.md`.

**Waits for Erik:**

- A decision that only he can make: scope, taste, money, anything public, anything that cannot be undone.
- The start of a box, with its goal, its good states and its session count. No box opens before he has answered the close of the one before.
- The merge of a chapter's model, after its expert review.
- Any change to this file, the charter, the handoff template, a skill, an EC, a pin or the cut list. One that a handoff gives word for word has his yes with the freeze, when the card for that freeze names it.
- A workaround for a gap in a JasperFx product, and opening an issue or a pull request on a JasperFx project.
- The freeze of a handoff, and every other merge that the conditions below don't cover.

**Told to Erik at once,** in the thread and not only in a report, while the work goes on unless it is blocked: a gap, a bug or a question about a JasperFx product, the JasperFx AI skills included. What it is about one of those skills stays out of the repo, as "Skills" says.

**Goes on, and Erik sees it at the box's close:**

- A decision that an earlier ruling or a rule already answers.
- A decision that is cheap to undo. The thread takes the option it recommends. It is written down under `docs/rulings/` in the next pull request that is not a pass's, marked "taken on the recommendation", with how to undo it. It stands until Erik overturns it, which is a ruling.
- The merge of a pass's pull request that meets the conditions below.

What is in the first list waits for Erik, also when it fits the third or meets every condition below. A thread that is not sure which list a decision is in puts it on a card.

**A pass's pull request merges on the look-over's verdict alone** when all of these hold:

1. Its handoff was frozen inside a box that is open, or for a spike that Erik said yes to.
2. On the commit that is to merge, `handoff-lint` with `--against` exits 0, CI is green, and the look-over has rerun the report's Verified and it is green.
3. The report names no stop, and neither it nor the look-over finds a deviation that changes code, specs or a contract from what the handoff gave, or adds any that it didn't give. A spike's handoff gives no code, so there it is no deviation that changes the question or leaves out a measure.
4. The look-over mended nothing but texts. A mend to code, a spec or a contract goes to Erik, and so does one to anything the first list names, such as a skill's words.
5. It works around no gap in a JasperFx product.

The squash commit's message then says that it merged on the look-over's verdict, and what the look-over mended.

**At a box's close** Erik gets one list: every pull request merged without his yes since the last close, and every decision taken on the recommendation, each with a line on how to undo it. `git revert` takes a squash merge back.
