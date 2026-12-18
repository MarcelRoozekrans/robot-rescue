using RobotRescue.Core.Levels;

namespace RobotRescue.Core.Puzzles;

/// <summary>A puzzle with a name, and the key of the robot whose rescue it belongs to.</summary>
/// <param name="Name">Short name, unique within a planet.</param>
/// <param name="Definition">The grid and its pieces.</param>
/// <param name="RobotKey">
/// The robot this puzzle helps to rescue. A robot may need more than one puzzle; it is rescued
/// when the last puzzle with its key is solved. Empty when the puzzle is not part of a rescue.
/// </param>
public sealed record NamedPuzzle(string Name, PuzzleDefinition Definition, string RobotKey = "")
{
    /// <summary>What the puzzle cannot be solved without. The puzzle check proves it.</summary>
    public IReadOnlyList<PuzzleNeed> Needs { get; init; } = [];
}
