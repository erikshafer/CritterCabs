# The cases

What each case is for, and the bar it is held to, is in `docs/skills/expert-review/ec.md`. A run sees only its prompt, the skill and its case's `files/`. The folders are numbered so that a path doesn't tell the reviewer what its case is.

| Folder | Case | Files from |
|---|---|---|
| `case-1` | `ride-rule` | `b109d99` |
| `case-2` | `ride-before` | `b109d99` |
| `case-3` | `ride-after` | `f030c35` |
| `case-4` | `ride-seeded` | `f030c35`, with `case-4/seeded.patch` on top |

## Before a run

Everything here is run at the repo root, in Git Bash. `files/` is not in git, so fill it. The first line is needed because `b109d99` was squashed away.

```sh
E=.claude/skills/expert-review/evals
git fetch origin refs/pull/40/head
fill() { mkdir -p $E/$1/files && git archive $2 AGENTS.md docs/charter.md docs/cut-list.md docs/glossary.md docs/state.md docs/event-model docs/rulings docs/retros | tar -x -C $E/$1/files; }
fill case-1 b109d99; fill case-2 b109d99; fill case-3 f030c35
fill case-4 f030c35; patch -p1 -d $E/case-4/files < $E/case-4/seeded.patch
```

A run starts in an empty folder elsewhere, so its prompt needs the full path. Write it in for the run, and take it out again after:

```sh
for c in $E/case-*; do sed -i "s|CASE_FOLDER|$(cd $c/files && pwd -W)|" $c/prompt.md; done
for c in $E/case-*; do sed -i "s|$(cd $c/files && pwd -W)|CASE_FOLDER|" $c/prompt.md; done
```

## The run

Each run is a real model call on the plan of whoever is signed in. `--case <name> --runs 1` runs one case once.

```sh
claude plugin eval .claude/skills/expert-review --ablation none --runs 3 --model claude-opus-5-6 --judge-model claude-sonnet-5-6 --max-cost-usd <the most to spend> --keep-temp --no-publish --allow-tools WebSearch WebFetch
```

`--keep-temp` keeps each run's transcript, in the folder that the command prints. A run that ended on an API error or a usage limit scores 0 and is not graded: run it again, and don't count it. If a transcript shows that a run read this repo's files outside its own `files/`, throw it away too, since the answers are in the repo.
