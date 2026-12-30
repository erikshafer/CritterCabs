# Look-over: PR <number>, <title>

- **Verdict:** <Merge | Hold>
- **Looked at:** `<commit>`, <a handoff | a pass>, on <date>, by a thread that had no part in it
- **Merges on:** <this verdict | Erik's yes, since <the condition that doesn't hold> | nothing yet, since something stands under Fix first>
- **To undo it:** <one line: what `git revert` takes back, and what it doesn't>

## Conditions

| Condition | Holds | Shown by |
|---|---|---|
| <1 to 5 for a pass, 1 to 4 for a handoff, each in a few words> | <Yes, or No> | <the run, the line or the file that shows it. For a handoff's 2, the commit that ran on Erik's PC, in backticks> |

## Checks run again

| Check | Result |
|---|---|
| <each check under "Done when", by its number and in a few words> | <Run: what it gave. Or Not run: why> |

## Tried beyond the trial

| Tried | What happened |
|---|---|
| A service is killed | <Run: what happened. Or Read: the line or the spec that settles it. Or Not tried: why> |
| A service is frozen | |
| PostgreSQL is away for over a minute | |
| A message comes twice | |
| The first call after a start | |
| The clock is moved on | |
| A longer run | |
| Each new rule is broken once | |

## Fix first

### 1. <What goes wrong>

- **Hurts:** <who, and one concrete case>
- **Evidence:** <Read | Run | Inferred>. <The line, the command or the reasoning>
- **Change:** <the smallest change that mends it, and whether it is code, a spec, a contract or text>

## Goes along

- **<The find>.** <One or two sentences.> Evidence: <Read | Run | Inferred>. Trigger: <the moment in `docs/open-items.md` that settles it>.

## Mended

- `<path>`: <what the look-over changed in this text after the commit above, why, and who the fault would have hurt>

## Not checked

- <What a reader might assume was checked, and wasn't>
