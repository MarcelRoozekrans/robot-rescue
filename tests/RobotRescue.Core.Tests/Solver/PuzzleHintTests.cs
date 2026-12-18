using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Tests.Solver;

public class PuzzleHintTests
{
    private static PuzzleDefinition Def(params string[] rows) => PuzzleDefinition.Parse(rows);

    [Fact]
    public void The_hint_is_the_first_move_of_a_shortest_solution()
    {
        var def = Def("@..R");

        var hint = PuzzleHints.Next(def, def.StartState);

        Assert.Equal(HintStatus.Move, hint.Status);
        Assert.Equal(Direction.Right, hint.Move);
    }

    [Fact]
    public void Following_the_hint_every_time_solves_the_puzzle_in_the_shortest_number_of_moves()
    {
        var def = Def("@$1..", "...A.", "....R");
        var shortest = PuzzleSolver.Solve(def).Moves.Count;
        var game = new PuzzleGame(def);

        var played = 0;
        while (!game.IsSolved && played <= shortest)
        {
            game.Move(game.Hint().Move!.Value);
            played++;
        }

        Assert.True(game.IsSolved);
        Assert.Equal(shortest, played);
    }

    [Fact]
    public void Each_hint_brings_the_puzzle_one_move_closer_even_after_a_wrong_turn()
    {
        var def = Def("@.....", ".#.#..", "...$.R");
        var game = new PuzzleGame(def);
        game.Move(Direction.Down);   // wander away from the shortest route
        var before = PuzzleSolver.Solve(def, game.State).Moves.Count;

        game.Move(game.Hint().Move!.Value);

        Assert.Equal(before - 1, PuzzleSolver.Solve(def, game.State).Moves.Count);
    }

    [Fact]
    public void Asking_for_a_hint_does_not_change_the_puzzle()
    {
        var game = new PuzzleGame(Def("@..R"));
        var before = game.State;

        game.Hint();

        Assert.Equal(before, game.State);
    }

    [Fact]
    public void A_solved_puzzle_gets_no_move()
    {
        var game = new PuzzleGame(Def("@R"));
        game.Move(Direction.Right);

        var hint = game.Hint();

        Assert.Equal(HintStatus.AlreadySolved, hint.Status);
        Assert.Null(hint.Move);
    }

    [Fact]
    public void A_state_the_player_has_made_unsolvable_says_so_so_the_screen_can_suggest_reset()
    {
        var def = Def("@..R");
        // a crate in the one-square-wide corridor cannot be pushed past the robot
        var wedged = new PuzzleState(new Position(0, 0), [new Crate(new Position(1, 0), 0)], 0);

        Assert.Equal(HintStatus.Move, PuzzleHints.Next(def, def.StartState).Status);

        var hint = PuzzleHints.Next(def, wedged);

        Assert.Equal(HintStatus.Stuck, hint.Status);
        Assert.Null(hint.Move);
    }

    [Fact]
    public void After_a_reset_the_hint_is_the_first_move_again()
    {
        var game = new PuzzleGame(Def("@..R"));
        var first = game.Hint();
        game.Move(Direction.Right);
        game.Move(Direction.Right);

        game.Reset();

        Assert.Equal(first, game.Hint());
    }
}
