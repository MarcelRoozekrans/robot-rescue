using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Tests.Solver;

public class PuzzleSolverTests
{
    private static PuzzleDefinition Def(params string[] rows) => PuzzleDefinition.Parse(rows);

    private static PuzzleGame Replay(PuzzleDefinition def, IEnumerable<Direction> moves)
    {
        var game = new PuzzleGame(def);
        foreach (var move in moves)
        {
            game.Move(move);
        }
        return game;
    }

    [Fact]
    public void A_puzzle_that_is_already_solved_needs_no_moves()
    {
        var def = Def("@R");
        var state = PuzzleRules.TryMove(def, def.StartState, Direction.Right).State;

        var result = PuzzleSolver.Solve(def, state);

        Assert.True(result.IsSolvable);
        Assert.Empty(result.Moves);
    }

    [Fact]
    public void It_finds_the_shortest_walk()
    {
        var result = PuzzleSolver.Solve(Def("@..R"));

        Assert.True(result.IsSolvable);
        Assert.Equal([Direction.Right, Direction.Right, Direction.Right], result.Moves);
    }

    [Fact]
    public void It_finds_the_shortest_route_around_a_wall()
    {
        var result = PuzzleSolver.Solve(Def("@.#R", "...."));

        Assert.Equal(5, result.Moves.Count);   // down, right, right, right, up
    }

    [Fact]
    public void It_reports_that_a_walled_in_robot_cannot_be_reached()
    {
        var result = PuzzleSolver.Solve(Def("@#R"));

        Assert.False(result.IsSolvable);
        Assert.Empty(result.Moves);
    }

    [Fact]
    public void It_reports_that_a_blocked_crate_makes_a_puzzle_unsolvable()
    {
        // the crate sits in the only corridor, with a wall behind it
        var result = PuzzleSolver.Solve(Def("@$#R"));

        Assert.False(result.IsSolvable);
    }

    [Fact]
    public void It_solves_a_puzzle_that_needs_a_crate_pushed_out_of_the_way()
    {
        var def = Def("#@#", "#$.", "..R");

        var result = PuzzleSolver.Solve(def);

        Assert.Equal([Direction.Down, Direction.Right, Direction.Down], result.Moves);
    }

    [Fact]
    public void It_solves_a_door_puzzle_by_pressing_the_button_with_a_crate()
    {
        var def = Def("@$1", "#a#", "#R#");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.Equal(3, result.Moves.Count);
        Assert.True(Replay(def, result.Moves).IsSolved);
    }

    [Fact]
    public void It_solves_a_heavy_crate_puzzle()
    {
        var def = Def("@$1..", "...A.", "....R");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.Equal(6, result.Moves.Count);
        Assert.True(Replay(def, result.Moves).IsSolved);
    }

    [Fact]
    public void It_solves_a_puzzle_with_two_robots()
    {
        var def = Def("R@.R");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.Equal(4, result.Moves.Count);   // left to one robot, then right across to the other
        Assert.True(Replay(def, result.Moves).IsSolved);
    }

    [Fact]
    public void Playing_the_solution_solves_the_puzzle()
    {
        var def = Def("@.$.#", "..#..", "#...R", ".$...");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.True(Replay(def, result.Moves).IsSolved);
    }
}
