using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Story;

/// <summary>
/// The story of Home Rock in pictures: the opening, and the place shown before each pair of puzzles.
/// The names are file names: the game loads <c>assets/story/&lt;name&gt;.png</c>.
/// </summary>
public static class HomeRockStory
{
    /// <summary>The three opening pictures in order: the Spark bursts, the robots scatter, Bolt at the station.</summary>
    public static IReadOnlyList<string> Opening { get; } = ["opening-1-spark", "opening-2-scatter", "opening-3-bolt"];

    /// <summary>The five places of Home Rock, one per pair of puzzles, in play order.</summary>
    public static IReadOnlyList<string> Places { get; } =
        ["crash-crater", "cargo-field", "gate-caves", "boulder-ridge", "fog-hollow"];

    /// <summary>True when the puzzle is the first of its pair: the one before it belongs to another robot.</summary>
    public static bool StartsPair(IReadOnlyList<NamedPuzzle> puzzles, int index) =>
        index == 0 || puzzles[index - 1].RobotKey != puzzles[index].RobotKey;

    /// <summary>The place of the pair this puzzle belongs to: the n-th robot of the puzzles is at the n-th place.</summary>
    public static string PlaceOf(IReadOnlyList<NamedPuzzle> puzzles, int index)
    {
        var robots = puzzles.Take(index + 1).Select(p => p.RobotKey).Distinct().Count();
        return Places[robots - 1];
    }
}
