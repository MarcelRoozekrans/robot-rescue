using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Tests.Solver;

public class GateFogSolverTests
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
    public void The_solver_takes_the_gate_as_the_goal()
    {
        var def = Def("@..", ".#.", "..>");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.Equal(4, result.Moves.Count);
        Assert.True(Replay(def, result.Moves).IsSolved);
    }

    [Fact]
    public void The_solver_lights_a_lamp_to_get_through_the_fog()
    {
        // The only way to the gate is through the fog at (2,0), next to the lamp at (1,1).
        var def = Def("@.~>", "#*##");

        var result = PuzzleSolver.Solve(def);

        Assert.True(result.IsSolvable);
        Assert.Equal([Direction.Right, Direction.Down, Direction.Up, Direction.Right, Direction.Right], result.Moves);
    }

    [Fact]
    public void Without_a_lamp_the_fog_makes_the_puzzle_unsolvable()
    {
        var def = Def("@.~>", "####");

        Assert.False(PuzzleSolver.Solve(def).IsSolvable);
    }

    [Fact]
    public void The_hint_shows_a_move_towards_the_gate()
    {
        var def = Def("...", "@.>");

        var hint = PuzzleHints.Next(def, def.StartState);

        Assert.Equal(HintStatus.Move, hint.Status);
        Assert.Equal(Direction.Right, hint.Move);
    }

    [Fact]
    public void Following_the_hint_through_the_fog_reaches_the_gate()
    {
        var game = new PuzzleGame(Def("@.~>", "#*##"));

        for (var i = 0; i < 10 && !game.IsSolved; i++)
        {
            game.Move(game.Hint().Move!.Value);
        }

        Assert.True(game.IsSolved);
        Assert.Equal(HintStatus.AlreadySolved, game.Hint().Status);
    }

    [Fact]
    public void The_check_passes_a_gate_puzzle_and_counts_the_moves_to_the_gate()
    {
        var report = PuzzleCheck.Run("gate", Def("@.~>", "#*##"));

        Assert.True(report.Passes, report.ToString());
        Assert.Equal(5, report.ShortestMoves);
    }

    [Fact]
    public void The_check_fails_a_gate_puzzle_behind_fog_that_no_lamp_clears()
    {
        var report = PuzzleCheck.Run("fogged", Def("@.~>", "####"));

        Assert.False(report.Passes);
        Assert.Contains("not solvable", report.Problems);
    }
}
