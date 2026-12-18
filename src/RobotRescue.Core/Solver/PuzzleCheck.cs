using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Solver;

/// <param name="ShortestMoves">The number of moves of the shortest solution, or null when not solvable.</param>
/// <param name="Problems">Why the puzzle fails the check. Empty when it passes.</param>
public sealed record PuzzleReport(
    string Name, bool Solvable, int Width, int Height, int? ShortestMoves, IReadOnlyList<string> Problems)
{
    public bool Passes => Problems.Count == 0;

    public override string ToString() =>
        $"{Name}: {(Solvable ? "solvable" : "NOT solvable")}, {Width}x{Height}, "
        + $"{(ShortestMoves is { } n ? $"{n} moves" : "no solution")}"
        + (Passes ? "" : $" - {string.Join("; ", Problems)}");
}

/// <summary>Checks that a puzzle is fair: solvable, at most 7 by 7, and at most 15 moves to solve.</summary>
public static class PuzzleCheck
{
    public const int MaxSize = 7;
    public const int MaxMoves = 15;

    public static PuzzleReport Run(string name, PuzzleDefinition definition)
    {
        var solution = PuzzleSolver.Solve(definition);
        int? shortest = solution.IsSolvable ? solution.Moves.Count : null;

        var problems = new List<string>();
        if (!solution.IsSolvable)
        {
            problems.Add("not solvable");
        }
        if (definition.Width > MaxSize || definition.Height > MaxSize)
        {
            problems.Add($"grid {definition.Width}x{definition.Height} is larger than {MaxSize}x{MaxSize}");
        }
        if (shortest > MaxMoves)
        {
            problems.Add($"shortest solution takes {shortest} moves, more than {MaxMoves}");
        }

        return new PuzzleReport(name, solution.IsSolvable, definition.Width, definition.Height, shortest, problems);
    }

    public static IReadOnlyList<PuzzleReport> RunAll(IEnumerable<NamedPuzzle> puzzles) =>
        [.. puzzles.Select(p => Run(p.Name, p.Definition))];
}
