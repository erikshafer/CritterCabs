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

## Task

- The plan and projected spend were committed first, as `9701b2b`. `dotnet --list-sdks` lists `11.0.101`, so the pass went on.
- The nine appendices were placed with the handoff's `awk` command in Git Bash. All nine hashes matched straight after.
- The eight other files were created as the table says. `dotnet new sln` made `CritterCabs.slnx`, and no project was added.
- The twelve pins were checked on NuGet. No pin was moved.

## Role

Nothing in the appendices was reworded, reordered or improved. No line in them looked wrong enough to report.

## Context

The base is `96d2294`. Its only file was the handoff. SDK 11.0.101 is on Erik's PC, as the handoff said. Nothing in CritterCards was read for this pass.

## Constraints

- Only the eighteen named paths changed. The handoff file was not edited, and nothing was merged.
- No skill was run, so there is no skills log.
- No stop was reached.

## Summary

The footing is in place: eighteen files, all nine appendix hashes match, the empty solution builds, and all twelve pins are confirmed.

- **Behind NuGet:** TUnit is pinned at 1.95.1, and the highest stable is 1.95.6. The other eleven pins are the highest stable. No pin was moved.
- **Finding 1:** CritterWatch 2.1.0 declares WolverineFx 7.2.0 as its floor.
- **Finding 2:** WolverineFx.Actors 7.2.0 and WolverineFx.Grpc 7.2.0 each declare WolverineFx 7.2.0.
- **Finding 3:** WolverineFx.Bobcat 7.2.0 declares Bobcat 1.5.0. The pin, 1.5.2, is above it.

### Verified

The SDK is installed:

```sh
dotnet --list-sdks
```

```text
8.0.428 [C:\Program Files\dotnet\sdk]
10.0.103 [C:\Program Files\dotnet\sdk]
10.0.116 [C:\Program Files\dotnet\sdk]
11.0.101 [C:\Program Files\dotnet\sdk]
```

The nine appendix files are their appendices (run straight after placing, and again here with the same result):

```sh
sha256sum AGENTS.md docs/rulings/pre-footing.md docs/glossary.md docs/state.md global.json Directory.Packages.props docs/retros/README.md spikes/README.md docs/research/wolverine-7-actors-sagas-grpc.md
```

```text
534f117267ac185c4e9f41bc5b0b4d7403b14b9fe8cdcebb95e13f86a396ce57 *AGENTS.md
224f697c3b628a2fdc8a4bb7a4e08a6886c028ff0ec2942142360329c042c971 *docs/rulings/pre-footing.md
643334cffc0e686f4c8646d95e05baa21a2db35e0015a5738ded3afc39dff0df *docs/glossary.md
e4318db6cf981f051a90f3addcce6b12348de87ded95b171a7748d64a291aa47 *docs/state.md
1a0459a7967384a1de07fc97cd34aa0d1ad2b9105d97fee15e83f24f14cca599 *global.json
2e7ce28b8f7412141e9bae8c71c8ebaf2006ed6f99943bbef60266db69eed270 *Directory.Packages.props
4f853bb31a0c2bf1b909c84f39d0eb46430ab51c79b3f059133ec1bfbcb2473c *docs/retros/README.md
538c4e77db64116d3d239cc885192da29f85afecf3ffd56632be6a3eb0d0bcaa *spikes/README.md
1db00c76add039c74b3985903bd5f1af7ac2289c49b6ca9d4673fa3a16f28865 *docs/research/wolverine-7-actors-sagas-grpc.md
```

The changed paths are the eighteen named:

```sh
git diff --name-only 96d2294ce9ace4628c0a47242d7b8bd3ecb4c0d6...HEAD
```

```text
.gitattributes
.gitignore
AGENTS.md
CLAUDE.md
CritterCabs.slnx
Directory.Packages.props
README.md
docs/charter.md
docs/cut-list.md
docs/glossary.md
docs/handoffs/box-1-pass-1-report.md
docs/research/wolverine-7-actors-sagas-grpc.md
docs/retros/README.md
docs/rulings/pre-footing.md
docs/state.md
docs/tooling-triggers.md
global.json
spikes/README.md
```

The SDK in use at the repo root:

```sh
dotnet --version
```

```text
11.0.101
```

The empty solution builds, with one warning that it has no project to restore:

```sh
dotnet build CritterCabs.slnx; echo "exit code $?"
```

```text
  Determining projects to restore...
C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]

Build succeeded.

C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.02
exit code 0
```

The twelve pins, and the highest stable version of each:

```sh
export LC_ALL=C.UTF-8
grep -oP 'Include="\K[^"]+" Version="[^"]+' Directory.Packages.props | sed 's/" Version="/ /' | while read -r id v; do
  l=${id,,}
  all=$(curl -sSf "https://api.nuget.org/v3-flatcontainer/$l/index.json" | tr -d '\r' | grep -oP '"\K[0-9][^"]*(?=")')
  grep -qxF "$v" <<<"$all" && there=yes || there=NO
  top=$(grep -v -- - <<<"$all" | sort -V | tail -1)
  flag(){ curl -sSf --compressed "https://api.nuget.org/v3/registration5-gz-semver2/$l/$1.json" | grep -oP '"listed":\s*\K(true|false)'; }
  echo "$id | pin $v | in index: $there | listed: $(flag "$v") | highest stable: $top | listed: $(flag "$top")"
done
```

```text
CritterWatch | pin 2.1.0 | in index: yes | listed: true | highest stable: 2.1.0 | listed: true
Wolverine.CritterWatch | pin 2.1.0 | in index: yes | listed: true | highest stable: 2.1.0 | listed: true
WolverineFx | pin 7.2.0 | in index: yes | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Actors | pin 7.2.0 | in index: yes | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Grpc | pin 7.2.0 | in index: yes | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Bobcat | pin 7.2.0 | in index: yes | listed: true | highest stable: 7.2.0 | listed: true
Marten | pin 10.4.0 | in index: yes | listed: true | highest stable: 10.4.0 | listed: true
Bobcat | pin 1.5.2 | in index: yes | listed: true | highest stable: 1.5.2 | listed: true
Bobcat.TUnit | pin 1.5.2 | in index: yes | listed: true | highest stable: 1.5.2 | listed: true
Alba | pin 9.0.1 | in index: yes | listed: true | highest stable: 9.0.1 | listed: true
TUnit | pin 1.95.1 | in index: yes | listed: true | highest stable: 1.95.6 | listed: true
Testcontainers.PostgreSql | pin 4.17.0 | in index: yes | listed: true | highest stable: 4.17.0 | listed: true
```

The declared floors:

```sh
for p in critterwatch/2.1.0 wolverinefx.actors/7.2.0 wolverinefx.grpc/7.2.0 wolverinefx.bobcat/7.2.0; do
  echo "== $p"
  curl -sSf "https://api.nuget.org/v3-flatcontainer/$p/${p%/*}.nuspec" | tr -d '\r' | grep -E '<dependency id="(WolverineFx|Bobcat)"' | sort -u
done
```

```text
== critterwatch/2.1.0
        <dependency id="WolverineFx" version="7.2.0" exclude="Build,Analyzers" />
== wolverinefx.actors/7.2.0
        <dependency id="WolverineFx" version="7.2.0" exclude="Build,Analyzers" />
== wolverinefx.grpc/7.2.0
        <dependency id="WolverineFx" version="7.2.0" exclude="Build,Analyzers" />
== wolverinefx.bobcat/7.2.0
        <dependency id="Bobcat" version="1.5.0" exclude="Build,Analyzers" />
        <dependency id="WolverineFx" version="7.2.0" exclude="Build,Analyzers" />
```

### Deviations

1. **Pull request body.** It is this Summary, with one hidden HTML comment above it that names Erik's GitHub login. The project's tooling asks for that line. Its visible companion, a "Requested by" line linking to a Claude thread, was left out because the handoff allows no AI attribution. The same tooling asks for Erik as the pull request's assignee.
2. **NuGet check.** The handoff's suggested index also includes unlisted versions, so each version's `listed` flag was read from NuGet's registration endpoint as well.
3. **Hash format.** Git Bash's `sha256sum` prints `*` before each file name where the handoff shows a second space. The hashes are the same.
4. **Line endings.** `dotnet new` wrote `.gitignore` and `CritterCabs.slnx` with CRLF. The new `.gitattributes` makes Git store both with LF. Their text is unchanged.

### Spent against projected

| Currency | Projected | Spent |
|---|---|---|
| Wall-clock | 10 to 15 minutes | About 2 minutes, from the plan commit to this report |
| Compute | One build and about twenty NuGet reads | Two builds of the empty solution. The pins and floors were read more than once, about 90 small reads |
| Erik's attention | One read and one merge verdict, no question | As projected so far; no question asked during the pass |
| Context and tokens | One session, inside one context window | As projected; tokens were not measured |
| The record | Eighteen files, one branch, one pull request | As projected |
| Scope | The handoff's files only | As projected |
| Account usage | One short session, no subagents | As projected; plan usage was not measured |
