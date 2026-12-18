# Box 1 · pass 1 — report

## Plan

1. Commit this plan and the projected spend, on `box-1/pass-1-footing`, cut from `96d2294`.
2. Run `dotnet --list-sdks`. Stop if `11.0.101` is not listed.
3. Place appendices A to I with the handoff's `awk` command, then compare their hashes with the handoff's before anything else is created. A mismatch is a stop.
4. Create the eight files the handoff describes: `CLAUDE.md`, the charter, cut list and tooling triggers, `README.md`, `.gitignore`, `.gitattributes` and the solution. Add no project.
5. Read each of the twelve pinned packages on NuGet's flat container: is the exact version listed, and what is the highest stable version. Read the declared dependencies of CritterWatch 2.1.0, WolverineFx.Actors 7.2.0, WolverineFx.Grpc 7.2.0 and WolverineFx.Bobcat 7.2.0 for the three findings. Stop if 7.2.0 of Actors or Grpc is not listed. Move no pin.
6. Run the "Done when" checks, finish this report, push the branch and open the pull request. Do not merge.

## Projected spend

| Currency | Projected |
|---|---|
| Wall-clock | 10 to 15 minutes |
| Compute | One build of an empty solution, and about twenty small reads from NuGet |
| Erik's attention | One read of the pull request, and one merge verdict; no question during the pass |
| Context and tokens | One session, well inside one context window; the handoff is the only long read |
| The record | Eighteen files, one branch, one pull request |
| Scope | The handoff's files only; no product code and no spike |
| Account usage | One short session on the Claude plan; no subagents |
