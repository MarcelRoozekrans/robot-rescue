using RobotRescue.Core.Puzzles;
using static RobotRescue.Core.Tests.Puzzles.PuzzleTestHelper;

namespace RobotRescue.Core.Tests.Puzzles;

public class PuzzleMovementTests
{
    [Theory]
    [InlineData("U", 1, 0)]
    [InlineData("D", 1, 2)]
    [InlineData("L", 0, 1)]
    [InlineData("R", 2, 1)]
    public void Bolt_moves_one_square_in_each_direction(string moves, int x, int y)
    {
        var game = Play([".....", ".@...", ".....", "R...."], moves);

        Assert.Equal(new Position(x, y), game.State.Bolt);
    }

    [Fact]
    public void Walking_into_a_wall_does_nothing()
    {
        var game = Play(["#@.R"], "L");

        Assert.Equal(new Position(1, 0), game.State.Bolt);
    }

    [Fact]
    public void Walking_off_the_grid_does_nothing()
    {
        var game = Play(["@.R"], "U");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
    }

    [Fact]
    public void Walking_into_a_crate_pushes_it_one_square()
    {
        var game = Play(["@$.R"], "R");

        Assert.Equal(new Position(1, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(2, 0), 0));
    }

    [Fact]
    public void A_crate_cannot_be_pushed_into_a_wall()
    {
        var game = Play(["@$#R"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(1, 0), 0));
    }

    [Fact]
    public void A_crate_cannot_be_pushed_into_another_crate()
    {
        var game = Play(["@$$.R"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
    }

    [Fact]
    public void A_crate_cannot_be_pushed_off_the_grid()
    {
        var game = Play(["@$", ".R"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
    }

    [Fact]
    public void A_crate_cannot_be_pushed_onto_a_stuck_robot()
    {
        var game = Play(["@$R"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
        Assert.False(game.IsSolved);
    }

    [Fact]
    public void Move_reports_what_happened()
    {
        var game = new PuzzleGame(PuzzleDefinition.Parse(["@$..R"]));

        Assert.Equal(MoveOutcome.Pushed, game.Move(Direction.Right).Outcome);
        Assert.Equal(MoveOutcome.Walked, game.Move(Direction.Left).Outcome);
        Assert.Equal(MoveOutcome.Blocked, game.Move(Direction.Left).Outcome);
    }

    [Fact]
    public void A_blocked_move_leaves_the_state_unchanged()
    {
        var game = new PuzzleGame(PuzzleDefinition.Parse(["#@.R"]));
        var before = game.State;

        game.Move(Direction.Left);

        Assert.Equal(before, game.State);
    }
}
