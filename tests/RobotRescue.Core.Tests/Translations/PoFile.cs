using System.Text;
using System.Text.RegularExpressions;

namespace RobotRescue.Core.Tests.Translations;

/// <summary>A small reader for the .po files of the game: msgid and msgstr, no plurals or contexts.</summary>
internal sealed class PoFile
{
    private PoFile(string path, string language, Dictionary<string, string> entries, List<string> duplicates)
    {
        Path = path;
        Language = language;
        Entries = entries;
        Duplicates = duplicates;
    }

    public string Path { get; }

    /// <summary>The value of the Language header.</summary>
    public string Language { get; }

    public Dictionary<string, string> Entries { get; }

    public List<string> Duplicates { get; }

    public static PoFile Read(string path)
    {
        var entries = new Dictionary<string, string>();
        var duplicates = new List<string>();
        string? id = null;
        var current = new StringBuilder();
        string? target = null;
        var headerText = "";

        void Flush()
        {
            if (target == "msgstr" && id is not null)
            {
                if (id.Length == 0)
                {
                    headerText = current.ToString();
                }
                else if (!entries.TryAdd(id, current.ToString()))
                {
                    duplicates.Add(id);
                }
            }
        }

        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }
            if (line.StartsWith("msgid ", StringComparison.Ordinal))
            {
                Flush();
                id = null;
                current.Clear();
                target = "msgid";
                current.Append(Unquote(line["msgid ".Length..]));
            }
            else if (line.StartsWith("msgstr ", StringComparison.Ordinal))
            {
                id = current.ToString();
                current.Clear();
                target = "msgstr";
                current.Append(Unquote(line["msgstr ".Length..]));
            }
            else if (line.StartsWith('"'))
            {
                current.Append(Unquote(line));
            }
            else
            {
                throw new FormatException($"{path}: cannot read line '{line}'.");
            }
        }
        Flush();

        var language = Regex.Match(headerText, @"Language:\s*([A-Za-z_\-]+)").Groups[1].Value;
        return new PoFile(path, language, entries, duplicates);
    }

    private static string Unquote(string quoted)
    {
        var text = quoted.Trim();
        if (text.Length < 2 || text[0] != '"' || text[^1] != '"')
        {
            throw new FormatException($"Not a quoted string: {quoted}");
        }
        return text[1..^1].Replace("\\n", "\n").Replace("\\\"", "\"").Replace("\\\\", "\\");
    }
}
