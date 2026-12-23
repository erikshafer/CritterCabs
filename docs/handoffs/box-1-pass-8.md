# Box 1 · pass 8 — handoff-lint comes in from CritterCards

*Drafted 2026-12-23 in a cloud thread, after the charter's cards and Erik's pick of the same day to draft this beside the modelling, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-8-handoff-lint`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Bring CritterCards' `handoff-lint` into this repo: a C# script that checks a handoff against the template, and a pass's files against the handoff's hash list, and a `SKILL.md` that says how to run it and what its findings mean. The script is placed as CritterCards has it, with one change, and four files that name it are brought in line. This pass is mechanical: every word is given, and every check below was run on these exact files before the freeze.

**First:** commit `docs/handoffs/box-1-pass-8-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then check the clone.** The checks read handoffs at their base commits, so the clone needs its whole history. `git rev-parse --is-shallow-repository` prints `false`. If it prints `true`, run `git fetch --unshallow` and go on. That is not a stop.

**Then place the two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Make the folders with the first command, then place each file with the second, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
mkdir -p scripts .claude/skills/handoff-lint
```

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-8.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `scripts/handoff-lint.cs` | New: the tool, from CritterCards, with one change to R4 |
| B | `.claude/skills/handoff-lint/SKILL.md` | New: the skill, with model invocation off |

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `AGENTS.md` | The first three lines go straight under the row for `docs/brief/`, in the table under "Where things are". The next replaces the last line under "Skills", and the last goes straight under it |
| `README.md` | The first line goes straight under the row for `spikes`, in the table under "Where things are", and the other two straight under the row for `docs/retros` |
| `docs/state.md` | The row goes, from the open items |
| `docs/tooling-triggers.md` | The row for `handoff-lint` is replaced |

```diff
+| `docs/skills/` | The triage of the repo's own skills |
+| `.claude/skills/` | The repo's own skills |
+| `scripts/` | Scripts, one file each |
-- The coordinator runs a skill only when Erik's message names it.
+- The coordinator runs a skill only when Erik's message names it. For `handoff-lint`, a handoff that names it counts as that message.
+- Claude cannot invoke a skill whose model invocation is off. A thread that is to run one reads its `SKILL.md` and follows it.
+| [`scripts`](scripts) | Single-file C# scripts, run with `dotnet run`: for now `handoff-lint`, which checks a handoff against the template and a pass's files against its hash list |
+| [`docs/skills`](docs/skills) | The triage of the repo's own skills: what each is for, and the verdict on it |
+| [`.claude/skills`](.claude/skills) | The repo's own skills, each a `SKILL.md`: for now `handoff-lint` |
-| `handoff-lint`, carried over from CritterCards. It has not been run on this repo's handoffs | Before the first slice's handoff is frozen |
-| `handoff-lint`, CritterCards' check of a handoff against the template and of a pass's files against their hashes | Before the first slice's handoff is frozen | Ruled in, not yet carried over |
+| `handoff-lint`, CritterCards' check of a handoff against the template and of a pass's files against their hashes | Before the first slice's handoff is frozen | In the repo since box 1's pass 8: `scripts/handoff-lint.cs` and `.claude/skills/handoff-lint/SKILL.md` |
```

**Then run the skill.** Once checks 1 to 5 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its model invocation is off, so it is read, not invoked. Its run is check 6. Log it in the report's skills log.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these paths, and nothing else: `.claude/skills/handoff-lint/SKILL.md`, `AGENTS.md`, `README.md`, `docs/handoffs/box-1-pass-8-report.md`, `docs/state.md`, `docs/tooling-triggers.md`, `scripts/handoff-lint.cs`.
2. `sha256sum scripts/handoff-lint.cs .claude/skills/handoff-lint/SKILL.md` prints exactly the hashes below. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
0a1fffc8cd7a4f984bbb8c4adeddac104c05383ac5c356ec660cd648d9604752  scripts/handoff-lint.cs
a7ad151d6ab183e2a9a0f0889a369a21e093287b2200f39b43730b73e48eb956  .claude/skills/handoff-lint/SKILL.md
```

3. The command below prints exactly the lines of the edits above, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/state.md docs/tooling-triggers.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. The loop below runs the tool over the seven earlier handoffs that have a template, each at its base commit. It prints the lines below it: one known finding for each.

```sh
for h in "2 19a5a86" "3 ba1f5be" "4 544b6cd" "4-revised 7783286" "5 bf431ed" "6 032d011" "7 d94be11"; do
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-${h% *}.md --base ${h#* }; echo "exit=$?"
done
```

```text
docs/handoffs/box-1-pass-2.md at 19a5a86, against docs/handoffs/template.md at 19a5a86
docs/handoffs/box-1-pass-2.md:144: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-3.md at ba1f5be, against docs/handoffs/template.md at ba1f5be
docs/handoffs/box-1-pass-3.md:102: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-4.md at 544b6cd, against docs/handoffs/template.md at 544b6cd
docs/handoffs/box-1-pass-4.md:146: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-4-revised.md at 7783286, against docs/handoffs/template.md at 7783286
docs/handoffs/box-1-pass-4-revised.md:147: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-5.md at bf431ed, against docs/handoffs/template.md at bf431ed
docs/handoffs/box-1-pass-5.md:113: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-6.md at 032d011, against docs/handoffs/template.md at 032d011
docs/handoffs/box-1-pass-6.md:303: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
docs/handoffs/box-1-pass-7.md at d94be11, against docs/handoffs/template.md at d94be11
docs/handoffs/box-1-pass-7.md:179: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
exit=1
```

5. The first command below checks pass 6's work at the commit that merged it, and the second checks it at a later commit, by which other work had changed all three of its files. The first finds them the same, and the second finds them different. Each prints its lines below and exits 1.

```sh
dotnet run scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-6.md --base 032d011 --against b838ca4
```

```text
docs/handoffs/box-1-pass-6.md at 032d011, against docs/handoffs/template.md at 032d011
docs/handoffs/box-1-pass-6.md:64: note: same at b838ca4: Directory.Packages.props
docs/handoffs/box-1-pass-6.md:65: note: same at b838ca4: docs/state.md
docs/handoffs/box-1-pass-6.md:66: note: same at b838ca4: README.md
docs/handoffs/box-1-pass-6.md:303: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
1 finding.
```

```sh
dotnet run scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-6.md --base 032d011 --against 9b26f25
```

```text
docs/handoffs/box-1-pass-6.md at 032d011, against docs/handoffs/template.md at 032d011
docs/handoffs/box-1-pass-6.md:64: R5: different at 9b26f25: Directory.Packages.props hashes to 5e07c31aa4c846fd7abdddc9a136530c34b65ad310138ca9d286488dfda0af29 ("Each hash in the hash list equals its appendix's hash")
docs/handoffs/box-1-pass-6.md:65: R5: different at 9b26f25: docs/state.md hashes to 96bbe4d3f6e8b0966cf9cc66414f853fd3bc8b4d7d734cbc6a845bd981874ac1 ("Each hash in the hash list equals its appendix's hash")
docs/handoffs/box-1-pass-6.md:66: R5: different at 9b26f25: README.md hashes to 42f10b2ae6d7fa4a129a6bac2b1c8931d67e10004b693b0452c942dba40a26fa ("Each hash in the hash list equals its appendix's hash")
docs/handoffs/box-1-pass-6.md:303: R1: "## Report skeleton" is missing before this line ("The template's level-2 headings stand in the template's order")
4 findings.
```

6. `dotnet run scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-8.md --base BASE --against HEAD` exits 0. Its first line says that it read this handoff and the template at `BASE`. A line for each of the two files in check 2 then says `note: same at` the commit and the path, and its last line says `No findings.`
7. `git status --porcelain` prints nothing.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing a tool and its skill for an owner whose yes on this handoff's pull request froze every word of them. Place them, check them, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices or the edits, and do not give the tool a feature beyond its appendix. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: the state page's open item on `handoff-lint`, whose trigger is the first slice's handoff. That handoff belongs to good state 5, and it will place many files by hash. Today a thread that drafts a handoff, a pass and a look-over each check that by hand.
- Decided before this pass: that `handoff-lint` comes in, in a small pass before the first slice, and that a handoff naming it counts as Erik naming it, under "The charter" in `docs/rulings/box-1.md`. The four entries under "Proposed in the handoff checker's handoff" there are ruled by this freeze.
- **Where the files come from.** Appendix A is `scripts/handoff-lint.cs` at CritterCards' commit `c779642`, its `main` on 2026-12-23. Its first comment now says so, and R4 has one more line of code and a comment on it. Appendix B is that commit's `SKILL.md`, with this repo's known findings, a line on exit 1 with no finding printed, and pass 1's handoff out of scope.
- **What the tool found on this repo's handoffs**, run unchanged over all eight, each at its base commit:
  - It reads this repo's awk line, which is not CritterCards', from the template, so nothing had to change for that.
  - Seven have no `## Report skeleton`, which the template ends with. Their reports still came out in its form. Erik's yes on this handoff rules those seven as known findings, and from this one on a handoff has the section.
  - Two of the seven, for spikes 2 and 4, have no appendix and so no awk line, and it called that a mistake on R4. That is the one change: a handoff with no appendix, no row in the Task table and no awk line now passes R4.
  - Pass 1's handoff is older than the template, so the tool cannot read it, and exits 2.
- The changed tool, with `--against`, found every file that passes 2, 4, 6 and 7 placed the same at the commit that merged it.
- **What stays in CritterCards:** the tool's EC, its eval set and its harness. They read CritterCards' own handoffs by commit, so they do not run here. The changed tool passed all 12 of that harness's checks on 2026-12-23, in a scratch clone.
- **Seeded faults on this repo's handoffs.** A script put one mistake at a time into copies of pass 2, 3, 5, 6 and 7's handoffs, with the report skeleton added, and of this one: each heading, fence, table row, awk line and hash was taken out, doubled or cut by its last character, and one line in each appendix was changed. Of 250 copies, 202 gave a finding. The other 48 still place the same files, such as one whose fence says `xm` for `xml`. A deleted fence in the report skeleton gives seven findings for its one mistake.
- Checked before the freeze: on 2026-12-23, in a container of the .NET SDK 11.0.101 image on Linux, in a scratch clone. The whole pass was rehearsed from this file, and checks 1 to 7 came out as written. Git Bash was not tried. CritterCards' pass ran its version of the tool there.
- Not in this pass: a line in `docs/handoffs/template.md` that has every handoff name `handoff-lint`, which is for Erik to rule once the tool has been used; the EC, the eval set and the harness; a CI workflow, which comes with the first specs. The glossary's terms, the rulings and `docs/skills/triage.md` came in with this handoff.
- Skills run while drafting: none. This is not Critter Stack code, and the JasperFx AI skills are not in the cloud thread. The tool was run as a script.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. It may save a check's output to a file outside the repo, to compare it or to paste it.

## Constraints

- Touch nothing this handoff does not name. Under `.claude/`, only the one `SKILL.md`: no settings, no hook, no other skill. No project, no package reference, no pin, no CI workflow, no NuGet package in the script, and no change to the glossary, the rulings, the template, the triage or any other handoff.
- Use no JasperFx AI skill: none of this is Critter Stack code. The one skill this pass runs is `handoff-lint`, once, over this handoff. Log it in the report's skills log, under Constraints. What it finds changes no file.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: stop if a check cannot run at all, if a hash does not match after a file is placed with the command above, if a line to be replaced or removed is not there word for word, or if check 3, 4, 5 or 6 does not come out as it says. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- This pass needs no Docker.

---

## Appendix A — `scripts/handoff-lint.cs`

````csharp
// handoff-lint: a handoff's structure and appendices against docs/handoffs/template.md, and the files a pass placed
// against the handoff's hash list. Carried over from CritterCards at c779642, with one change, to R4. Its rules, R1 to R5,
// are in https://github.com/erikshafer/CritterCards/blob/c779642/docs/skills/handoff-lint/ec.md.
// Run at the repo root:
//   dotnet run scripts/handoff-lint.cs -- <handoff>                                    a draft, as it stands on disk
//   dotnet run scripts/handoff-lint.cs -- <handoff> --base <commit>                    a frozen handoff, at its base commit
//   dotnet run scripts/handoff-lint.cs -- <handoff> --base <commit> --against <commit> and each file placed, at a commit
// The template is read where the handoff is: on disk for a draft, at the base commit for a frozen one.
// --template-at <commit> reads it at another commit. --hashes prints each appendix's hash and nothing else.
// Exit code: 0 with no findings, 1 with findings, 2 when the handoff, the template or a commit cannot be read; 2 wins.
// A finding is one line, "path:line: rule: message", and a note is one line that is not a finding.
// It changes nothing: it calls git only to read, through show, cat-file, rev-parse and ls-tree.

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

const string TemplatePath = "docs/handoffs/template.md";

Console.OutputEncoding = new UTF8Encoding(false);
try
{
    var options = Options.Parse(args);
    var baseCommit = options.Base is null ? null : Git.Commit(options.Base);
    if (baseCommit is not null) Git.RequireAdds(baseCommit, options.Handoff);
    var templateCommit = options.TemplateAt is null ? baseCommit : Git.Commit(options.TemplateAt);

    var template = Document.Parse(Read(TemplatePath, templateCommit));
    var handoff = Document.Parse(Read(options.Handoff, baseCommit), template.HeadingsAfterAppendices());
    if (options.Hashes)
    {
        foreach (var a in handoff.Appendices.Where(a => a.Fault is null)) Console.WriteLine($"{a.Hash}  {a.Path}");
        return handoff.Appendices.All(a => a.Fault is null) ? 0 : 1;
    }

    Console.WriteLine($"{options.Handoff} {Where(baseCommit)}, against {TemplatePath} {Where(templateCommit)}");

    var lint = new Lint(options.Handoff, handoff, template);
    lint.Check(noteUnplaced: options.Against is null);
    var unread = options.Against is null ? null : Against(lint, options.Handoff, handoff, options.Against);
    foreach (var line in lint.Lines()) Console.WriteLine(line);
    Console.WriteLine(lint.Count switch { 0 => "No findings.", 1 => "1 finding.", var n => $"{n} findings." });
    if (unread is not null) throw new Unreadable(unread);
    return lint.Count == 0 ? 0 : 1;
}
catch (Unreadable e)
{
    Console.Error.WriteLine($"Could not finish the check: {e.Message}");
    return 2;
}

static string Where(string? commit) => commit is null ? "on disk" : $"at {commit[..7]}";

static string Read(string path, string? commit)
{
    if (commit is not null)
        return Decode(Git.Blob(commit, path) ?? throw new Unreadable($"{path} is not in {commit[..7]}."), path);
    try
    {
        // A draft saved with Windows line endings is read as git will keep it, since .gitattributes sets eol=lf.
        return Decode(File.ReadAllBytes(path), path).Replace("\r\n", "\n");
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        throw new Unreadable(e.Message);
    }
}

static string Decode(byte[] bytes, string path)
{
    try { return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes); }
    catch (DecoderFallbackException) { throw new Unreadable($"{path} is not UTF-8."); }
}

// Compares each path in the hash list, and the handoff itself, with a commit. Gives the reason when it cannot be read.
static string? Against(Lint lint, string path, Document handoff, string against)
{
    try
    {
        var commit = Git.Commit(against);
        foreach (var entry in handoff.HashList)
        {
            var bytes = Git.Blob(commit, entry.Path);
            if (bytes is null)
                lint.Find(entry.Line, "R5", $"absent at {commit[..7]}: {entry.Path}");
            else if (Hash.Of(bytes) is var hash && hash != entry.Hash)
                lint.Find(entry.Line, "R5", $"different at {commit[..7]}: {entry.Path} hashes to {hash}");
            else
                lint.Note(entry.Line, $"same at {commit[..7]}: {entry.Path}");
        }

        var copy = Git.Blob(commit, path);
        var lines = copy is null ? [] : Document.Split(Decode(copy, path));
        var same = lines.Zip(handoff.Text).TakeWhile(p => p.First == p.Second).Count();
        if (copy is null)
            lint.Find(1, "R5", $"absent at {commit[..7]}: this handoff");
        else if (same < Math.Max(lines.Length, handoff.Text.Length))
            lint.Find(Math.Min(same + 1, handoff.Text.Length), "R5",
                $"different at {commit[..7]}: this handoff, which is not edited after its freeze; read here at its base commit");
        return null;
    }
    catch (Unreadable e) { return e.Message; }
}

// What the tool finds, by rule.
class Lint(string path, Document handoff, Document template)
{
    // Each rule in the words of the EC's table, which every finding quotes.
    private static readonly Dictionary<string, string> Rules = new()
    {
        ["R1"] = "The template's level-2 headings stand in the template's order",
        ["R2"] = "Each appendix opens and closes with one four-backtick line",
        ["R3"] = "Each appendix has one row in the Task table, and each row has an appendix",
        ["R4"] = "The awk line stands word for word",
        ["R5"] = "Each hash in the hash list equals its appendix's hash",
    };

    private readonly List<(int Line, string Text)> _lines = [];

    public int Count { get; private set; }

    public void Find(int line, string rule, string message)
    {
        Count++;
        _lines.Add((line, $"{path}:{line}: {rule}: {message} (\"{Rules[rule]}\")"));
    }

    public void Note(int line, string message) => _lines.Add((line, $"{path}:{line}: note: {message}"));

    public IEnumerable<string> Lines() => _lines.OrderBy(l => l.Line).Select(l => l.Text);

    public void Check(bool noteUnplaced)
    {
        Headings();
        Fences();
        Table();
        AwkLine();
        Hashes(noteUnplaced);
    }

    // R1. The headings are lined up with the template's. One that is missing is found where it should stand.
    private void Headings()
    {
        var expected = template.Headings.Select(h => h.Text)
            .Where(t => t != Document.AppendixMark || handoff.Appendices.Count > 0).ToList();
        var actual = handoff.Headings;
        var common = new int[actual.Count + 1, expected.Count + 1];
        for (var i = actual.Count - 1; i >= 0; i--)
            for (var j = expected.Count - 1; j >= 0; j--)
                common[i, j] = actual[i].Text == expected[j]
                    ? common[i + 1, j + 1] + 1
                    : Math.Max(common[i + 1, j], common[i, j + 1]);

        var extra = new List<Heading>();
        var missing = new List<string>();
        for (int i = 0, j = 0; i < actual.Count || j < expected.Count;)
        {
            if (i < actual.Count && j < expected.Count && actual[i].Text == expected[j])
            {
                Settle(actual[i].Line);
                (i, j) = (i + 1, j + 1);
            }
            else if (j == expected.Count || (i < actual.Count && common[i + 1, j] >= common[i, j + 1])) extra.Add(actual[i++]);
            else missing.Add(expected[j++]);
        }
        Settle(handoff.Text.Length);

        var form = template.Appendices.FirstOrDefault()?.Heading ?? throw new Unreadable("The template has no appendix heading.");
        foreach (var a in handoff.Appendices.Where(a => !a.WellFormed))
            Find(a.Line, "R1", $"\"{a.Heading}\" is not in the template's form, \"{form}\"");

        void Settle(int next)
        {
            missing.RemoveAll(m => actual.Any(h => h.Text == m));
            foreach (var h in extra)
            {
                if (expected.Contains(h.Text)) Find(h.Line, "R1", $"\"{h.Text}\" is out of the template's order");
                else if (missing.Count == 0) Find(h.Line, "R1", $"\"{h.Text}\" is not a heading of the template");
                else
                {
                    Find(h.Line, "R1", $"\"{h.Text}\" stands where the template has \"{missing[0]}\"");
                    missing.RemoveAt(0);
                }
            }
            foreach (var m in missing) Find(next, "R1", $"\"{m}\" is missing before this line");
            extra.Clear();
            missing.Clear();
        }
    }

    // R2. The awk line takes the first line that starts "## Appendix X ", so no other line up to the end may.
    private void Fences()
    {
        foreach (var a in handoff.Appendices)
        {
            if (a.Fault is { } fault) { Find(fault.Line, "R2", fault.Message); continue; }
            if (!a.WellFormed) continue;
            foreach (var (index, line) in handoff.Text.Take(a.End).Index())
                if (line.StartsWith($"## Appendix {a.Letter} ") && handoff.Appendices.All(x => x.Line != index + 1))
                {
                    Find(index + 1, "R2", $"the awk line would take this line for Appendix {a.Letter}'s heading");
                    break;
                }
        }

        // A block with no heading is an appendix whose heading is gone when the hash list has it; R3 then finds its row.
        // After the last appendix it is the template's next part when that one's heading is gone; R1 then finds it.
        var last = handoff.Appendices.LastOrDefault()?.Line;
        var headless = template.HeadingsAfterAppendices().Any(t => handoff.Headings.All(h => h.Text != t));
        foreach (var block in handoff.Strays.Where(b => (!headless || b.Line < last) && handoff.HashList.All(e => e.Hash != b.Hash || HasAppendix(e.Path))))
            Find(block.Line, "R2", "this block stands under an appendix that already has its text");

        bool HasAppendix(string path) => handoff.Appendices.Any(a => a.Path == path);
    }

    // R3. One mistake can part a row from its appendix in several ways, so the two are paired by all they share first:
    // letter and path, then path, then letter. What is left has no pair.
    private void Table()
    {
        if (handoff.Appendices.Count == 0 && handoff.Rows.Count == 0) return;
        if (template.TableHeader is not { } columns) throw new Unreadable("The template has no Task table.");
        if (handoff.TableHeader?.Text != columns.Text)
            Find(handoff.TableHeader?.Line ?? handoff.Rows.FirstOrDefault()?.Line ?? 1, "R3",
                $"the Task table does not have the template's columns, \"{columns.Text}\"");
        foreach (var line in handoff.Broken) Find(line, "R3", "this line breaks the row above it in two");

        var rows = handoff.Rows.ToList();
        var appendices = handoff.Appendices.Where(a => !a.Repeated).ToList();
        Pair((row, a) => row.Letter == a.Letter && row.Path == a.Path, (_, _) => { });
        Pair((row, a) => row.Path is not null && row.Path == a.Path, (row, a) =>
        {
            // The one whose letter is out of turn is the one at fault. R1 has found a heading that is not in form.
            if (!a.WellFormed) return;
            var line = row.Letter == Document.Letter(handoff.Rows.IndexOf(row)) ? a.Line : row.Line;
            Find(line, "R3", $"{a.Path} is Appendix {a.Letter}, and its row says {row.Letter}");
        });
        Pair((row, a) => row.Letter == a.Letter, (row, a) =>
        {
            // The heading is at fault when another has its path, or when the hash list has the row's path and not its own.
            var heading = row.Path is not null && (a.Path is null || handoff.Appendices.Count(x => x.Path == a.Path && !x.Repeated) > 1
                || (handoff.Lists(row.Path) && !handoff.Lists(a.Path)));
            if (a.WellFormed || row.Path is null)
                Find(heading ? a.Line : row.Line, "R3",
                    $"Appendix {a.Letter} is {a.Path ?? "no path"}, and its row says {row.Path ?? "no path"}");
            if (heading) a.Path = row.Path;
        });
        Pair((_, a) => !a.WellFormed, (row, a) => a.Path = row.Path);

        foreach (var row in rows)
            Find(row.Line, "R3", handoff.Rows.Any(r => r != row && r.Letter == row.Letter)
                ? $"there is already a row for Appendix {row.Letter}" : $"there is no Appendix {row.Letter}");

        // A blank line ends a table, and every row after it is then outside: one mistake, so one finding.
        var outside = appendices.Where(a => handoff.RowsOutside.Any(r => r.Letter == a.Letter)).ToList();
        if (outside.Count > 0)
            Find(outside[0].Line, "R3", $"the row for Appendix {string.Join(", ", outside.Select(a => a.Letter))} is outside the table, "
                + $"at line {handoff.RowsOutside.First(r => r.Letter == outside[0].Letter).Line}");
        foreach (var a in appendices.Except(outside))
            Find(a.Line, "R3", handoff.Appendices.Any(x => x.Line < a.Line && x.Letter == a.Letter)
                ? $"there is already an Appendix {a.Letter}" : $"Appendix {a.Letter} has no row");

        void Pair(Func<Row, Appendix, bool> match, Action<Row, Appendix> report)
        {
            foreach (var row in rows.ToList())
                if (appendices.FirstOrDefault(a => match(row, a)) is { } a)
                {
                    rows.Remove(row);
                    appendices.Remove(a);
                    report(row, a);
                }
        }
    }

    // R4. The template's line, with this handoff's file name in place of the template's. A handoff that places no file from
    // an appendix, as a spike's may, needs none.
    private void AwkLine()
    {
        if (handoff.Appendices.Count == 0 && handoff.Rows.Count == 0 && handoff.AwkLines.Count == 0) return;
        var line = template.AwkLines.FirstOrDefault()?.Text ?? throw new Unreadable("The template has no awk line.");
        var expected = Regex.Replace(line, @"[^\s/]+\.md(?= > FILE$)", Path.GetFileName(path));
        if (handoff.AwkLines.Count == 0)
            Find(handoff.Headings.FirstOrDefault()?.Line ?? 1, "R4", $"there is no awk line; it is: {expected}");
        foreach (var l in handoff.AwkLines.Where(l => l.Text != expected))
            Find(l.Line, "R4", $"this is not the template's line, which is: {expected}");
    }

    // R5. The list is read both ways: each hash against its appendix, and each appendix for its hash. An appendix whose
    // fences are at fault has no text to hash, so its hash is left alone.
    private void Hashes(bool noteUnplaced)
    {
        var placed = handoff.Appendices.Where(a => a.Path is not null && !a.Repeated).ToList();
        var unlisted = placed.Where(a => !handoff.Lists(a.Path!)).ToList();
        foreach (var entry in handoff.HashList)
        {
            if (!entry.WellFormed)
                Find(entry.Line, "R5", $"this is not a line sha256sum prints: 64 hex digits, two spaces and the path");
            else if (handoff.HashList.Any(e => e.Line < entry.Line && e.Hash == entry.Hash && e.Path == entry.Path))
                Find(entry.Line, "R5", $"{entry.Path} is listed twice");
            else if (unlisted.FirstOrDefault(u => u.Hash == entry.Hash) is { } u)
            {
                unlisted.Remove(u);
                Find(entry.Line, "R5", $"{entry.Path} is listed with the hash of Appendix {u.Letter}, {u.Path}");
            }
            else if (placed.FirstOrDefault(a => a.Path == entry.Path) is { } a)
            {
                if (a.Fault is null && a.Hash != entry.Hash)
                    Find(entry.Line, "R5", $"{entry.Path} is listed as {entry.Hash}, and Appendix {a.Letter} hashes to {a.Hash}");
            }
            else if (noteUnplaced) Note(entry.Line, $"{entry.Path}: no appendix: checked only with --against");
        }
        foreach (var a in unlisted) Find(a.Line, "R5", $"the hash list has no hash for Appendix {a.Letter}, {a.Path}");
    }
}

record Heading(int Line, string Text);
record Row(int Line, string Letter, string? Path);
record HashEntry(int Line, string Hash, string Path, bool WellFormed);
record Block(int Line, string Hash);
record Fault(int Line, string Message);

class Appendix
{
    public required int Line { get; init; }
    public required string Heading { get; init; }
    public required string Letter { get; init; }
    public required bool WellFormed { get; init; }
    public string? Path { get; set; }
    public Fault? Fault { get; set; }

    // The same heading stands again on the next line, where R2 finds it; that one is read as the appendix.
    public bool Repeated { get; set; }
    public int End { get; set; }
    public string Hash { get; set; } = "";
}

// A handoff, or the template, read into the parts the rules speak of. Lines are counted from 1.
class Document
{
    public const string AppendixMark = "## Appendix";
    private const string Four = "````";

    private string[]? _after;
    private bool _inTable;

    public required string[] Text { get; init; }
    public List<Heading> Headings { get; } = [];
    public List<Appendix> Appendices { get; } = [];
    public List<Block> Strays { get; } = [];
    public List<Row> Rows { get; } = [];
    public List<Row> RowsOutside { get; } = [];
    public List<int> Broken { get; } = [];
    public List<HashEntry> HashList { get; } = [];
    public List<Heading> AwkLines { get; } = [];
    public Heading? TableHeader { get; private set; }

    public bool Lists(string path) => HashList.Any(e => e.Path == path);

    public static string[] Split(string text) => (text.EndsWith('\n') ? text[..^1] : text).Split('\n');

    // A to Z, then AA, AB and on.
    public static string Letter(int index) =>
        index < 26 ? $"{(char)('A' + index)}" : Letter(index / 26 - 1) + (char)('A' + index % 26);

    public IEnumerable<string> HeadingsAfterAppendices() =>
        Headings.Select(h => h.Text).SkipWhile(t => t != AppendixMark).Skip(1);

    // A handoff is read with the headings the template has after its appendices, since they end the last appendix even
    // when its closing line is gone. The template is read with none: its one appendix is a form, with no file in it.
    public static Document Parse(string text, IEnumerable<string>? afterAppendices = null)
    {
        var document = new Document { Text = Split(text), _after = afterAppendices?.ToArray() };
        document.Parse();
        return document;
    }

    private void Parse()
    {
        string? fence = null;
        for (var i = 0; i < Text.Length; i++)
        {
            var line = Text[i];
            if (Appendices.Count == 0) ReadTask(line, i + 1);
            if (fence is not null)
            {
                if (Regex.IsMatch(line, $@"^ {{0,3}}{fence}{fence[0]}*\s*$")) fence = null;
            }
            else if (_after is not null && line.StartsWith(Four) && ReadStray(i) is { } close) i = close;
            else if (Regex.Match(line, @"^ {0,3}(`{3,}(?=[^`]*$)|~{3,})") is { Success: true } open) fence = open.Groups[1].Value;
            else if (IsAppendixHeading(line)) i = ReadAppendix(i);
            else if (line.StartsWith("## ")) Headings.Add(new Heading(i + 1, line.TrimEnd()));
        }
    }

    // The parts of the Task section, all of which come before the first appendix. Each is told by what it holds, not by its
    // exact form, so that a damaged one is found where it stands and not as missing. They are read inside a fenced block
    // or not, so that a fence left open does not hide them.
    private void ReadTask(string line, int number)
    {
        if (Regex.IsMatch(line, @"\bawk\b.*(\bindex\(|## Appendix X)")) AwkLines.Add(new Heading(number, line));
        if (Regex.Match(line, @"^\W*(?:sha256:)?([0-9A-Za-z]{40,}|(?=\S*\d)[0-9a-f]{6,}\S*)\s+[*`]?([^\s`]+)") is { Success: true } hash)
            HashList.Add(new HashEntry(number, hash.Groups[1].Value, hash.Groups[2].Value, Regex.IsMatch(line, @"^[0-9a-f]{64}  \S+$")));

        var cells = line.Split('|').Select(c => c.Trim()).ToArray();
        var isRow = cells.Length > 2 && Regex.IsMatch(cells[1], "^[A-Z]{1,2}$");
        if (TableHeader is null && (line.StartsWith("| Appendix ") || isRow))
        {
            // The header is the line above the rule above the first row, whatever it says.
            TableHeader = isRow && number > 2 ? new Heading(number - 2, Text[number - 3]) : new Heading(number, line);
            _inTable = true;
            if (!isRow) return;
        }
        if (line.Trim().Length == 0) _inTable = false;
        else if (_inTable && !line.TrimStart().StartsWith('|')) Broken.Add(number);
        else if (isRow || (_inTable && !Regex.IsMatch(line, @"^[|\s:-]+$")))
            (_inTable ? Rows : RowsOutside).Add(new Row(number, cells[1],
                Regex.Match(cells.ElementAtOrDefault(2) ?? "", "^`([^`]+)`$") is { Success: true } path ? path.Groups[1].Value : null));
    }

    // Reads a four-backtick block that no appendix's heading opens, and gives the index of its last line. It is an appendix
    // whose opening line has slipped above its heading, or a block under an appendix that already has its text.
    private int? ReadStray(int open)
    {
        var first = Next(open + 1, l => l.Trim().Length > 0);
        var close = Math.Min(Next(open + 1, l => l.StartsWith(Four)), Text.Length - 1);
        if (IsAppendixHeading(At(first)))
        {
            AddAppendix(first).Fault = new Fault(open + 1, "the line that opens the appendix stands above its heading");
            return close;
        }
        if (Headings.LastOrDefault()?.Text != AppendixMark) return null;
        Strays.Add(new Block(open + 1, HashOf(open, close)));
        return close;
    }

    private Appendix AddAppendix(int index)
    {
        var heading = Text[index].TrimEnd();
        var form = Regex.Match(heading, @"^#+\s*Appendix\s*([A-Z]*)[^`]*(?:`([^`]+)`)?", RegexOptions.IgnoreCase);
        var appendix = new Appendix
        {
            Line = index + 1,
            Heading = heading,
            Letter = form.Groups[1].Value,
            Path = form.Groups[2].Success ? form.Groups[2].Value : null,
            WellFormed = Regex.IsMatch(heading, "^## Appendix [A-Z]+ — `[^`]+`$"),
        };
        Appendices.Add(appendix);
        if (Headings.LastOrDefault()?.Text != AppendixMark) Headings.Add(new Heading(index + 1, AppendixMark));
        return appendix;
    }

    // Reads the appendix whose heading is at index start, and gives the index of its last line. What the awk line takes
    // is the text between the first two lines that start with four backticks, so that is what is read here.
    private int ReadAppendix(int start)
    {
        var appendix = AddAppendix(start);
        if (_after is null) return start;

        // Other text may stand before the opening line, since the awk line passes over it.
        var end = Next(start + 1, IsPartHeading);
        var open = Next(start + 1, l => l.StartsWith(Four));
        var first = Next(start + 1, l => l.Trim().Length > 0);
        appendix.Repeated = At(first).TrimEnd() == appendix.Heading;
        if (open >= end || !IsOpening(At(open)))
            return Stop(At(open).StartsWith(Four + "`") && open < end ? open : first,
                "the line that opens the appendix, four backticks and a language, does not stand here");

        var close = Next(open + 1, l => l.StartsWith(Four));
        if (close >= end && (close == Text.Length || !IsClosing(At(close))))
            return Stop(LastText(end), "the appendix is not closed by a line of four backticks after this line");
        if (!IsClosing(At(close)))
            return Stop(close, "this line starts with four backticks inside the appendix, or closes it with more than four");

        // A second closing line before the next opening one means that this was not the end of the text.
        end = Next(close + 1, IsPartHeading);
        var next = Next(close + 1, l => l.StartsWith(Four));
        if (next < end && IsClosing(At(next)))
            return Stop(LastText(next) == close ? next : close, "the appendix has more than one line of four backticks to close it");

        appendix.End = close + 1;
        appendix.Hash = HashOf(open, close);
        return close;

        int Stop(int index, string message)
        {
            appendix.Fault = new Fault(Math.Min(index + 1, Text.Length), message);
            return end - 1;
        }
    }

    private string HashOf(int open, int close) =>
        Hash.Of(Encoding.UTF8.GetBytes(string.Concat(Text[Math.Min(open + 1, close)..close].Select(l => l + "\n"))));

    private static bool IsOpening(string line) => Regex.IsMatch(line, "^````[^`]+$");

    private static bool IsClosing(string line) => line.TrimEnd() == Four;

    private string At(int index) => index < Text.Length ? Text[index] : "";

    private int Next(int from, Func<string, bool> match)
    {
        while (from < Text.Length && !match(Text[from])) from++;
        return Math.Min(from, Text.Length);
    }

    // The last line before an index that holds text, a rule between appendices left out.
    private int LastText(int before)
    {
        do before--; while (Text[before].Trim() is "" or "---");
        return before;
    }

    private static bool IsAppendixHeading(string line) => Regex.IsMatch(line, @"^#+\s*Appendix\b", RegexOptions.IgnoreCase);

    // The headings that can follow an appendix: another one, or one the template has after them.
    private bool IsPartHeading(string line) =>
        IsAppendixHeading(line) || _after!.Contains(line.TrimEnd());
}

static class Hash
{
    public static string Of(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
}

// Every call to git, each one a read.
static class Git
{
    public static string Commit(string name) =>
        Run("rev-parse", "--verify", "--quiet", name + "^{commit}") is { } id
            ? Encoding.ASCII.GetString(id).Trim()
            : throw new Unreadable($"There is no commit {name} here.");

    // The file's bytes at a commit, or null when the commit does not have it.
    public static byte[]? Blob(string commit, string path) =>
        Run("ls-tree", "--full-tree", commit, "--", path) is { Length: > 0 }
            ? Run("cat-file", "blob", $"{commit}:{path}") ?? throw new Unreadable($"{path} at {commit[..7]} cannot be read.")
            : null;

    // A base commit is the one that adds the handoff. A later one could hold a copy the pass has edited.
    public static void RequireAdds(string commit, string path)
    {
        if (Run("rev-parse", "--verify", "--quiet", commit + "^") is null)
        {
            if (Run("rev-parse", "--is-shallow-repository") is { } shallow && Encoding.ASCII.GetString(shallow).Trim() == "true")
                throw new Unreadable($"This clone is too shallow to show that {commit[..7]} is the handoff's base commit.");
        }
        else if (Blob(commit + "^", path) is not null)
            throw new Unreadable($"{commit[..7]} is not the base commit of {path}: the commit before it already has the file.");
    }

    private static byte[]? Run(string command, params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var a in arguments.Prepend(command)) start.ArgumentList.Add(a);
            using var git = Process.Start(start)!;
            var errors = git.StandardError.ReadToEndAsync();
            using var output = new MemoryStream();
            git.StandardOutput.BaseStream.CopyTo(output);
            git.WaitForExit();
            errors.Wait();
            return git.ExitCode == 0 ? output.ToArray() : null;
        }
        catch (System.ComponentModel.Win32Exception e) { throw new Unreadable($"git did not start: {e.Message}"); }
    }
}

record Options(string Handoff, string? Base, string? Against, string? TemplateAt, bool Hashes)
{
    public static Options Parse(string[] args)
    {
        string? handoff = null;
        var hashes = false;
        var commits = new Dictionary<string, string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--hashes") hashes = true;
            else if (args[i] is "--base" or "--against" or "--template-at")
            {
                var name = args[i];
                if (++i == args.Length || args[i].StartsWith('-') || !commits.TryAdd(name, args[i]))
                    throw new Unreadable($"{name} takes one commit.");
            }
            else if (args[i].StartsWith('-') || handoff is not null) throw new Unreadable($"\"{args[i]}\" is not an option.");
            else handoff = args[i].Replace('\\', '/');
        }
        if (handoff is null) throw new Unreadable("Name one handoff, such as docs/handoffs/box-6-pass-1.md.");
        if (commits.ContainsKey("--against") && !commits.ContainsKey("--base"))
            throw new Unreadable("--against needs --base: the hash list is read at the handoff's base commit.");
        return new Options(handoff, commits.GetValueOrDefault("--base"), commits.GetValueOrDefault("--against"),
            commits.GetValueOrDefault("--template-at"), hashes);
    }
}

class Unreadable(string message) : Exception(message);
````

---

## Appendix B — `.claude/skills/handoff-lint/SKILL.md`

````markdown
---
name: handoff-lint
description: Checks a handoff's structure, appendices and hash list against the handoff template, and the files a pass placed against the hash list. Use before a handoff freezes, once a pass has placed its files, and at a look-over.
argument-hint: <handoff> [base commit] [commit to check]
disable-model-invocation: true
---

# handoff-lint

Checks one handoff with `scripts/handoff-lint.cs`, and says what its findings mean. It reports. It never edits a handoff and never changes a hash.

## Run it

Run one of these at the repo root. Take the handoff's path from the request, or ask for it.

- **A draft**, before its freeze. It is read as it stands on disk:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md
  ```

- **A frozen handoff.** `BASE` is its base commit, the commit on `main` that adds it:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE
  ```

- **A pass's work**, by the pass itself or at a look-over. `HEAD` is the last commit of the pass's branch, not a later `main`, where other work may have changed the same files:

  ```sh
  dotnet run scripts/handoff-lint.cs -- docs/handoffs/<handoff>.md --base BASE --against HEAD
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
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-8-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 8 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from the last like pass's actual, which it names>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
