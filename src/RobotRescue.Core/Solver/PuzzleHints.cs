using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Solver;

public enum HintStatus
{
    /// <summary>The hint is a move that brings the puzzle one move closer to solved.</summary>
    Move,

    /// <summary>The puzzle is already solved.</summary>
    AlreadySolved,

    /// <summary>No move leads to a solution from here, for example after a crate got wedged. Reset helps.</summary>
    Stuck,
}

public readonly record struct HintResult(HintStatus Status, Direction? Move);

/// <summary>The free hint: the first move of a shortest solution from the current state.</summary>
public static class PuzzleHints
{
    public static HintResult Next(PuzzleDefinition definition, PuzzleState state)
    {
        var solution = PuzzleSolver.Solve(definition, state);
        if (!solution.IsSolvable)
        {
            return new HintResult(HintStatus.Stuck, null);
        }
        if (solution.Moves.Count == 0)
        {
            return new HintResult(HintStatus.AlreadySolved, null);
        }
        return new HintResult(HintStatus.Move, solution.Moves[0]);
    }
}
