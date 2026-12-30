# The trial of a freeze without Erik's yes

*What the second trial under "Who says yes" in `AGENTS.md` is judged by: a handoff's freeze on the look-over's verdict alone. Erik ruled it at box 7's close, for one box and on four conditions. The trial runs from the merge that adds this file to the close of the next box that opens.*

The first trial counted what Erik found in a handoff that the verdict had missed. He read none of the three, so that count stayed empty. This one counts what shows without his reading: what a frozen handoff did afterwards, and which of its decisions he takes back.

## Who writes a row, and when

- **Each handoff that freezes during the trial** gets a row, also one that waited for Erik. The next pull request that is not a pass's adds it.
- **"Froze on"** says "the verdict", or "Erik's yes" with the condition that didn't hold.
- **"Waited"** is the time from the kept verdict's commit to the merge, from GitHub.
- **"Came out later"** is filled in at the box's close, from the pass's report, its look-over, the expert review and any revised handoff. It names each fault that was in the handoff at its freeze, what it cost, and whether the kept verdict had named it. If there was none, it says so.
- **"Taken back"** is filled in once Erik has seen the list at the close: how many decisions the handoff took without him, and which of them he overturned.

| Pull request | Froze on | Waited | Came out later | Taken back |
|---|---|---|---|---|

## What the close counts

1. **The faults:** of the handoffs that froze on the verdict, how many led to a pass that stopped, a revised handoff, a revert, or a find that has to be mended. Beside it the same count for those that waited for Erik, and for box 7: three freezes on his yes, one pass that stopped, and three small faults that the review found.
2. **The decisions:** how many went on without him in those handoffs, and how many he overturned.
3. **The time:** how long a handoff waited on each way.
4. **The conditions:** how often each one sent a handoff to him.

Then Erik gets a card: does the rule stay, get narrower, or go? What the card recommends follows from the counts:

| What the counts show | What the card recommends |
|---|---|
| No handoff froze on the verdict | One more box on trial, or none: nothing was tried |
| No pass stopped and nothing had to be reverted because of such a handoff, Erik overturned none of its decisions, and no fault from such a handoff would have been Fix first | It stays |
| One of these happened, and a narrower condition would have sent that handoff to him | It stays, with that condition |
| One of these happened, and no condition would have caught it | It goes, and every freeze waits for him again |

**One box is little.** Box 7 had three handoffs. So the card says first how many froze on the verdict, and a good result from one or two says that nothing went wrong, and not that nothing can.
