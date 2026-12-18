using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Puzzles;

/// <summary>A puzzle being played: a definition plus the current state, with reset.</summary>
public sealed class PuzzleGame
{
    public PuzzleGame(PuzzleDefinition definition)
    {
        Definition = definition;
        State = definition.StartState;
    }

    public PuzzleDefinition Definition { get; }

    public PuzzleState State { get; private set; }

    /// <summary>True when Bolt reached the gate, or every stuck robot of the puzzle is rescued.</summary>
    public bool IsSolved => PuzzleRules.IsSolved(Definition, State);

    public MoveResult Move(Direction direction)
    {
        var result = PuzzleRules.TryMove(Definition, State, direction);
        State = result.State;
        return result;
    }

    public bool IsDoorOpen(Position door) => PuzzleRules.IsDoorOpen(Definition, State, door);

    /// <summary>The free hint for the current state. Asking costs nothing and changes nothing.</summary>
    public HintResult Hint() => PuzzleHints.Next(Definition, State);

    /// <summary>Puts the puzzle back to its starting state.</summary>
    public void Reset() => State = Definition.StartState;
}
