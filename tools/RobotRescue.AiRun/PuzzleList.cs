using System.Text.RegularExpressions;

namespace RobotRescue.AiRun;

internal sealed record ListedPuzzle(int Number, string Name);

internal static partial class PuzzleList
{
    /// <summary>Reads the lines of list_puzzles: a number, a dot, the name and a colon.</summary>
    public static IReadOnlyList<ListedPuzzle> Parse(string text)
    {
        var puzzles = new List<ListedPuzzle>();
        foreach (var line in text.Split('\n'))
        {
            var match = Line().Match(line.TrimEnd('\r'));
            if (match.Success)
            {
                puzzles.Add(new ListedPuzzle(int.Parse(match.Groups[1].Value), match.Groups[2].Value));
            }
        }
        return puzzles;
    }

    [GeneratedRegex(@"^(\d+)\. ([^:]+):")]
    private static partial Regex Line();
}
