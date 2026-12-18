using System.Text.RegularExpressions;

namespace RobotRescue.Core.Tests.Translations;

public partial class NoHardCodedTextTests
{
    private static IEnumerable<string> GameFiles(string pattern) =>
        Directory.EnumerateFiles(RepoPaths.Game, pattern, SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}.godot{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}export{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));

    private static HashSet<string> Keys { get; } = PoFile.Read(Path.Combine(RepoPaths.Translations, "en.po")).Entries.Keys.ToHashSet();

    [Fact]
    public void Text_in_scenes_is_a_translation_key()
    {
        var offenders = new List<string>();
        foreach (var scene in GameFiles("*.tscn"))
        {
            foreach (var match in SceneText().Matches(File.ReadAllText(scene)).Cast<Match>())
            {
                var value = match.Groups["value"].Value;
                if (HasLetters(value) && !Keys.Contains(value))
                {
                    offenders.Add($"{Path.GetRelativePath(RepoPaths.Root, scene)}: \"{value}\"");
                }
            }
        }

        Assert.True(offenders.Count == 0, "Hard-coded text in scenes:" + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void Scripts_do_not_assign_literal_text_to_controls()
    {
        var offenders = new List<string>();
        foreach (var script in GameFiles("*.cs"))
        {
            foreach (var match in ScriptText().Matches(File.ReadAllText(script)).Cast<Match>())
            {
                if (HasLetters(match.Groups["value"].Value) && !Keys.Contains(match.Groups["value"].Value))
                {
                    offenders.Add($"{Path.GetRelativePath(RepoPaths.Root, script)}: {match.Value}");
                }
            }
        }

        Assert.True(offenders.Count == 0, "Hard-coded text in scripts:" + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void Every_Tr_key_used_in_a_script_exists()
    {
        var missing = new List<string>();
        foreach (var script in GameFiles("*.cs"))
        {
            foreach (var match in TrCall().Matches(File.ReadAllText(script)).Cast<Match>())
            {
                var key = match.Groups["key"].Value;
                if (!Keys.Contains(key))
                {
                    missing.Add($"{Path.GetRelativePath(RepoPaths.Root, script)}: {key}");
                }
            }
        }

        Assert.True(missing.Count == 0, "Unknown translation keys:" + Environment.NewLine + string.Join(Environment.NewLine, missing));
    }

    [Fact]
    public void The_scan_finds_a_hard_coded_text()
    {
        Assert.Matches(SceneText(), "text = \"Start\"");
        Assert.Matches(ScriptText(), "label.Text = \"Start\";");
        Assert.DoesNotMatch(ScriptText(), "label.Text = Tr(\"puzzle.reset\");");
    }

    private static bool HasLetters(string value) => value.Any(char.IsLetter);

    [GeneratedRegex("(?m)^\\s*(?:text|tooltip_text|title|placeholder_text)\\s*=\\s*\"(?<value>[^\"]*)\"")]
    private static partial Regex SceneText();

    [GeneratedRegex("\\.(?:Text|TooltipText|Title|PlaceholderText)\\s*=\\s*\\$?\"(?<value>[^\"]*)\"")]
    private static partial Regex ScriptText();

    [GeneratedRegex("\\bTr\\(\\s*\"(?<key>[^\"]+)\"")]
    private static partial Regex TrCall();
}
