using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Levels;

/// <summary>
/// Which puzzle to play next and what to tell the player about it. Progress is derived from the
/// rescued robots, so nothing besides the station needs saving: a robot that takes two puzzles
/// restarts at its first puzzle after a restart.
/// </summary>
public static class HomeRockProgress
{
    /// <summary>The first puzzle whose robot is not rescued yet, or -1 when every robot is rescued.</summary>
    public static int NextPuzzleIndex(IReadOnlyList<NamedPuzzle> puzzles, IEnumerable<string> rescuedRobots)
    {
        var rescued = rescuedRobots.ToHashSet();
        for (var i = 0; i < puzzles.Count; i++)
        {
            if (!rescued.Contains(puzzles[i].RobotKey))
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>True when solving this puzzle rescues its robot: no later puzzle belongs to the same robot.</summary>
    public static bool RescuesRobot(IReadOnlyList<NamedPuzzle> puzzles, int index) =>
        index == puzzles.Count - 1 || puzzles[index + 1].RobotKey != puzzles[index].RobotKey;

    /// <summary>
    /// The translation key of the instruction shown on this puzzle: the first puzzle teaches moving,
    /// and a puzzle that brings a new element teaches that element. Null when nothing is new.
    /// </summary>
    public static string? InstructionKey(IReadOnlyList<NamedPuzzle> puzzles, int index)
    {
        if (index == 0)
        {
            return "puzzle.instruction_move";
        }

        var before = new HashSet<PuzzleElement>();
        for (var i = 0; i < index; i++)
        {
            before.UnionWith(PuzzleElements.Of(puzzles[i].Definition));
        }

        var added = PuzzleElements.Of(puzzles[index].Definition).Where(e => !before.Contains(e)).Order().ToList();
        return added.Count == 0
            ? null
            : added[0] switch
            {
                PuzzleElement.Crate => "puzzle.instruction_push",
                PuzzleElement.Door => "puzzle.instruction_door",
                PuzzleElement.HeavyCrate => "puzzle.instruction_heavy",
                PuzzleElement.FogAndLamp => "puzzle.instruction_fog",
                PuzzleElement.SecondRobot => "puzzle.instruction_two",
                _ => null,
            };
    }
}
