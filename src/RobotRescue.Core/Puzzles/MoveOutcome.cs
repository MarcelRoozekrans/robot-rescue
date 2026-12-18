namespace RobotRescue.Core.Puzzles;

public enum MoveOutcome
{
    /// <summary>Nothing happened: a wall, a closed door, a blocked crate or a heavy crate.</summary>
    Blocked,

    /// <summary>Bolt moved one square.</summary>
    Walked,

    /// <summary>Bolt moved one square and pushed a crate one square.</summary>
    Pushed,
}

/// <param name="State">The state after the move. The same state as before when the move was blocked.</param>
/// <param name="Outcome">What the move did.</param>
/// <param name="RescuedRobot">True when this move reached a stuck robot.</param>
/// <param name="ReachedGate">True when this move reached a gate.</param>
/// <param name="OpenedDoor">True when a door that was closed before this move is open after it.</param>
public readonly record struct MoveResult(
    PuzzleState State, MoveOutcome Outcome, bool RescuedRobot, bool ReachedGate = false, bool OpenedDoor = false);
