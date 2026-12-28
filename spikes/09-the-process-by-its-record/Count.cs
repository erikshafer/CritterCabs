#:property PublishAot=false
// Counts the process of CritterCabs from its own record, for spike 9.
// Run from the repo's root:  dotnet run spikes/09-the-process-by-its-record/Count.cs
// It reads the repo at BASE through git, and this folder's pulls.json and tables. It uses no network and no package.

using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
const string Base = "7ad7a7c730b1b970a1efaff6887d3c33a1bf0aa5";
const string Here = "spikes/09-the-process-by-its-record";

void Line(string text) => Console.Out.Write(text + "\n");
void Head(string text) => Line("\n## " + text);

string Git(params string[] args)
{
    var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, StandardOutputEncoding = Encoding.UTF8 };
    foreach (var arg in args) start.ArgumentList.Add(arg);
    using var process = Process.Start(start)!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException("git " + string.Join(' ', args));
    return output;
}

string[] Lines(string text) => (text.EndsWith('\n') ? text[..^1] : text).Replace("\r", "").Split('\n');
// One git process reads every file, since starting one for each is slow on Windows.
Dictionary<string, string[]> ReadAtBase(IEnumerable<string> paths)
{
    var wanted = paths.Distinct().ToList();
    var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardInput = true };
    start.ArgumentList.Add("cat-file"); start.ArgumentList.Add("--batch");
    using var process = Process.Start(start)!;
    var asking = Task.Run(() => { foreach (var path in wanted) process.StandardInput.Write($"{Base}:{path}\n"); process.StandardInput.Close(); });
    using var all = new MemoryStream();
    process.StandardOutput.BaseStream.CopyTo(all);
    asking.Wait(); process.WaitForExit();
    var bytes = all.ToArray(); var at = 0; var found = new Dictionary<string, string[]>();
    foreach (var path in wanted)
    {
        var end = Array.IndexOf(bytes, (byte)'\n', at);
        var head = Encoding.UTF8.GetString(bytes, at, end - at).Split(' ');
        at = end + 1;
        if (head[^1] == "missing") { found[path] = []; continue; }
        var size = int.Parse(head[2]);
        found[path] = Lines(Encoding.UTF8.GetString(bytes, at, size)); at += size + 1;
    }
    return found;
}
string Hours(double hours) => hours.ToString("0.0");
double Median(List<double> values)
{
    var sorted = values.Order().ToList();
    return sorted.Count == 0 ? 0 : sorted.Count % 2 == 1 ? sorted[sorted.Count / 2] : (sorted[sorted.Count / 2 - 1] + sorted[sorted.Count / 2]) / 2;
}
void Tally<T>(string name, IEnumerable<T> rows, Func<T, string> by, Func<T, int>? weight = null)
{
    foreach (var group in rows.GroupBy(by).Select(g => (g.Key, Rows: g.Count(), Sum: g.Sum(r => weight?.Invoke(r) ?? 1))).OrderByDescending(g => g.Sum).ThenBy(g => g.Key, StringComparer.Ordinal))
        Line(weight is null ? $"{name}, {group.Key}: {group.Sum}" : $"{name}, {group.Key}: {group.Sum} in {group.Rows} rows");
}

// The tables
var tables = Directory.GetFiles($"{Here}/tables", "*.tsv").Select(Path.GetFileName).Order(StringComparer.Ordinal).ToDictionary(n => n!, n => new Table($"{Here}/tables/{n}"));
Table T(string name) => tables[name + ".tsv"];

// The pull requests
var pulls = JsonDocument.Parse(File.ReadAllText($"{Here}/pulls.json")).RootElement.EnumerateArray().Select(p => new Pull(
    p.GetProperty("number").GetInt32(), p.GetProperty("title").GetString()!, p.GetProperty("opened").GetDateTimeOffset(), p.GetProperty("merged").GetDateTimeOffset(),
    p.GetProperty("mergeCommit").GetString()!, p.GetProperty("comments").GetArrayLength() + p.GetProperty("reviews").GetArrayLength(),
    [.. p.GetProperty("commits").EnumerateArray().Select(c => c.GetProperty("at").GetDateTimeOffset())])).ToDictionary(p => p.Number);
var mainLog = Git("log", "--format=%H%x09%cI%x09%s", Base).Replace("\r", "").TrimEnd('\n').Split('\n').Select(l => l.Split('\t')).ToList();

Head("The record");
Line($"pull requests before BASE: {pulls.Count}");
Line($"commits on them: {pulls.Values.Sum(p => p.Commits.Length)}");
Line($"comments and reviews on them: {pulls.Values.Sum(p => p.Talk)}");
Line($"commits on main, BASE included: {mainLog.Count}");
var files = Lines(Git("ls-tree", "-r", "--name-only", Base, "docs/handoffs/"));
var reports = files.Where(f => f.EndsWith("-report.md")).ToList();
var handoffs = files.Where(f => !f.EndsWith("-report.md") && !f.EndsWith("template.md")).ToList();
var named = tables.Values.SelectMany(t => t.Rows.Select(r => r[t.Column("source")])).Where(IsFile).Select(s => s[..s.LastIndexOf(':')]);
var places = tables.Values.Where(t => t.Has("where")).SelectMany(t => t.Rows.Select(r => r[t.Column("where")])).Where(IsFile).Select(s => s[..s.LastIndexOf(':')]);
var text = ReadAtBase([.. files, "docs/open-items.md", .. named, .. places]);
Line($"handoffs: {handoffs.Count}, of which spike 9's own is 1");
Line($"reports: {reports.Count}");

Head("Measure 1, the work");
var work = T("1-work");
Line($"kinds of work: {work.Rows.Select(r => r[0]).Distinct().Count()}");
Tally("of the eight things for each", work.Rows, r => r[3]);
foreach (var thing in work.Rows.Select(r => r[2]).Distinct())
    Line($"{thing}: " + string.Join(", ", new[] { "Written", "By habit", "Missing" }.Select(s => $"{s} {work.Rows.Count(r => r[2] == thing && r[3] == s)}")));
Line("done by nothing written: " + string.Join("; ", work.Rows.Where(r => r[2] == "what it is done by" && r[3] == "Missing").Select(r => r[0])));
Line("checked by nothing: " + string.Join("; ", work.Rows.Where(r => r[2] == "what checks that" && r[3] == "Missing").Select(r => r[0])));
string[] served = ["Declaration of a chapter", "Lint", "Review with the JasperFx AI skills", "Expert review of a model", "Expert review of a box", "Eval run of a skill"];
foreach (var g in work.Rows.GroupBy(r => r[0]).Where(g => !served.Contains(g.Key)))
    Line($"no skill and no script: {g.Key}, {g.First()[1]}: {g.Single(r => r[2] == "what it is done by")[4]}");
foreach (var kind in new[] { "handoff", "pass", "close", "model", "other" })
{
    var bodies = T("1-bodies").Rows.Where(r => r[1] == kind).ToList();
    Line($"pull request bodies, {kind}: {bodies.Count}, with headings {bodies.Count(r => r[2] != "none")}, sets of headings {bodies.Where(r => r[2] != "none").Select(r => r[2]).Distinct().Count()}");
}

Head("Measure 2, the clock");
var passes = T("2-passes").Rows.Select(r =>
{
    var pull = pulls[int.Parse(r[3])];
    var viaPull = int.TryParse(r[2], out var number) && r[2].Length < 4;
    var frozen = viaPull ? pulls[number].Merged : DateTimeOffset.Parse(mainLog.Single(c => c[0].StartsWith(r[2]))[1]);
    return new Pass(r[0], r[1], viaPull ? pulls[number] : null, frozen, pull, pull.Commits[int.Parse(r[4]) - 1]);
}).ToList();
bool Meanwhile(DateTimeOffset from, DateTimeOffset to, params int[] own) =>
    pulls.Values.Any(p => !own.Contains(p.Number) && (p.Commits.Any(c => c > from && c < to) || p.Opened > from && p.Opened < to));
Line("pass: handoff's pull open, h | freeze to first commit, h | first commit to pull, h | pull to merge, h | of it after the last commit, h | other work meanwhile, in the same four");
foreach (var p in passes)
{
    var open = p.Handoff is null ? 0 : (p.Handoff.Merged - p.Handoff.Opened).TotalHours;
    var own = p.Handoff is null ? new[] { p.Pull.Number } : [p.Handoff.Number, p.Pull.Number];
    string Mark(DateTimeOffset a, DateTimeOffset b) => Meanwhile(a, b, own) ? "yes" : "no";
    Line($"{p.Name}: {(p.Handoff is null ? "none" : Hours(open))} | {Hours((p.First - p.Frozen).TotalHours)} | {Hours((p.Pull.Opened - p.First).TotalHours)} | {Hours((p.Pull.Merged - p.Pull.Opened).TotalHours)} | {Hours((p.Pull.Merged - p.Pull.Commits[^1]).TotalHours)} | "
        + $"{(p.Handoff is null ? "none" : Mark(p.Handoff.Opened, p.Handoff.Merged))}, {Mark(p.Frozen, p.First)}, {Mark(p.First, p.Pull.Opened)}, {Mark(p.Pull.Opened, p.Pull.Merged)}");
}
foreach (var box in passes.Select(p => p.Box).Distinct().Append("all"))
{
    var set = passes.Where(p => box == "all" || p.Box == box).ToList();
    var single = set.DistinctBy(p => p.Pull.Number).ToList();
    // Pull 9's handoff was frozen, never run, and revised in pull 10. It counts for box 1.
    var held = set.Where(p => p.Handoff is not null).Select(p => p.Handoff!).Concat(box is "1" or "all" ? [pulls[9]] : []).DistinctBy(p => p.Number).ToList();
    Line($"{(box is "all" or "after v1" ? box : "box " + box)}, {set.Count} passes: handoffs' pulls open {Hours(held.Sum(p => (p.Merged - p.Opened).TotalHours))} h, freeze to first commit {Hours(set.Sum(p => (p.First - p.Frozen).TotalHours))} h, "
        + $"first commit to pull {Hours(set.Sum(p => Math.Max(0, (p.Pull.Opened - p.First).TotalHours)))} h, pull to merge {Hours(single.Sum(p => (p.Pull.Merged - p.Pull.Opened).TotalHours))} h, of it after the last commit {Hours(single.Sum(p => (p.Pull.Merged - p.Pull.Commits[^1]).TotalHours))} h");
}
var held2 = passes.Where(p => p.Handoff is not null).Select(p => p.Handoff!).Append(pulls[9]).DistinctBy(p => p.Number).ToList();
Line($"median hours a handoff's pull was open: {Hours(Median([.. held2.Select(p => (p.Merged - p.Opened).TotalHours)]))}");
Line($"median hours from the freeze to the pass's first commit: {(Median([.. passes.Select(p => (p.First - p.Frozen).TotalHours)])).ToString("0.00")}");
Line($"median hours from a pass's pull to its merge: {Hours(Median([.. passes.DistinctBy(p => p.Pull.Number).Select(p => (p.Pull.Merged - p.Pull.Opened).TotalHours)]))}");
var waits = held2.Select(p => (Name: $"pull {p.Number}, a handoff", H: (p.Merged - p.Opened).TotalHours, Other: Meanwhile(p.Opened, p.Merged, p.Number)))
    .Concat(passes.DistinctBy(p => p.Pull.Number).Select(p => (Name: $"pull {p.Pull.Number}, a pass", H: (p.Pull.Merged - p.Pull.Opened).TotalHours, Other: Meanwhile(p.Pull.Opened, p.Pull.Merged, p.Pull.Number))))
    .Concat(passes.Select(p => (Name: $"{p.Name}, freeze to first commit", H: (p.First - p.Frozen).TotalHours, Other: Meanwhile(p.Frozen, p.First, p.Pull.Number, p.Handoff?.Number ?? 0)))).OrderByDescending(w => w.H).ToList();
foreach (var w in waits.Take(10)) Line($"long wait: {w.Name}, {Hours(w.H)} h, other work meanwhile: {(w.Other ? "yes" : "no")}");
Line($"waits counted: {waits.Count}, {Hours(waits.Sum(w => w.H))} h, with other work meanwhile: {waits.Count(w => w.Other)}, {Hours(waits.Where(w => w.Other).Sum(w => w.H))} h");
// US Central is the zone that box 6's pass 1 names in its report. In December it is 6 hours behind UTC.
double Night(DateTimeOffset from, DateTimeOffset to)
{
    double sum = 0;
    for (var day = from.Date.AddDays(-1); day <= to.Date; day = day.AddDays(1))
    {
        var a = Max(from, new DateTimeOffset(day.AddHours(5), TimeSpan.Zero)); var b = Min(to, new DateTimeOffset(day.AddHours(14), TimeSpan.Zero));
        if (b > a) sum += (b - a).TotalHours;
    }
    return sum;
}
var spans = held2.Select(p => (p.Opened, p.Merged)).Concat(passes.DistinctBy(p => p.Pull.Number).Select(p => (p.Pull.Opened, p.Pull.Merged))).Concat(passes.Select(p => (p.Frozen, p.First))).ToList();
Line($"of these waits, between 23:00 and 08:00 in US Central: {Hours(spans.Sum(s => Night(s.Item1, s.Item2)))} h");
Line($"the ten longest: {Hours(waits.Take(10).Sum(w => w.H))} h");
var span = (pulls.Values.Max(p => p.Merged) - pulls.Values.Min(p => p.Opened)).TotalHours;
Line($"from the first pull opened to the last merged: {Hours(span)} h");
double Covered(IEnumerable<(DateTimeOffset From, DateTimeOffset To)> parts)
{
    double sum = 0; DateTimeOffset? end = null;
    foreach (var (from, to) in parts.OrderBy(p => p.From))
    {
        var start = end is { } e && e > from ? e : from;
        if (to > start) { sum += (to - start).TotalHours; end = to; }
    }
    return sum;
}
Line($"of it with at least one pull request open: {Hours(Covered(pulls.Values.Select(p => (p.Opened, p.Merged))))} h");
var moves = pulls.Values.SelectMany(p => p.Commits.Concat([p.Opened, p.Merged])).Distinct().Order().ToList();
var gaps = moves.Zip(moves.Skip(1)).Select(g => (g.First, g.Second, H: (g.Second - g.First).TotalHours)).Where(g => g.H >= 3).ToList();
Line($"stretches of 3 hours or more in which nothing at all happened on GitHub: {gaps.Count}, {Hours(gaps.Sum(g => g.H))} h");
foreach (var g in gaps) Line($"stretch: {g.First:yyyy-MM-dd HH:mm} to {g.Second:yyyy-MM-dd HH:mm}, {Hours(g.H)} h, pulls open: {(pulls.Values.Where(p => p.Opened <= g.First && p.Merged >= g.Second).Select(p => p.Number.ToString()).ToArray() is { Length: > 0 } open ? string.Join(", ", open) : "none")}");
foreach (var place in new[] { "a handoff's pull", "a pass's pull", "a freeze, before the pass's first commit" })
{
    var parts = place[2] == 'h' ? held2.Select(p => (p.Opened, p.Merged)) : place.EndsWith("pull") ? passes.DistinctBy(p => p.Pull.Number).Select(p => (p.Pull.Opened, p.Pull.Merged)) : passes.Select(p => (p.Frozen, p.First));
    var quiet = gaps.Sum(g => Covered(parts.Select(p => (Max(p.Item1, g.First), Min(p.Item2, g.Second))).Where(p => p.Item2 > p.Item1)));
    Line($"hours of those stretches that fall in {place}: {Hours(quiet)}");
}
var anyWait = pulls.Values.Select(p => (p.Opened, p.Merged)).Concat(passes.Select(p => (p.Frozen, p.First))).Where(p => p.Item2 > p.Item1).ToList();
Line($"hours of those stretches that fall in no pull request and no freeze: {Hours(gaps.Sum(g => g.H - Covered(anyWait.Select(p => (Max(p.Item1, g.First), Min(p.Item2, g.Second))).Where(p => p.Item2 > p.Item1))))}");
Line($"hours from the first pull opened to the last merged that fall in no pull request and no freeze: {Hours(span - Covered(anyWait))}");
Line($"the {waits.Count} waits by the calendar, with none counted twice: {Hours(Covered(spans.Where(s => s.Item2 > s.Item1)))} h");
static DateTimeOffset Max(DateTimeOffset a, DateTimeOffset b) => a > b ? a : b;
static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;

Head("Measure 3, the rulings");
var rulings = T("3-rulings");
Line($"entries: {rulings.Rows.Count}");
int R(string column) => rulings.Column(column);
Tally("made by", rulings.Rows, r => r[R("how made")]);
Tally("marked as the option Claude recommended", rulings.Rows, r => r[R("recommended")]);
Tally("kind", rulings.Rows, r => r[R("kind")]);
foreach (var line in rulings.Rows.Where(r => r[R("kind")] == "already answered").GroupBy(r => r[6]).Where(g => g.Count() >= 10).OrderByDescending(g => g.Count()))
    Line($"already answered, by the line {line.Key}: {line.Count()}");
Tally("made by and kind", rulings.Rows, r => r[R("how made")] + ", " + r[R("kind")]);
var plain = new[] { "already answered", "cheap to undo" };
int? PullOf(string value) => Regex.Match(value, @"\d+") is { Success: true } m && pulls.ContainsKey(int.Parse(m.Value)) ? int.Parse(m.Value) : null;
var freezes = held2.Select(p => (Pull: p, Entries: rulings.Rows.Where(r => PullOf(r[R("pull")]) == p.Number && r[R("how made")] == "freeze").ToList())).ToList();
var light = freezes.Where(f => f.Entries.Count > 0 && f.Entries.All(r => plain.Contains(r[R("kind")]))).ToList();
Line($"handoffs' pulls whose freeze ruled entries: {freezes.Count(f => f.Entries.Count > 0)}");
Line($"of them with none but already answered or cheap to undo: {light.Count}, open for {Hours(light.Sum(f => (f.Pull.Merged - f.Pull.Opened).TotalHours))} h of {Hours(held2.Sum(p => (p.Merged - p.Opened).TotalHours))} h");
Line("the others: " + string.Join(", ", freezes.Where(f => f.Entries.Count > 0).Except(light).Select(f => "pull " + f.Pull.Number)));

Head("Measure 4, the checks");
var faults = T("4-faults").Rows;
int N(string[] r) => int.Parse(r[0]);
Line($"faults the record names: {faults.Sum(N)} in {faults.Count} rows");
Tally("found by", faults, r => r[2], N);
Tally("kind", faults, r => r[6], N);
Tally("found by and kind", faults, r => r[2] + ", " + r[6], N);
int Later(string[] r)
{
    if (r[3] == r[4]) return 0;
    var from = pulls[int.Parse(r[4])].Merged; var to = pulls[int.Parse(r[3])].Opened;
    return passes.DistinctBy(p => p.Name).Count(p => p.Pull.Merged > from && p.Pull.Merged < to);
}
foreach (var kind in new[] { "the trade", "messages late, twice, lost or out of order" })
{
    var set = faults.Where(r => r[6] == kind).ToList();
    var late = set.Where(r => Later(r) > 0).ToList();
    Line($"{kind}: {set.Sum(N)}, found with at least one pass merged in between: {late.Sum(N)}, of those with an expert review passed before: {late.Where(r => r[5].Contains("expert review")).Sum(N)}, with a look-over passed before: {late.Where(r => r[5].Contains("look-over")).Sum(N)}");
    Line($"{kind}, of those found later: {late.Where(r => r[5].Contains("review of a model")).Sum(N)} had passed the review of a chapter's model");
    foreach (var r in late) Line($"late: {Later(r)} passes, pull {r[4]} to pull {r[3]}, by {r[2]}: {r[1]}");
}
var trials = T("4-trials").Rows;
var planted = trials.Where(r => r[1] != "0").ToList();
Line($"trials: {trials.Count}, with planted faults: {planted.Count}, planted {planted.Sum(r => int.Parse(r[1]))}, caught {planted.Sum(r => int.Parse(r[2]))}");
string HandoffOf(string[] r) => passes.FirstOrDefault(p => p.Name == r[0])?.Handoff?.Number.ToString() ?? (r[0] == "box-1-pass-4-revised" ? "10" : r[0] == "box-1-pass-4" ? "9" : "92");
Line($"trials that show no fault: {trials.Count(r => !faults.Any(f => f[2] == "trial" && f[3] == HandoffOf(r)))}");
Line($"passes whose own reading shows no fault: {passes.Count(p => !faults.Any(f => f[2] == "the pass's own reading" && f[3] == p.Pull.Number.ToString()))} of {passes.Count}");
Line($"passes whose run on Erik's PC shows no fault: {passes.Count(p => !faults.Any(f => f[2] == "run on Erik's PC" && f[3] == p.Pull.Number.ToString()))} of {passes.Count}");
var overs = T("4-lookovers").Rows;
Line($"look-overs with a trace: {overs.Count} on {overs.Select(r => r[0]).Distinct().Count()} pull requests, that found nothing: {overs.Count(r => r[2] == "nothing")}");
Tally("look-overs with a trace", overs, r => r[1]);
Line($"pull requests with no trace of a look-over: {pulls.Keys.Count(n => !overs.Any(r => r[0] == n.ToString()))}, of them a handoff's or a pass's: {held2.Select(p => p.Number).Concat(passes.Select(p => p.Pull.Number)).Distinct().Count(n => !overs.Any(r => r[0] == n.ToString()))}");
foreach (var r in T("4-checks").Rows) Line($"{r[0]}: {r[1]} runs");
foreach (var r in T("4-reviews").Rows) Line($"expert review, {r[0]}, {r[2]}: read before its two lists: {r[5]}");

Head("Measure 5, the paper");
var merged = new Dictionary<string, int>(); var commitAt = -1;
foreach (var l in Lines(Git("log", "--diff-filter=A", "--name-only", "--no-renames", "--format=commit %H", Base, "--", "docs/handoffs/")))
    if (l.StartsWith("commit ")) commitAt = mainLog.FindIndex(c => c[0] == l[7..]); else if (l != "") merged[l] = commitAt;
var seen = new HashSet<string>(text["docs/handoffs/template.md"].Select(l => l.Trim()).Where(l => l != ""));
var parts2 = new Dictionary<string, (int All, int Appendix, int Same, int Blank, int Left)>();
foreach (var f in handoffs.OrderByDescending(f => merged[f]).ThenBy(f => f, StringComparer.Ordinal))
{
    int appendix = 0, same = 0, blank = 0, rest = 0; var inside = false; var fence = "";
    foreach (var raw in text[f])
    {
        var line = raw.Trim();
        var mark = Regex.Match(raw, "^(`{3,}|~{3,})").Value;
        if (fence == "" && Regex.IsMatch(raw, "^#{1,2} ")) inside = raw.StartsWith("## Appendix");
        if (mark != "") { if (fence == "") fence = mark; else if (mark.Length >= fence.Length && mark[0] == fence[0] && line == mark) fence = ""; }
        if (inside) appendix++; else if (line == "") blank++; else if (seen.Contains(line)) same++; else rest++;
    }
    parts2[f] = (text[f].Length, appendix, same, blank, rest);
    foreach (var l in text[f]) if (l.Trim() != "") seen.Add(l.Trim());
}
var outputs = new Dictionary<string, (int All, int Pasted, int Left)>();
foreach (var f in reports)
{
    var pasted = 0; var fence = "";
    foreach (var raw in text[f])
    {
        var mark = Regex.Match(raw, "^\\s*(`{3,}|~{3,})").Groups[1].Value;
        if (mark != "") { pasted++; if (fence == "") fence = mark; else if (mark.Length >= fence.Length && raw.Trim() == mark) fence = ""; }
        else if (fence != "") pasted++;
    }
    outputs[f] = (text[f].Length, pasted, text[f].Length - pasted);
}
string Name(string f) => Path.GetFileNameWithoutExtension(f);
Line("handoff: lines | under an Appendix | word for word before | blank | the rest");
foreach (var f in handoffs) Line($"{Name(f)}: {parts2[f].All} | {parts2[f].Appendix} | {parts2[f].Same} | {parts2[f].Blank} | {parts2[f].Left}");
Line("report: lines | pasted output | the rest");
foreach (var f in reports) Line($"{Name(f)}: {outputs[f].All} | {outputs[f].Pasted} | {outputs[f].Left}");
Line($"all handoffs: {parts2.Values.Sum(p => p.All)} lines, {parts2.Values.Sum(p => p.Appendix)} under an Appendix in {parts2.Values.Count(p => p.Appendix > 0)}, {parts2.Values.Sum(p => p.Same)} word for word before, {parts2.Values.Sum(p => p.Blank)} blank, {parts2.Values.Sum(p => p.Left)} the rest");
Line($"all reports: {outputs.Values.Sum(p => p.All)} lines, {outputs.Values.Sum(p => p.Pasted)} pasted output, {outputs.Values.Sum(p => p.Left)} the rest");
string BoxOf(string f) => Regex.Match(f, @"box-(\d)") is { Success: true } m ? "box " + m.Groups[1].Value : "spikes 7 to 9";
var lines2 = new Dictionary<(string Commit, string Folder), int>(); var of = "";
foreach (var l in Lines(Git("log", "--numstat", "--no-renames", "--format=commit %H", Base, "--", "src/", "tests/", "spikes/", "docs/handoffs/")))
{
    if (l.StartsWith("commit ")) { of = l[7..]; continue; }
    if (l.Split('\t') is not [var plus, _, var file] || !int.TryParse(plus, out var n)) continue;
    var key = (of, file[..(file.IndexOf('/') + 1)]); lines2[key] = lines2.GetValueOrDefault(key) + n;
}
int Added(string commit, string folder) => lines2.GetValueOrDefault((commit, folder));
var added = passes.DistinctBy(p => p.Pull.Number).Select(p => (Box: BoxOf(p.Name), Code: Added(p.Pull.Merge, "src/"), Tests: Added(p.Pull.Merge, "tests/"), Spikes: Added(p.Pull.Merge, "spikes/"))).ToList();
foreach (var box in handoffs.Select(BoxOf).Distinct())
{
    var h = handoffs.Where(f => BoxOf(f) == box).ToList(); var r = reports.Where(f => BoxOf(f) == box).ToList(); var a = added.Where(x => x.Box == box).ToList();
    Line($"{box}: handoffs {h.Sum(f => parts2[f].All)} ({h.Sum(f => parts2[f].All - parts2[f].Appendix)} without appendices), reports {r.Sum(f => outputs[f].All)} ({r.Sum(f => outputs[f].Left)} without pasted output), code added {a.Sum(x => x.Code)}, tests added {a.Sum(x => x.Tests)}, spikes added {a.Sum(x => x.Spikes)}");
}
Line($"all boxes: code added {added.Sum(x => x.Code)}, tests added {added.Sum(x => x.Tests)}, spikes added {added.Sum(x => x.Spikes)}");

Head("Measure 5, the skills and the scripts");
foreach (var r in T("5-skills").Rows) Line($"{r[0]}: EC {r[3]}; eval set {r[4]}; harness {r[5]}; results {r[6]}{(r[7] == "" ? "" : ", last " + r[7])}");
Line($"eval folders: {T("5-evals").Rows.Count}, runs {T("5-evals").Rows.Sum(r => int.Parse(r[2]))}, that passed every grader {T("5-evals").Rows.Sum(r => int.Parse(r[3]))}");
foreach (var r in T("5-by-hand").Rows) Line($"by hand: {r[0]}: {r[1]}");
var log = new List<(string File, string Skill, string Changed)>();
foreach (var f in handoffs.Concat(reports))
{
    var on = false;
    foreach (var l in text[f])
    {
        if (Regex.IsMatch(l, @"^\| *Time[^|]*\| *Skill")) { on = true; continue; }
        if (!on) continue;
        if (!l.StartsWith('|')) { on = false; continue; }
        var cells = l.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();
        if (Regex.IsMatch(l, @"^\|[-| ]+\|$") || cells.Length < 5 || cells[1] is "" or "`<skill>`") continue;
        log.Add((f, cells[1].Trim('`'), cells[3]));
    }
}
Line($"runs in the skills logs: {log.Count}, of {log.Select(l => l.Skill).Distinct().Count()} skills, that changed nothing: {log.Count(l => l.Changed.StartsWith("Nothing"))}");
Line($"runs of the repo's own skills: handoff-lint {log.Count(l => l.Skill == "handoff-lint")}, expert-review {log.Count(l => l.Skill == "expert-review")}");
foreach (var g in log.GroupBy(l => l.Skill).OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal)) Line($"skill, {g.Key}: {g.Count()} runs, changed something: {g.Count(l => !l.Changed.StartsWith("Nothing"))}");
Line($"reports with a logged review by a JasperFx AI skill: {reports.Count(f => log.Any(l => l.File == f && l.Skill is not "handoff-lint" and not "expert-review"))}");

var deviations = new List<string>();
foreach (var f in reports)
{
    var on = false; var fence = false;
    foreach (var l in text[f])
    {
        if (Regex.IsMatch(l, @"^\s*(`{3,}|~{3,})")) fence = !fence;
        if (fence) continue;
        if (Regex.IsMatch(l, "^#+ ")) { on = l.TrimEnd().EndsWith(" Deviations"); continue; }
        if (on && Regex.IsMatch(l, @"^\d+\. ")) deviations.Add(l);
    }
}
Line($"numbered deviations: {deviations.Count}");
Line($"deviations that tell of edits by a throwaway script: {deviations.Count(d => Regex.IsMatch(d, "throwaway|Python script") && Regex.IsMatch(d, "edit|placed|patch", RegexOptions.IgnoreCase))}");
Line($"deviations that tell of a pull request opened before the review or the checks had ended: {deviations.Count(d => Regex.IsMatch(d, "pull request (was )?opened.*(before|while|after check)"))}");
var items = text["docs/open-items.md"];
var list = items.Count(l => l.StartsWith("- ")); var rows = items.Count(l => l.StartsWith("| ") && !l.StartsWith("| Item "));
Line($"open items: {list + rows}, {list} in lists and {rows} in tables");

Head("Measure 6, the loose ends");
foreach (var (name, what) in new[] { ("6-retros", "lines under Watch next and What slipped"), ("6-deviations", "numbered deviations"), ("6-findings", "points under Context in a report") })
{
    Line($"{what}: {T(name).Rows.Count}");
    Tally(what, T(name).Rows, r => r[T(name).Column("what became of it")]);
}
foreach (var r in T("6-retros").Rows.Where(r => r[3] == "a later retrospective says it again")) Line($"came back: {r[0]}, {r[1]}: {r[2]}: {r[4]}");
foreach (var r in T("6-retros").Rows.Where(r => r[3] == "nothing")) Line($"went nowhere: {r[0]}, {r[1]}: {r[2]}");
Tally("deviations by kind", T("6-deviations").Rows, r => r[1]);
foreach (var g in T("6-deviations").Rows.Where(r => r[1] != "one of its own").GroupBy(r => r[1]).OrderByDescending(g => g.Select(r => r[0]).Distinct().Count()).ThenBy(g => g.Key, StringComparer.Ordinal))
    Line($"a deviation that repeats, {g.Key}: {g.Select(r => r[0]).Distinct().Count()} of 37 passes, of them with nothing done about it: {g.Count(r => r[3] == "nothing")} of {g.Count()}");
var open6 = T("6-open-items").Rows;
Line($"open items whose moment has come by the state page: {open6.Count(r => r[4] == "yes")} of {open6.Count}");
Tally("open items added in box", open6, r => r[3] == "-" ? "no pull request" : int.Parse(r[3]) switch { <= 35 => "1", <= 53 => "2", <= 71 => "3", <= 80 => "4", <= 84 => "5", _ => "6" });
Tally("open items added by", open6, r => r[3] == "-" ? "no pull request" : T("1-bodies").Rows.Single(b => b[0] == r[3])[1]);

Head("The retrospectives' numbers against these");
int[] Pulls(string[] words) => [.. words.Select(int.Parse)];
int Paper(int pull, string folder) => Added(pulls[pull].Merge, folder);
var codeKinds = new[] { "messages late, twice, lost or out of order", "none of the six", "the trade", "one machine against another" };
int Looks(int from, int to, string? of)
{
    var passPulls = passes.Select(p => p.Pull.Number).ToHashSet();
    return faults.Where(r => r[2] == "look-over" && int.Parse(r[3]) is var n && n >= from && n <= to && codeKinds.Contains(r[6]) && (of is null || passPulls.Contains(n) == (of == "pass"))).Sum(r => int.Parse(r[0]));
}
double Mine(string by)
{
    var words = by.Split(' '); var rest = words[1..];
    switch (words[0])
    {
        case "open": return Pulls(rest).Sum(n => (pulls[n].Merged - pulls[n].Opened).TotalHours);
        case "span": return (pulls[int.Parse(rest[1])].Merged - pulls[int.Parse(rest[0])].Opened).TotalHours;
        case "freeze": return passes.Where(p => p.Name == rest[0]).Sum(p => (p.First - p.Frozen).TotalHours);
        case "code": return Pulls(rest).Sum(n => Paper(n, "src/") + Paper(n, "tests/"));
        case "paper": return Pulls(rest).Sum(n => Paper(n, "docs/"));
        case "ratio":
            var set = passes.Where(p => p.Box == rest[0]).DistinctBy(p => p.Pull.Number).ToList();
            return (double)handoffs.Concat(reports).Where(f => f.Contains($"box-{rest[0]}-")).Sum(f => text[f].Length) / set.Sum(p => Added(p.Pull.Merge, "src/") + Added(p.Pull.Merge, "tests/"));
        case "planted": return trials.Where(r => r[0].StartsWith($"box-{rest[0]}-")).Sum(r => int.Parse(r[1]));
        case "caught": return trials.Where(r => r[0].StartsWith($"box-{rest[0]}-")).Sum(r => int.Parse(r[2]));
        case "review": return faults.Where(r => r[3] == rest[0] && r[2] == "expert review of a box").Sum(r => int.Parse(r[0]));
        case "looks": return Looks(int.Parse(rest[0]), int.Parse(rest[1]), null);
        case "passlooks": return Looks(int.Parse(rest[0]), int.Parse(rest[1]), "pass");
        case "handofflooks": return Looks(int.Parse(rest[0]), int.Parse(rest[1]), "handoff");
        default: throw new InvalidOperationException(by);
    }
}
var alike = 0; var unlike = 0;
foreach (var r in T("6-claims").Rows)
{
    var theirs = double.Parse(r[3], System.Globalization.CultureInfo.InvariantCulture); var mine = Mine(r[4]);
    var round = r[1] == "waiting" ? 0.1 : r[4].StartsWith("ratio") ? 0.1 : 0.5;
    var equal = Math.Abs(theirs - mine) < round; if (equal) alike++; else unlike++;
    Line($"{(equal ? "the same" : "differs")}: {r[0]}, {r[1]}, {r[2]}: the retrospective {theirs:0.##}, this count {mine:0.##}");
}
Line($"numbers held against these: {T("6-claims").Rows.Count}, the same {alike}, different {unlike}");

Head("Rows without a source");
foreach (var (name, table) in tables) Line($"{name}: {table.Rows.Count} rows, rows without a source: {table.Rows.Count(r => !Sourced(table, r))}");

bool Sourced(Table table, string[] r)
{
    var source = r[table.Column("source")]; var basis = r[table.Column("basis")];
    if (basis is not ("read" or "worked out")) return false;
    // Where a row says what became of something, that place has to exist too
    if (table.Has("where") && r[table.Column("where")] is var where && where != "-" && !(IsFile(where) && Stands(where))) return false;
    if (IsFile(source)) return Stands(source);
    bool Stands(string source)
    {
        var cut = source.LastIndexOf(':'); var lines = text[source[..cut]]; var number = int.Parse(source[(cut + 1)..]);
        return number >= 1 && number <= lines.Length && lines[number - 1].Trim() != "";
    }
    if (Regex.Match(source, @"^pull (\d+) (?:commit (\d+)|body)$") is { Success: true } m)
        return m.Groups[1].Value == "92" || pulls.TryGetValue(int.Parse(m.Groups[1].Value), out var p) && (!m.Groups[2].Success || int.Parse(m.Groups[2].Value) <= p.Commits.Length);
    if (source.StartsWith("commit ")) return mainLog.Any(c => c[0].StartsWith(source[7..]));
    if (source.StartsWith("tables/")) return tables.ContainsKey(source[7..]);
    return source.StartsWith("GitHub, ") || source.StartsWith("kept only in Erik's clone, ");
}

static bool IsFile(string source) => Regex.IsMatch(source, @"^(docs/|spikes/|src/|tests/|AGENTS\.md|\.claude/)[^ ]*:\d+$");


record Pull(int Number, string Title, DateTimeOffset Opened, DateTimeOffset Merged, string Merge, int Talk, DateTimeOffset[] Commits);
record Pass(string Name, string Box, Pull? Handoff, DateTimeOffset Frozen, Pull Pull, DateTimeOffset First);
class Table(string path)
{
    readonly string[][] all = [.. File.ReadAllText(path).Replace("\r", "").TrimEnd('\n').Split('\n').Select(l => l.Split('\t'))];
    public bool Has(string name) => all[0].Contains(name);
    public List<string[]> Rows => [.. all.Skip(1)];
    public int Column(string name) => Array.IndexOf(all[0], name) is >= 0 and var i ? i : throw new InvalidOperationException($"{path} has no column {name}");
}
