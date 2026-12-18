using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Tests.Solver;

public class PuzzleCheckTests
{
    private static PuzzleDefinition Def(params string[] rows) => PuzzleDefinition.Parse(rows);

    [Fact]
    public void A_report_gives_solvable_grid_size_and_shortest_solution()
    {
        var report = PuzzleCheck.Run("walk", Def("@..R", "...."));

        Assert.Equal("walk", report.Name);
        Assert.True(report.Solvable);
        Assert.Equal(4, report.Width);
        Assert.Equal(2, report.Height);
        Assert.Equal(3, report.ShortestMoves);
        Assert.True(report.Passes);
        Assert.Empty(report.Problems);
    }

    [Fact]
    public void An_unsolvable_puzzle_fails()
    {
        var report = PuzzleCheck.Run("walled in", Def("@#R"));

        Assert.False(report.Solvable);
        Assert.Null(report.ShortestMoves);
        Assert.False(report.Passes);
        Assert.Contains(report.Problems, p => p.Contains("not solvable", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void A_puzzle_needing_more_than_15_moves_fails()
    {
        var report = PuzzleCheck.Run("long snake", Def("@......", "######.", ".......", ".######", "R......"));

        Assert.True(report.Solvable);
        Assert.Equal(16, report.ShortestMoves);
        Assert.False(report.Passes);
        Assert.Contains(report.Problems, p => p.Contains("16", StringComparison.Ordinal));
    }

    [Fact]
    public void A_puzzle_of_exactly_15_moves_passes()
    {
        var report = PuzzleCheck.Run("snake", Def("@......", "######.", ".......", "R######"));

        Assert.Equal(15, report.ShortestMoves);
        Assert.True(report.Passes);
    }

    [Fact]
    public void The_limits_are_7_by_7_and_15_moves()
    {
        Assert.Equal(7, PuzzleCheck.MaxSize);
        Assert.Equal(15, PuzzleCheck.MaxMoves);
    }

    [Fact]
    public void Every_Home_Rock_puzzle_is_solvable_fits_in_7_by_7_and_needs_at_most_15_moves()
    {
        var failures = HomeRockPuzzles.All
            .Select(p => PuzzleCheck.Run(p.Name, p.Definition))
            .Where(r => !r.Passes)
            .Select(r => $"{r.Name}: {string.Join("; ", r.Problems)}")
            .ToList();

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }
}
