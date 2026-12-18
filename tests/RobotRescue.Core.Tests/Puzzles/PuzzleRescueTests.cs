using RobotRescue.Core.Puzzles;
using static RobotRescue.Core.Tests.Puzzles.PuzzleTestHelper;

namespace RobotRescue.Core.Tests.Puzzles;

public class PuzzleRescueTests
{
    [Fact]
    public void Reaching_a_stuck_robot_rescues_it_and_solves_a_one_robot_puzzle()
    {
        var game = Play(["@.R"], "RR");

        Assert.True(game.IsSolved);
        Assert.Equal(1, game.State.RescuedCount);
    }

    [Fact]
    public void The_move_that_reaches_a_robot_says_so()
    {
        var game = new PuzzleGame(PuzzleDefinition.Parse(["@R"]));

        var result = game.Move(Direction.Right);

        Assert.True(result.RescuedRobot);
        Assert.Equal(MoveOutcome.Walked, result.Outcome);
    }

    [Fact]
    public void A_puzzle_is_not_solved_before_the_robot_is_reached()
    {
        var game = Play(["@..R"], "R");

        Assert.False(game.IsSolved);
    }

    [Fact]
    public void A_puzzle_with_two_robots_is_solved_only_when_both_are_rescued()
    {
        var layout = new[] { "R@.R" };

        var one = Play(layout, "L");
        var both = Play(layout, "LRRR");

        Assert.False(one.IsSolved);
        Assert.Equal(1, one.State.RescuedCount);
        Assert.True(both.IsSolved);
        Assert.Equal(2, both.State.RescuedCount);
    }

    [Fact]
    public void A_rescued_robot_square_is_free_floor_afterwards()
    {
        var game = Play(["R@$."], "LRR");

        Assert.Equal(new Position(2, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(3, 0), 0));
    }

    [Fact]
    public void A_crate_can_be_pushed_onto_the_square_of_a_rescued_robot()
    {
        var game = Play(["R@$..", "....."], "LDRRRULL");

        Assert.Equal(1, game.State.RescuedCount);
        AssertCrates(game.State.Crates, new Crate(new Position(0, 0), 0));
    }

    [Fact]
    public void Clearing_the_path_with_a_pushed_crate_reaches_the_robot()
    {
        var game = Play(["#@#", "#$.", "..R"], "DRD");

        Assert.Equal(new Position(2, 2), game.State.Bolt);
        Assert.True(game.IsSolved);
    }

    [Fact]
    public void Reset_returns_the_puzzle_to_its_starting_state()
    {
        var game = Play(["@$.R"], "RR");
        Assert.NotEqual(game.Definition.StartState, game.State);

        game.Reset();

        Assert.Equal(game.Definition.StartState, game.State);
        Assert.Equal(new Position(0, 0), game.State.Bolt);
        Assert.Equal(0, game.State.RescuedCount);
        Assert.False(game.IsSolved);
    }
}
