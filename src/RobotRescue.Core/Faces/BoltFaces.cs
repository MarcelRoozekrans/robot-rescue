using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Faces;

/// <summary>Bolt's six faces. The game shows the picture face-&lt;name&gt;.png for each, in lower case.</summary>
public enum BoltFace
{
    Happy,
    Focused,
    Surprised,
    Thinking,
    Proud,
    Sleepy,
}

/// <summary>What is going on in a puzzle right now, as far as Bolt's face cares.</summary>
/// <param name="SecondsSinceRescue">Seconds since the last rescue in this puzzle; null when there was none.</param>
/// <param name="SecondsSinceSurprise">Seconds since the last surprising move; null when there was none.</param>
/// <param name="HintShown">True while the hint arrow is shown.</param>
/// <param name="Stuck">True while the game says the player is stuck.</param>
/// <param name="NextToFog">True while Bolt stands next to a fog square.</param>
public readonly record struct PuzzleMoment(
    double? SecondsSinceRescue, double? SecondsSinceSurprise, bool HintShown, bool Stuck, bool NextToFog);

/// <summary>Picks the face Bolt shows. Plain rules; the game only shows the face it is given.</summary>
public static class BoltFaces
{
    public const double RescueSeconds = 2;
    public const double SurpriseSeconds = 1;

    /// <summary>At the station Bolt is happy, and proud once all five rooms are open.</summary>
    public static BoltFace AtStation(HomeStation station) => station.IsComplete ? BoltFace.Proud : BoltFace.Happy;

    /// <summary>
    /// In a puzzle. When several apply, the first wins: happy for two seconds after a rescue, surprised for one
    /// second after a surprising move, thinking while the hint shows or the player is stuck, sleepy next to fog,
    /// and focused otherwise.
    /// </summary>
    public static BoltFace InPuzzle(PuzzleMoment moment)
    {
        if (moment.SecondsSinceRescue is { } rescue && rescue < RescueSeconds)
        {
            return BoltFace.Happy;
        }
        if (moment.SecondsSinceSurprise is { } surprise && surprise < SurpriseSeconds)
        {
            return BoltFace.Surprised;
        }
        if (moment.HintShown || moment.Stuck)
        {
            return BoltFace.Thinking;
        }
        return moment.NextToFog ? BoltFace.Sleepy : BoltFace.Focused;
    }

    /// <summary>
    /// True when a move surprises Bolt: it opened a door, or a gate or a stuck robot came into reach, that is
    /// onto one of the four squares beside him, where it was not before the move.
    /// </summary>
    public static bool IsSurprise(PuzzleDefinition definition, PuzzleState before, MoveResult result)
    {
        if (result.Outcome == MoveOutcome.Blocked)
        {
            return false;
        }
        if (result.OpenedDoor)
        {
            return true;
        }
        return Reachable(definition, result.State).Except(Reachable(definition, before)).Any();
    }

    /// <summary>True when one of the four squares beside Bolt has fog that is not cleared yet.</summary>
    public static bool IsNextToFog(PuzzleDefinition definition, PuzzleState state) =>
        Beside(state.Bolt).Any(p => PuzzleRules.IsFoggy(definition, state, p));

    private static IEnumerable<Position> Reachable(PuzzleDefinition definition, PuzzleState state) =>
        Beside(state.Bolt).Where(p => definition.IsGate(p) || IsStuckRobot(definition, state, p));

    private static bool IsStuckRobot(PuzzleDefinition definition, PuzzleState state, Position p)
    {
        var robot = definition.RobotAt(p);
        return robot >= 0 && !state.IsRobotRescued(robot);
    }

    private static IEnumerable<Position> Beside(Position p) =>
        [p.Step(Direction.Up), p.Step(Direction.Down), p.Step(Direction.Left), p.Step(Direction.Right)];

    /// <summary>The file name of a face without its extension, such as face-happy.</summary>
    public static string FileName(BoltFace face) => "face-" + face.ToString().ToLowerInvariant();
}
