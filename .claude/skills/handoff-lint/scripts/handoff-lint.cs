// handoff-lint: a handoff's structure and appendices against docs/handoffs/template.md, and the files a pass placed
// against the handoff's hash list. Carried over from CritterCards at c779642, with one change, to R4. Its rules, R1 to R5,
// are in https://github.com/erikshafer/CritterCards/blob/c779642/docs/skills/handoff-lint/ec.md.
// Run at the repo root:
//   dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- <handoff>                                    a draft, as it stands on disk
//   dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- <handoff> --base <commit>                    a frozen handoff, at its base commit
//   dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- <handoff> --base <commit> --against <commit> and each file placed, at a commit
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
