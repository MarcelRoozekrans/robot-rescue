using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Solver;

/// <param name="IsSolvable">False when no sequence of moves rescues every robot.</param>
/// <param name="Moves">A shortest sequence of moves. Empty when already solved or not solvable.</param>
public sealed record SolveResult(bool IsSolvable, IReadOnlyList<Direction> Moves);

/// <summary>
/// Breadth-first search over puzzle states. The first solution found is a shortest one.
/// Puzzles are at most 7 by 7, so the search space is small. For an unsolvable puzzle the
/// search ends once every reachable state has been visited.
/// </summary>
public static class PuzzleSolver
{
    private static readonly Direction[] Directions =
        [Direction.Up, Direction.Down, Direction.Left, Direction.Right];

    public static SolveResult Solve(PuzzleDefinition definition) => Solve(definition, definition.StartState);

    public static SolveResult Solve(PuzzleDefinition definition, PuzzleState start)
    {
        var goal = definition.Robots.Length;
        if (start.RescuedCount == goal)
        {
            return new SolveResult(true, []);
        }

        var cameFrom = new Dictionary<PuzzleState, (PuzzleState Previous, Direction Move)>();
        var seen = new HashSet<PuzzleState> { start };
        var queue = new Queue<PuzzleState>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var direction in Directions)
            {
                var result = PuzzleRules.TryMove(definition, current, direction);
                if (result.Outcome == MoveOutcome.Blocked || !seen.Add(result.State))
                {
                    continue;
                }

                cameFrom[result.State] = (current, direction);
                if (result.State.RescuedCount == goal)
                {
                    return new SolveResult(true, PathTo(result.State, cameFrom));
                }
                queue.Enqueue(result.State);
            }
        }

        return new SolveResult(false, []);
    }

    private static List<Direction> PathTo(
        PuzzleState end, Dictionary<PuzzleState, (PuzzleState Previous, Direction Move)> cameFrom)
    {
        var moves = new List<Direction>();
        for (var state = end; cameFrom.TryGetValue(state, out var step); state = step.Previous)
        {
            moves.Add(step.Move);
        }
        moves.Reverse();
        return moves;
    }
}
