using System.Text.RegularExpressions;

namespace Velle.Docs;

internal sealed class ExampleSourceExtractor
{
    private static readonly Regex CaseHeader = new(@"^\s*case\s+""([^""]+)""\s*:\s*$", RegexOptions.Compiled);
    private static readonly Regex BreakLine = new(@"^\s*break;\s*$", RegexOptions.Compiled);
    private static readonly Regex MemberName = new(
        @"\b(?:class|record|struct|enum)\s+(\w+)|(?:private|protected|public|internal)(?:\s+(?:static|readonly))*\s+[\w<>?,\s]+\s+(\w+)\s*(?:=|=>|\{)",
        RegexOptions.Compiled);

    private readonly Dictionary<string, string> examples = new(StringComparer.Ordinal);

    public ExampleSourceExtractor(ResourceFiles inputs)
    {
        foreach (var path in inputs.Paths.Where(p => p.StartsWith("examples/", StringComparison.Ordinal) && p.EndsWith(".razor", StringComparison.Ordinal)))
        {
            ParseRazorFile(inputs.ReadText(path));
        }
    }

    public string GetRazorCode(string exampleId) =>
        examples.TryGetValue(exampleId, out var code)
            ? code
            : throw new InvalidDataException($"Example '{exampleId}' was not found in Examples/*.razor and has no CodeOverride.");

    private void ParseRazorFile(string source)
    {
        var normalized = source.Replace("\r\n", "\n", StringComparison.Ordinal);
        var codeMarker = "\n@code\n";
        var codeIndex = normalized.IndexOf("\n@code {", StringComparison.Ordinal);
        if (codeIndex < 0)
        {
            codeIndex = normalized.IndexOf(codeMarker, StringComparison.Ordinal);
        }

        var markupSection = codeIndex >= 0 ? normalized[..codeIndex] : normalized;
        var codeMembers = codeIndex >= 0 ? ParseCodeMembers(normalized[codeIndex..]) : [];

        var lines = markupSection.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var match = CaseHeader.Match(lines[i]);
            if (!match.Success) continue;

            var id = match.Groups[1].Value;
            var bodyLines = new List<string>();
            for (i++; i < lines.Length; i++)
            {
                if (BreakLine.IsMatch(lines[i])) break;
                bodyLines.Add(lines[i]);
            }

            var markup = Dedent(bodyLines);
            var referenced = FindReferencedMembers(markup, codeMembers);
            var fullCode = referenced.Count == 0
                ? markup
                : $"{markup}\n\n@code {{\n{string.Join("\n\n", referenced.Select(m => m.Source))}\n}}";

            if (!examples.TryAdd(id, fullCode))
            {
                throw new InvalidDataException($"Duplicate Razor example id '{id}'.");
            }
        }
    }

    private sealed record CodeMember(string Name, string Source);

    private static List<CodeMember> ParseCodeMembers(string codeSection)
    {
        var openBrace = codeSection.IndexOf('{');
        var closeBrace = codeSection.LastIndexOf('}');
        if (openBrace < 0 || closeBrace <= openBrace) return [];

        var body = codeSection[(openBrace + 1)..closeBrace];
        var lines = body.Split('\n');
        var chunks = new List<List<string>>();
        var current = new List<string>();
        var depth = 0;

        foreach (var line in lines)
        {
            if (depth == 0 && string.IsNullOrWhiteSpace(line))
            {
                if (current.Count > 0)
                {
                    chunks.Add(current);
                    current = [];
                }
                continue;
            }

            current.Add(line);
            depth += CountBraceDelta(line);
        }

        if (current.Count > 0)
        {
            chunks.Add(current);
        }

        var members = new List<CodeMember>();
        foreach (var chunk in chunks)
        {
            var dedented = Dedent(chunk);
            if (dedented.Contains("[Parameter]", StringComparison.Ordinal) && dedented.Contains(" Id ", StringComparison.Ordinal))
            {
                continue;
            }

            var firstLine = dedented.Split('\n')[0];
            var match = MemberName.Match(firstLine);
            if (!match.Success) continue;

            var name = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value;
            var indented = Indent(dedented, "    ");
            members.Add(new CodeMember(name, indented));
        }

        return members;
    }

    private static List<CodeMember> FindReferencedMembers(string markup, List<CodeMember> allMembers)
    {
        if (allMembers.Count == 0) return [];

        var needed = new HashSet<string>(StringComparer.Ordinal);
        var queue = new Queue<string>();
        queue.Enqueue(markup);

        while (queue.Count > 0)
        {
            var text = queue.Dequeue();
            foreach (var member in allMembers)
            {
                if (needed.Contains(member.Name)) continue;
                if (Regex.IsMatch(text, $@"\b{Regex.Escape(member.Name)}\b"))
                {
                    needed.Add(member.Name);
                    queue.Enqueue(member.Source);
                }
            }
        }

        return allMembers.Where(m => needed.Contains(m.Name)).ToList();
    }

    private static int CountBraceDelta(string line)
    {
        var delta = 0;
        var inString = false;
        var escaped = false;
        foreach (var ch in line)
        {
            if (escaped)
            {
                escaped = false;
                continue;
            }
            if (ch == '\\' && inString)
            {
                escaped = true;
                continue;
            }
            if (ch == '"')
            {
                inString = !inString;
                continue;
            }
            if (inString) continue;
            if (ch is '{' or '[') delta++;
            else if (ch is '}' or ']') delta--;
        }
        return delta;
    }

    private static string Dedent(List<string> lines)
    {
        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[0])) lines.RemoveAt(0);
        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[^1])) lines.RemoveAt(lines.Count - 1);
        if (lines.Count == 0) return "";

        var minIndent = lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Min(line => line.Length - line.TrimStart(' ').Length);

        return string.Join('\n', lines.Select(line =>
            line.Length >= minIndent ? line[minIndent..] : line.TrimEnd()));
    }

    private static string Indent(string text, string prefix) =>
        string.Join('\n', text.Split('\n').Select(line => line.Length == 0 ? "" : prefix + line));
}
