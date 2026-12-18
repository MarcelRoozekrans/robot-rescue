using RobotRescue.Core.Levels;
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

/// <summary>
/// Checks that a puzzle is fair: solvable, at most 7 by 7, and at most 15 moves to solve. For a puzzle that
/// lists what it needs, it also checks that it cannot be solved without each of those things.
/// </summary>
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

    /// <summary>The checks of <see cref="Run(string, PuzzleDefinition)"/>, plus one per need of the puzzle.</summary>
    public static PuzzleReport Run(NamedPuzzle puzzle)
    {
        var report = Run(puzzle.Name, puzzle.Definition);
        var problems = report.Problems.ToList();
        foreach (var need in puzzle.Needs)
        {
            if (PuzzleSolver.Solve(Without(puzzle.Definition, need)).IsSolvable)
            {
                problems.Add($"can be solved without {Describe(need)}");
            }
        }
        return report with { Problems = problems };
    }

    public static IReadOnlyList<PuzzleReport> RunAll(IEnumerable<NamedPuzzle> puzzles) =>
        [.. puzzles.Select(Run)];

    /// <summary>
    /// The same puzzle where the need can never be used: crates that never move and doors that never open
    /// are walls, and a lamp plate that never lights is floor. A crate never starts on a button, so a wall
    /// in its place changes nothing else.
    /// </summary>
    public static PuzzleDefinition Without(PuzzleDefinition definition, PuzzleNeed need)
    {
        Func<char, char> change = need switch
        {
            PuzzleNeed.Push => c => c is '$' or (>= 'A' and <= 'I') ? '#' : c,
            PuzzleNeed.Door => c => c is >= 'a' and <= 'i' ? '#' : c,
            PuzzleNeed.Heavy => c => c is >= 'A' and <= 'I' ? '#' : c,
            PuzzleNeed.Lamp => c => c == '*' ? '.' : c,
            _ => throw new ArgumentOutOfRangeException(nameof(need)),
        };
        return PuzzleDefinition.Parse([.. definition.Rows.Select(r => new string([.. r.Select(change)]))]);
    }

    private static string Describe(PuzzleNeed need) => need switch
    {
        PuzzleNeed.Push => "moving a crate",
        PuzzleNeed.Door => "an open door",
        PuzzleNeed.Heavy => "moving a heavy crate",
        _ => "lighting a lamp",
    };
}
