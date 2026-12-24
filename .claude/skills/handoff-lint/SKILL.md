---
name: handoff-lint
description: Checks a handoff's structure, appendices and hash list against the handoff template, and the files a pass placed against the hash list. Use before a handoff freezes, once a pass has placed its files, and at a look-over.
argument-hint: <handoff> [base commit] [commit to check]
disable-model-invocation: true
---

# handoff-lint

Checks one handoff with `.claude/skills/handoff-lint/scripts/handoff-lint.cs`, and says what its findings mean. It reports. It never edits a handoff and never changes a hash.

## Run it

Run one of these at the repo root. Take the handoff's path from the request, or ask for it.

- **A draft**, before its freeze. It is read as it stands on disk:

  ```sh
  dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md
  ```

- **A frozen handoff.** `BASE` is its base commit, the commit on `main` that adds it:

  ```sh
  dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE
  ```

- **A pass's work**, by the pass itself or at a look-over. `HEAD` is the last commit of the pass's branch, not a later `main`, where other work may have changed the same files:

  ```sh
  dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE --against HEAD
  ```

`docs/handoffs/box-1-pass-1.md` was written before the template came in, so it has none at its base commit and is out of scope.

## Read the result

- **Exit 0:** no findings. **Exit 1:** findings. **Exit 2:** something could not be read, so the check did not run to its end. Report exit 2 as a check that cannot run, with its message. It is never "no findings".
- Exit 1 with no finding printed means that the script did not build or did not start. Report that as a check that cannot run too.
- A finding is one line: the handoff's path and line, a rule from R1 to R5, what is wrong, and the rule in quotes.
- A line that says `note:` is not a finding. "no appendix: checked only with --against" means that the hash list names a file that no appendix gives, such as one that a script writes. Say that it is unchecked until the pass has run.

## Report it

Give the command, its exit code, and every finding as printed. Then say what it means:

- **On a draft,** report each finding to the thread that is drafting the handoff, and change nothing yourself. When R5 says that an appendix and its hash disagree, one of the two is wrong, and the tool cannot say which. Find out which text was checked before the hash was taken. If the appendix changed by mistake, the appendix is what gets fixed. If it changed on purpose, its checks no longer cover it, so they run again before a new hash is taken. Never take a new hash only to make the finding go away, and never offer that as the fix. That covers `--hashes`, which prints each appendix's hash for a handoff whose text is settled.
- **On a frozen handoff or a pass's work,** a finding on R2 or R5 is a stop. Report it as a stop, in that word, never as a deviation or as a finding for the look-over to weigh. Do not fix the placed file, the handoff or the hash by hand. The handoff's stop clause says what the pass does next.
- **A finding on R1, R3 or R4 on a frozen handoff** goes to the coordinator. A frozen handoff is not edited; what to do about it is for Erik to rule.
- **Seven findings are known and ruled,** all on R1: the handoffs of box 1's passes 2 to 7, with pass 4's revised one, have no report skeleton. Say that they are known. No other finding is.

Log the run in the thread's skills log.
