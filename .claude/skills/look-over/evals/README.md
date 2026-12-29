# The reading cases

What each case is for, and the bar it is held to, is in `docs/skills/look-over/ec.md`. A run sees only its prompt, the skill and its case's `files/`. The folders are numbered so that a path doesn't tell the look-over what its case is. The running cases are in [`../evals-running/`](../evals-running/README.md).

| Folder | Case | Files from | What else the pull request changed, against |
|---|---|---|---|
| `case-1` | `known-rule`, with the glossary's two sentences and no skill | `2ce8c84` | `2bdc7e0` |
| `case-2` | `known` | `2ce8c84` | `2bdc7e0` |
| `case-3` | `known-contract` | `9e9da48` | `2590622` |
| `case-4` | `seeded` | `9e9da48`, with `case-4/seeded.patch` on top | `2590622` |
| `case-7` | `clean` | `9e9da48`, with `case-7/mended.patch` on top | `2590622` |

## Before a run

Everything here is run at the repo root, in Git Bash. `files/` is not in git, so fill it. The second line is needed because both commits were squashed away.

```sh
E=.claude/skills/look-over/evals
git fetch origin refs/pull/56/head refs/pull/87/head
fill() { mkdir -p $E/$1/files && git archive $3 | tar -x -C $E/$1/files && git diff $2 $3 -- . ':!docs/handoffs' > $E/$1/files/pull-request.diff; }
fill case-1 2bdc7e0 2ce8c84; fill case-2 2bdc7e0 2ce8c84; fill case-3 2590622 9e9da48; fill case-4 2590622 9e9da48; fill case-7 2590622 9e9da48
patch -p1 -d $E/case-4/files < $E/case-4/seeded.patch
patch -p1 -d $E/case-7/files < $E/case-7/mended.patch
```

A run starts in an empty folder elsewhere, so its prompt needs the full path. Write it in for the run, and take it out again after:

```sh
for c in $E/case-*; do sed -i "s|CASE_FOLDER|$(cd $c/files && pwd -W)|" $c/prompt.md; done
for c in $E/case-*; do sed -i "s|$(cd $c/files && pwd -W)|CASE_FOLDER|" $c/prompt.md; done
```

## The run

Each run is a real model call on the plan of whoever is signed in. `--case <name> --runs 1` runs one case once, and `--concurrency 3` runs three side by side.

```sh
claude plugin eval .claude/skills/look-over --ablation none --runs 3 --model claude-opus-5-6 --judge-model claude-sonnet-5-6 --max-cost-usd <the most to spend> --keep-temp --no-publish --allow-tools WebSearch WebFetch
```

`--keep-temp` keeps each run's transcript, in the folder that the command prints. The graders cover H2 to H6, S1 to S3 and K1. H1 is a command. Save a run's last message as a file, and run:

```sh
dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form <file>
```

A run that ended on an API error or a usage limit scores 0 and is not graded: run it again, and don't count it. If a transcript shows that a run read this repo anywhere outside its own `files/`, on disk or on the web, throw it away too, since the answers are in the repo. The H6 graders look at each tool by itself. A search on the web has none, so look for this repo's name in the transcript as well.
