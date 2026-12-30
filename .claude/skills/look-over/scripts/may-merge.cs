#:property PublishAot=false
// may-merge: whether a pull request may merge on its look-over's verdict alone, as far as a program can see.
// It reads the verdict that the look-over kept, holds it against the form in ../assets/verdict-template.md, and holds the
// branch against what the verdict says of it. The conditions are in AGENTS.md, under "Who says yes".
// Run at the repo root, with everything committed and the base fetched:
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- <number>                                  against origin/main, at HEAD
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- <number> --base <commit> --head <commit>  the same for any two commits
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form <file>                             the form alone, of a file on disk
// Exit code: 0 when nothing it can see stands in the way, 1 when the merge waits for Erik, 2 when it must not merge as it
// stands or can't be read. 2 wins. With --form it is 0 or 2.
// It doesn't see whether CI is green, whether a box is open, what a deviation in the report means, or what a handoff decides
// beyond the files it names. The look-over does.
// A handoff's verdict has four conditions since its freeze may merge without Erik's yes. Those kept before that have one row,
// and break today's form.
// It changes nothing: it calls git only to read.

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = new UTF8Encoding(false);
var stops = new List<string>();
var waits = new List<string>();
try
{
    if (args is ["--form", var file])
    {
        Verdict.Read(File.ReadAllText(file), stops);
        return End();
    }

    string? number = null, @base = "origin/main", tip = "HEAD";
    for (var i = 0; i < args.Length; i++)
        if (args[i] == "--base" && i + 1 < args.Length) @base = args[++i];
        else if (args[i] == "--head" && i + 1 < args.Length) tip = args[++i];
        else if (number is null && Regex.IsMatch(args[i], "^[0-9]+$")) number = args[i];
        else throw new Unreadable($"I don't know \"{args[i]}\". The lines at the top of this script say how to run it.");
    if (number is null) throw new Unreadable("Give the pull request's number.");

    var head = Git.Commit(tip);
    var from = Git.Line("merge-base", Git.Commit(@base), head);
    // A second look-over of the same pull request keeps its verdict as <number>-2.md, and so on. The last one counts.
    var path = Git.Files(head, "docs/look-overs/").Select(f => Regex.Match(f, $"^docs/look-overs/{number}(?:-([0-9]+))?\\.md$"))
        .Where(m => m.Success).MaxBy(m => m.Groups[1].Success ? int.Parse(m.Groups[1].Value) : 1)?.Value
        ?? throw new Unreadable($"There is no docs/look-overs/{number}.md at {head[..7]}.");
    Console.WriteLine($"{path} at {head[..7]}, from {from[..7]}");

    var verdict = Verdict.Read(Git.Text(head, path)!, stops);
    if (verdict.Title is not null && !verdict.Title.StartsWith($"PR {number},")) stops.Add($"The verdict is about {verdict.Title}.");
    if (verdict.Word == "Hold") stops.Add("The verdict is Hold.");
    if (verdict.MergesOn?.StartsWith("Erik's yes") == true) waits.Add($"The verdict says so: {verdict.MergesOn}.");
    if (verdict.LookedAt is null) return End();
    var looked = Git.Commit(verdict.LookedAt);
    if (Git.Line("merge-base", looked, head) != looked)
    {
        stops.Add($"{looked[..7]}, the commit looked at, isn't on this branch.");
        return End();
    }

    AfterTheLook();
    WhatItIs();
    return End();

    // Nothing came after the commit looked at but the verdict, new lines in the open items, and mends that it names.
    void AfterTheLook()
    {
        var after = Git.Changes(looked, head);
        foreach (var change in after.Where(c => c.Path != path))
        {
            var removed = change.Kind == 'D' ? [] : Git.Lines(looked, head, change.Path, '-');
            if (change.Path == "docs/open-items.md" && change.Kind == 'M' && removed.Length == 0) continue;
            if (!verdict.Mended.Contains(change.Path))
                stops.Add($"{change.Path} changed after {looked[..7]}, and the verdict doesn't name it under Mended.");
            else if (change.Kind != 'M' || !change.Path.EndsWith(".md") || Fenced(looked) != Fenced(head))
                waits.Add($"The look-over's mend to {change.Path} is more than a mend to a text.");
            string Fenced(string commit) => change.Path.StartsWith("docs/handoffs/") ? Code(Git.Text(commit, change.Path)!) : "";
        }
        foreach (var mended in verdict.Mended.Where(m => after.All(c => c.Path != m)))
            stops.Add($"The verdict names {mended} under Mended, and it didn't change after {looked[..7]}.");
    }

    // A handoff waits for Erik when it, or the pull request that brings it, changes a file on his list, and when what ran on his
    // PC isn't what freezes. A pass does when it changes a file on his list in words that its handoff doesn't give.
    void WhatItIs()
    {
        var changes = Git.Changes(from, head).Where(c => !c.Path.StartsWith("docs/look-overs/")).ToList();
        var reports = changes.Where(c => c.Kind == 'A' && Regex.IsMatch(c.Path, "^docs/handoffs/.+-report\\.md$")).ToList();
        var handoffs = changes.Where(c => Regex.IsMatch(c.Path, "^docs/handoffs/.+\\.md$") && !reports.Contains(c)).ToList();
        var added = handoffs.Where(h => h.Kind == 'A').ToList();
        if (verdict.Kind == "a handoff")
        {
            if (added.Count == 0) stops.Add("The verdict says it is a handoff, and it adds none.");
            else if (added.Count > 1) waits.Add($"It adds {added.Count} handoffs, and the conditions are those of one.");
            else Freeze(added[0].Path);
            foreach (var h in handoffs.Where(h => h.Kind != 'A' && !Regex.IsMatch(h.Path, ForErik))) waits.Add($"It changes {h.Path}, which is frozen.");
            foreach (var c in changes.Where(c => Regex.IsMatch(c.Path, ForErik))) waits.Add($"It changes {c.Path}, which waits for Erik.");
            foreach (var c in changes.Where(c => !c.Path.EndsWith(".md") && !Regex.IsMatch(c.Path, ForErik)))
                waits.Add($"It changes {c.Path}, which is no text, and the conditions are those of a handoff.");
            return;
        }
        if (added.Count > 0) waits.Add($"It adds a handoff, {added[0].Path}, and the verdict is about a pass.");
        if (reports.Count != 1)
        {
            stops.Add($"The verdict says it is a pass, and it adds {reports.Count} reports, not one.");
            return;
        }

        var path = reports[0].Path.Replace("-report.md", ".md");
        var text = Git.Text(from, path);
        if (text is null)
        {
            stops.Add($"{path} isn't frozen: it isn't at {from[..7]}.");
            return;
        }
        var given = text.Split('\n').Select(l => l.Trim()).ToHashSet();
        var hashes = Regex.Matches(text, "^([0-9a-f]{64})  (\\S+)$", RegexOptions.Multiline).ToLookup(m => m.Groups[2].Value, m => m.Groups[1].Value);
        foreach (var h in handoffs.Where(h => h.Kind != 'A'))
            if (h.Path == path) stops.Add($"It changes its own handoff, {path}, which is frozen.");
            else waits.Add($"It changes {h.Path}, which it doesn't own.");
        foreach (var c in changes.Where(c => Regex.IsMatch(c.Path, ForErik) && !WordForWord(c)))
            waits.Add($"It changes {c.Path}, in words that its handoff doesn't give.");

        // Either the handoff's hash list has the file as it is now, or each line that came or went stands in the handoff.
        bool WordForWord(Change c) => c.Kind != 'D'
            && (hashes[c.Path].Contains(Git.Hash(head, c.Path))
                || Git.Lines(from, head, c.Path, '+').All(l => Given(l, "+")) && Git.Lines(from, head, c.Path, '-').All(l => Given(l, "-")));
        bool Given(string line, string sign) => line.Trim() is var l && (l == "" || given.Contains(l) || given.Contains(sign + l));
    }

    // The files that the handoff's pass is to change, and the run on Erik's PC.
    void Freeze(string handoff)
    {
        var text = Git.Text(head, handoff)!;
        var paths = Paths(text);
        if (!Regex.IsMatch(text, PathsCheck, RegexOptions.Multiline)) waits.Add($"{handoff} has no check with git diff --name-only, which says what its pass changes.");
        foreach (var p in paths.Where(p => Regex.IsMatch(p, ForErik))) waits.Add($"Its pass changes {p}, which waits for Erik.");

        if (verdict.Conditions.ElementAtOrDefault(1) is not [_, "Yes", var shown, ..]) return;
        if (Regex.Match(shown, "`([0-9a-f]{7,40})`") is not { Success: true } named)
        {
            stops.Add("Condition 2 says Yes, and its row doesn't name the commit that ran on Erik's PC, in backticks.");
            return;
        }
        var ran = Git.Commit(named.Groups[1].Value);
        if (Git.Line("merge-base", ran, head) != ran) waits.Add($"{ran[..7]}, the commit that ran on Erik's PC, isn't on this branch.");
        else if (Git.Text(ran, handoff) is not { } before) waits.Add($"{handoff} isn't there at {ran[..7]}, the commit that ran on Erik's PC.");
        else if (Fixed(before) != Fixed(text)) waits.Add($"{handoff} has changed since {ran[..7]}, the commit that ran on Erik's PC, in more than the sentences of its Context.");
    }
}
catch (Exception e) when (e is Unreadable or IOException or UnauthorizedAccessException)
{
    stops.Add(e.Message);
    return End();
}

int End()
{
    foreach (var s in stops) Console.WriteLine($"Stops it: {s}");
    foreach (var w in waits) Console.WriteLine($"Waits for Erik: {w}");
    var code = stops.Count > 0 ? 2 : waits.Count > 0 ? 1 : 0;
    Console.WriteLine(args.Contains("--form")
        ? code == 0 ? "The form is whole." : "The form isn't whole."
        : code switch { 0 => "It may merge on the verdict alone.", 1 => "It merges only on Erik's yes.", _ => "It doesn't merge as it stands." });
    return code;
}

// The files that a handoff's pass is to change, wherever a program can read them: the check that lists them, in its line or in
// the block after it, the hash list, the patches and the appendices.
static HashSet<string> Paths(string text)
{
    var paths = new HashSet<string>();
    var list = false;
    foreach (var line in text.Split('\n').Select(l => l.TrimEnd()))
    {
        if (Regex.IsMatch(line, PathsCheck))
        {
            list = true;
            foreach (Match m in Regex.Matches(line, "`([^` ]*[./][^` ]*)`")) paths.Add(m.Groups[1].Value);
        }
        else if (Regex.IsMatch(line, "^([0-9]+\\. |## )")) list = false;
        else if (list && Regex.IsMatch(line, "^ *[^ `|]*[./][^ `|]*$")) paths.Add(line.Trim());
        else if (list) foreach (Match m in Regex.Matches(line, "`([^` ]*[./][^` ]*)`")) paths.Add(m.Groups[1].Value);
        if (Regex.Match(line, "^(?:[0-9a-f]{64}  |(?:---|\\+\\+\\+) [ab]/|## Appendix [A-Z]+ — `)([^ `]+)`?$") is { Success: true } named)
            paths.Add(named.Groups[1].Value);
    }
    return paths;
}

// What stands between fences: a handoff's code, its commands and its hashes.
static string Code(string text)
{
    var code = new StringBuilder();
    string? fence = null;
    foreach (var line in text.Split('\n'))
        if (fence is null) fence = Regex.Match(line, "^ {0,3}(`{3,})[^`]*$") is { Success: true } m ? m.Groups[1].Value : null;
        else if (Regex.IsMatch(line, $"^ {{0,3}}{fence}`*\\s*$")) fence = null;
        else code.Append(line).Append('\n');
    return code.ToString();
}

// What a handoff's pass goes by: all of it but the sentences under Context. Code under Context counts too.
static string Fixed(string text)
{
    var kept = new StringBuilder();
    string? fence = null;
    var context = false;
    foreach (var line in text.Split('\n').Select(l => l.TrimEnd()))
    {
        if (fence is null && line.StartsWith("## ")) context = line == "## Context";
        var opens = fence is null && Regex.Match(line, "^ {0,3}(`{3,})[^`]*$") is { Success: true } m ? m.Groups[1].Value : null;
        if (!context || fence is not null || opens is not null) kept.Append(line).Append('\n');
        if (opens is not null) fence = opens;
        else if (fence is not null && Regex.IsMatch(line, $"^ {{0,3}}{fence}`*\\s*$")) fence = null;
    }
    return kept.ToString();
}

partial class Program
{
    // The check in a handoff that lists every file its pass changes.
    const string PathsCheck = @"^[0-9]+\. .*git diff --name-only";

    // The files that wait for Erik, by AGENTS.md: the rules, the charter, the template, the skills and their EC, the pins,
    // the cut list, and a chapter's model.
    const string ForErik = @"^(AGENTS\.md|CLAUDE\.md|global\.json|Directory\.Packages\.props|docs/(charter|cut-list|handoffs/template)\.md|docs/skills/.*|\.claude/.*|docs/event-model/.*\.json)$";
}

// The verdict, read by its form. What breaks the form goes into the list it is given.
class Verdict
{
    static readonly string[] Headings = ["Conditions", "Checks run again", "Tried beyond the trial", "Fix first", "Goes along", "Mended", "Not checked"];
    static readonly string[] Tries = ["A service is killed", "A service is frozen", "PostgreSQL is away for over a minute", "A message comes twice",
        "The first call after a start", "The clock is moved on", "A longer run", "Each new rule is broken once"];

    public string? Title, Word, LookedAt, Kind, MergesOn;
    public List<string> Mended = [];
    public List<string[]> Conditions = [];

    public static Verdict Read(string text, List<string> faults)
    {
        var v = new Verdict();
        text = text.Replace("\r\n", "\n").Trim() + "\n";
        var parts = Regex.Split(text, "^## ", RegexOptions.Multiline);
        var top = parts[0];
        v.Title = Take("^# Look-over: (PR [0-9]+, .+)\n", "the title, \"# Look-over: PR <number>, <title>\"");
        v.Word = Take("^- \\*\\*Verdict:\\*\\* (Merge|Hold)$", "one verdict, Merge or Hold");
        v.LookedAt = Take("^- \\*\\*Looked at:\\*\\* `([0-9a-f]{7,40})`, (?:a handoff|a pass), on [0-9]{4}-[0-9]{2}-[0-9]{2}, by a thread that had no part in it$",
            "the commit looked at, what it is, and the date");
        v.Kind = Regex.Match(top, "^- \\*\\*Looked at:\\*\\* `[0-9a-f]+`, (a handoff|a pass),", RegexOptions.Multiline).Groups[1].Value;
        v.MergesOn = Take("^- \\*\\*Merges on:\\*\\* (this verdict|Erik's yes, since .+|nothing yet, since something stands under Fix first)$", "what it merges on");
        Take("^- \\*\\*To undo it:\\*\\* (.+)$", "how to undo it");

        var names = parts.Skip(1).Select(p => p.Split('\n')[0].TrimEnd()).ToArray();
        if (!names.SequenceEqual(Headings))
        {
            faults.Add($"The headings are not the form's, which are: {string.Join(", ", Headings)}.");
            return v;
        }
        var bodies = names.Zip(parts.Skip(1), (n, p) => (n, p[(p.IndexOf('\n') + 1)..].Trim())).ToDictionary(x => x.n, x => x.Item2);
        foreach (var (name, body) in bodies)
            if (body == "") faults.Add($"\"{name}\" is empty. It says \"None.\" when there is nothing.");
        if (Regex.Match(Regex.Replace(text, "`[^`\n]*`", ""), "<[a-zA-Z0-9][^>\n]* [^>\n]*>") is { Success: true } open)
            faults.Add($"A place in the form is not filled in: {open.Value}");

        var conditions = v.Conditions = Rows("Conditions", 3);
        if (conditions.Count != (v.Kind == "a handoff" ? 4 : 5)) faults.Add($"\"Conditions\" has {conditions.Count} rows. A pass has 5 and a handoff 4.");
        foreach (var c in conditions.Where(c => c[1] is not ("Yes" or "No"))) faults.Add($"A condition says neither Yes nor No: {c[0]}");
        if (Rows("Checks run again", 2) is var checks && checks.Count == 0) faults.Add("\"Checks run again\" has no row.");
        foreach (var c in checks.Where(c => !Regex.IsMatch(c[1], "^(Run|Not run): \\S"))) faults.Add($"A check doesn't start with Run or Not run: {c[0]}");
        var tried = Rows("Tried beyond the trial", 2);
        foreach (var t in Tries.Where(t => tried.All(r => r[0] != t))) faults.Add($"\"Tried beyond the trial\" has no row for \"{t}\".");
        foreach (var r in tried.Where(r => !Regex.IsMatch(r[1], "^(Run|Read|Not tried): \\S"))) faults.Add($"A try doesn't start with Run, Read or Not tried: {r[0]}");

        var first = bodies["Fix first"];
        var finds = Regex.Split(first, "^### ", RegexOptions.Multiline).Skip(1).ToArray();
        if (first != "None." && finds.Length == 0) faults.Add("\"Fix first\" has neither a numbered find nor \"None.\"");
        foreach (var f in finds)
            if (!Regex.IsMatch(f, "^[0-9]+\\. .+\\s+- \\*\\*Hurts:\\*\\* \\S[^\n]*\n- \\*\\*Evidence:\\*\\* (Read|Run|Inferred)\\. \\S[^\n]*\n- \\*\\*Change:\\*\\* \\S"))
                faults.Add($"A find under Fix first lacks a label, or its evidence doesn't start with Read, Run or Inferred: {f.Split('\n')[0]}");
        foreach (var l in Items("Goes along").Where(l => !Regex.IsMatch(l, "Evidence: (Read|Run|Inferred)\\. .*Trigger: \\S")))
            faults.Add($"A line under Goes along lacks its evidence or its trigger: {l}");
        foreach (var l in Items("Mended"))
            if (Regex.Match(l, "^- `([^`]+)`: \\S") is { Success: true } m) v.Mended.Add(m.Groups[1].Value);
            else faults.Add($"A line under Mended doesn't start with a path: {l}");

        if (v.Word == "Merge" && finds.Length > 0) faults.Add("It says Merge, and something stands under Fix first.");
        if (v.Word == "Hold" && first == "None.") faults.Add("It says Hold, and nothing stands under Fix first.");
        if (v.Word is not null && v.MergesOn is not null)
        {
            var expected = v.Word == "Hold" ? "nothing yet" : conditions.All(c => c[1] == "Yes") ? "this verdict" : "Erik's yes";
            if (!v.MergesOn.StartsWith(expected)) faults.Add($"By its verdict and its conditions it merges on {expected}, and it says: {v.MergesOn}.");
        }
        return v;

        string? Take(string pattern, string what)
        {
            var found = Regex.Matches(top, pattern, RegexOptions.Multiline);
            if (found.Count == 1) return found[0].Groups[1].Value;
            faults.Add($"The top lacks {what}, or has it twice.");
            return null;
        }
        List<string[]> Rows(string name, int cells) => bodies[name].Split('\n').Where(l => l.StartsWith('|')).Skip(2)
            .Select(l => Regex.Split(l.Trim()[1..].TrimEnd('|'), @"(?<!\\)\|").Select(c => c.Trim()).ToArray())
            .Select(r => r.Length >= cells ? r : [.. r, .. Enumerable.Repeat("", cells - r.Length)]).ToList();
        IEnumerable<string> Items(string name) => bodies[name] == "None." ? [] : bodies[name].Split('\n').Where(l => l.Trim() != "");
    }
}

record Change(char Kind, string Path);

// Every call to git, each one a read.
static class Git
{
    public static string Commit(string name) =>
        Run("rev-parse", "--verify", "--quiet", name + "^{commit}")?.Trim() ?? throw new Unreadable($"There is no commit {name} here.");

    public static string Line(params string[] arguments) =>
        Run(arguments)?.Trim() is { Length: > 0 } line ? line : throw new Unreadable($"git {string.Join(' ', arguments)} gave nothing.");

    public static string[] Files(string commit, string folder) => Split(Run("ls-tree", "-r", "--name-only", "--full-tree", commit, "--", folder));

    public static string? Text(string commit, string path) => Run("show", $"{commit}:{path}");

    public static string Hash(string commit, string path) =>
        Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(Text(commit, path) ?? "")));

    public static List<Change> Changes(string from, string to) =>
        Split(Run("-c", "core.quotePath=false", "diff", "--no-renames", "--name-status", from, to)).Select(l => new Change(l[0], l[(l.IndexOf('\t') + 1)..])).ToList();

    // The lines that came ('+') or went ('-') in one file.
    public static string[] Lines(string from, string to, string path, char sign) =>
        Split(Run("diff", "--no-renames", "--no-color", "--no-ext-diff", "-U0", from, to, "--", path)).SkipWhile(l => !l.StartsWith("@@"))
            .Where(l => l[0] == sign).Select(l => l[1..]).ToArray();

    static string[] Split(string? text) => (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    static string? Run(params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = new UTF8Encoding(false) };
            foreach (var a in arguments) start.ArgumentList.Add(a);
            using var git = Process.Start(start)!;
            var errors = git.StandardError.ReadToEndAsync();
            var output = git.StandardOutput.ReadToEnd();
            git.WaitForExit();
            errors.Wait();
            return git.ExitCode == 0 ? output : null;
        }
        catch (System.ComponentModel.Win32Exception e) { throw new Unreadable($"git did not start: {e.Message}"); }
    }
}

class Unreadable(string message) : Exception(message);
