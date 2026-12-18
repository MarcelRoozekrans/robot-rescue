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

    private static NamedPuzzle Needing(string[] rows, params PuzzleNeed[] needs) =>
        new("test", Def(rows)) { Needs = needs };

    [Theory]
    [InlineData(PuzzleNeed.Push, new[] { "@$.R", "...." })]           // can walk around the crate
    [InlineData(PuzzleNeed.Door, new[] { "@.R", "1a." })]              // the door is not on the way
    [InlineData(PuzzleNeed.Heavy, new[] { "1A..", "@..R" })]           // the heavy crate is not on the way
    [InlineData(PuzzleNeed.Lamp, new[] { "@.>", "*~." })]              // the fog is not on the way
    public void The_check_fails_a_puzzle_that_can_be_solved_without_what_it_needs(PuzzleNeed need, string[] rows)
    {
        var report = PuzzleCheck.Run(Needing(rows, need));

        Assert.False(report.Passes);
        Assert.Single(report.Problems);
        Assert.StartsWith("can be solved without", report.Problems[0]);
    }

    [Theory]
    [InlineData(PuzzleNeed.Push, new[] { "@$.", "#.#", "#R#" })]       // the crate has to move out of the corridor
    [InlineData(PuzzleNeed.Door, new[] { "@$1", "#a#", "#R#" })]       // the only way is through the door
    [InlineData(PuzzleNeed.Heavy, new[] { "1$@", ".A.", "#.#", "#R#" })]     // the heavy crate blocks the only way down
    [InlineData(PuzzleNeed.Lamp, new[] { "@.~>", "#*##" })]            // the fog closes the only way
    public void The_check_passes_a_puzzle_that_cannot_be_solved_without_what_it_needs(PuzzleNeed need, string[] rows)
    {
        var report = PuzzleCheck.Run(Needing(rows, need));

        Assert.True(report.Passes, report.ToString());
    }

    [Fact]
    public void Without_turns_unmoved_crates_and_closed_doors_into_walls_and_unlit_lamps_into_floor()
    {
        var def = Def("@$A1a*>", "~......");

        Assert.Equal(["@##1a*>", "~......"], PuzzleCheck.Without(def, PuzzleNeed.Push).Rows.ToArray());
        Assert.Equal(["@$A1#*>", "~......"], PuzzleCheck.Without(def, PuzzleNeed.Door).Rows.ToArray());
        Assert.Equal(["@$#1a*>", "~......"], PuzzleCheck.Without(def, PuzzleNeed.Heavy).Rows.ToArray());
        Assert.Equal(["@$A1a.>", "~......"], PuzzleCheck.Without(def, PuzzleNeed.Lamp).Rows.ToArray());
    }
}
