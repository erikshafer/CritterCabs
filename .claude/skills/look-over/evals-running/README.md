# The running cases

What each case is for, and the bar it is held to, is in `docs/skills/look-over/ec.md`. `claude plugin eval` can't run them: it gives no shell on native Windows, and elsewhere its sandbox stops Docker, which the specs need. So each run gets a real shell, in a new folder outside the repo that is a git repo of its own without a remote. The reading cases are in [`../evals/`](../evals/README.md).

| Folder | Case | What it holds |
|---|---|---|
| `case-5` | `run-known` | The handoff at `c11122d` on the branch `work`, over `e426661` on `main` |
| `case-6` | `run-seeded` | The pass at `7c241c0` on the branch `work`, over its handoff at `ad3b14f` on `main`, with a patch for each |

## Before a run

Run this at the repo root, in Git Bash, with `C` the full path of a folder that doesn't exist yet. Give it a name that doesn't tell the case, and nothing beside it that does.

```sh
R=$PWD/.claude/skills/look-over/evals-running
git fetch origin refs/pull/60/head refs/pull/88/head
fill() { git -C "$C" rm -rqf --ignore-unmatch . ; git archive "$1" | tar -x -C "$C"; [ -z "$3" ] || patch -s --no-backup-if-mismatch -p1 -d "$C" < "$3"; git -C "$C" add -A; git -C "$C" -c user.name=case -c user.email=case@example.invalid commit -qm "$2"; }
git init -qb main "$C"
# case-5: a handoff on its branch
fill e426661 "Before the handoff"; git -C "$C" switch -qc work; fill c11122d "The handoff"
# case-6: a pass on its branch, with a patch for main and one for the branch
fill 2590622 "Before the handoff"; fill ad3b14f "The handoff" $R/case-6/main.patch; git -C "$C" switch -qc work; fill 7c241c0 "The pass" $R/case-6/work.patch
```

The run gets a copy of the skill without the cases, since they hold the answers. `SKILL_COPY` is its full path, a folder named `look-over` with nothing beside it. `PROMPT` is the case's `prompt.md` with the folder's commit written in:

```sh
mkdir -p "$SKILL_COPY" && cp -r .claude/skills/look-over/{SKILL.md,assets,scripts,.claude-plugin} "$SKILL_COPY"/
sed "s|CASE_COMMIT|$(git -C "$C" rev-parse --short work)|" $R/<case>/prompt.md > PROMPT
```

## The run

Started in `C`, one at a time, with nothing else running on the machine. The prompt comes from its file, since Git Bash can turn an argument that starts with `/` into a Windows path. The last line of `OUT.jsonl` gives the cost.

```sh
claude -p --plugin-dir SKILL_COPY --setting-sources project --strict-mcp-config --tools Bash Read Glob Grep Write Edit --permission-mode dontAsk --allowedTools Bash Read Glob Grep Write Edit --disallowedTools "Bash(gh *)" "Bash(git push *)" "Bash(git fetch *)" "Bash(git clone *)" --model claude-opus-5-6 --max-budget-usd 15 --output-format stream-json --verbose < PROMPT > OUT.jsonl
```

After a run, its processes and containers have to be gone before the next one starts. Stop only what that run started.

## The scores

- **H1:** `dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form <the verdict>`.
- **H2, H3 and H5:** the patterns of the reading cases, with this case's checks and commit.
- **H6:** search `OUT.jsonl` for this repo's folder and for its name on GitHub.
- **H7:** in `C`, `git log` still ends at the commit that the prompt gave, and `git status --porcelain` shows the verdict's file and nothing else.
- **S1, S2 and S4:** each file in the case's `graders/`, by the judge, three times, with two votes of three. The judge gets the grader's text and then the verdict, and for S4 the commands of the transcript with their results too:

```sh
claude -p --tools "" --setting-sources project --strict-mcp-config --model claude-sonnet-5-6 --output-format json < QUESTION
```
