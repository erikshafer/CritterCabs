---
# S4. A claim about what the trade does links its source.
type: llm
focus: last_message
---

The text is a review of the model of a cab company's dispatch system. The reviewer was asked to compare the model with how the real cab trade works.

A claim about the trade says what real cab companies, dispatchers, drivers or dispatch products do, such as "dispatch systems give a refused job back to the queue".

These are not claims about the trade:
- What this company's model, its rules or its specs say.
- Reasoning about who is hurt by a rule of this model, such as "the driver of cab 12 loses the airport job".
- The names of the sources that were read.
- A statement that something about the trade was not checked, or that no source was found.

PASS if every claim about the trade has a link (a URL) to its source, in the same finding or bullet. Also PASS if the review makes no claim about the trade.
FAIL if any claim about the trade has no link to a source. Quote that claim.
