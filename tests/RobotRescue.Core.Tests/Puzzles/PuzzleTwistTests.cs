using RobotRescue.Core.Puzzles;
using static RobotRescue.Core.Tests.Puzzles.PuzzleTestHelper;

namespace RobotRescue.Core.Tests.Puzzles;

/// <summary>
/// Buttons are digits, doors are lowercase letters and heavy crates are uppercase
/// letters. Channel 1 is button 1, door a and heavy crate A; channel 2 is 2, b and B.
/// </summary>
public class PuzzleTwistTests
{
    private static readonly Position Origin = new(0, 0);

    [Fact]
    public void A_closed_door_blocks_Bolt_like_a_wall()
    {
        var game = Play([".@.", "#a#", "#R#", "1.."], "D");

        Assert.Equal(new Position(1, 0), game.State.Bolt);
        Assert.False(game.IsDoorOpen(new Position(1, 1)));
    }

    [Fact]
    public void A_door_opens_while_a_crate_stands_on_its_button_and_Bolt_can_walk_through()
    {
        var game = Play(["@$1", "#a#", "#R#"], "RDD");

        Assert.True(game.IsDoorOpen(new Position(1, 1)));
        Assert.True(game.IsSolved);
    }

    [Fact]
    public void Bolt_standing_on_the_button_opens_the_door()
    {
        var game = Play(["#a#", "R1@"], "L");

        Assert.True(game.IsDoorOpen(new Position(1, 0)));
    }

    [Fact]
    public void The_door_closes_again_when_the_button_is_released()
    {
        var game = Play(["#a#", "R1@"], "LR");

        Assert.False(game.IsDoorOpen(new Position(1, 0)));
    }

    [Fact]
    public void A_door_with_two_buttons_needs_both_pressed()
    {
        var game = Play(["#a#", "@$1", "1.R"], "R");
        Assert.False(game.IsDoorOpen(new Position(1, 0)));   // crate on one button, other still up

        game.Move(Direction.Left);
        game.Move(Direction.Down);                            // Bolt now on the other button

        Assert.True(game.IsDoorOpen(new Position(1, 0)));
    }

    [Fact]
    public void A_crate_cannot_be_pushed_into_a_closed_door()
    {
        var game = Play([".@.", ".$.", ".a.", "1.R"], "D");

        Assert.Equal(new Position(1, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(1, 1), 0));
    }

    [Fact]
    public void A_crate_can_be_pushed_into_an_open_door()
    {
        var def = PuzzleDefinition.Parse([".@.", ".$.", ".a.", "1.R"]);
        // the second crate stands on the button at (0,3), so the door at (1,2) is open
        var state = new PuzzleState(new Position(1, 0), [new Crate(new Position(1, 1), 0), new Crate(new Position(0, 3), 0)], 0);

        var result = PuzzleRules.TryMove(def, state, Direction.Down);

        Assert.Equal(MoveOutcome.Pushed, result.Outcome);
        Assert.Contains(new Crate(new Position(1, 2), 0), result.State.Crates);
    }

    [Fact]
    public void A_move_that_would_close_a_door_on_a_crate_does_nothing()
    {
        var def = PuzzleDefinition.Parse(["@....", "..1.a", "....R"]);
        // Bolt holds the button open for a crate in the doorway. Stepping off would shut the door on it.
        var state = new PuzzleState(new Position(2, 1), [new Crate(new Position(4, 1), 0)], 0);

        var result = PuzzleRules.TryMove(def, state, Direction.Up);

        Assert.Equal(MoveOutcome.Blocked, result.Outcome);
        Assert.Equal(state, result.State);
    }

    [Fact]
    public void The_same_step_is_allowed_when_nothing_stands_in_the_doorway()
    {
        var def = PuzzleDefinition.Parse(["@....", "..1.a", "....R"]);
        var state = new PuzzleState(new Position(2, 1), [], 0);

        var result = PuzzleRules.TryMove(def, state, Direction.Up);

        Assert.Equal(MoveOutcome.Walked, result.Outcome);
    }

    [Fact]
    public void A_heavy_crate_cannot_be_pushed_while_its_button_is_up()
    {
        var game = Play(["@AR", "1.."], "R");

        Assert.Equal(Origin, game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(1, 0), 1));
    }

    [Fact]
    public void A_heavy_crate_cannot_be_pushed_when_only_another_channel_is_pressed()
    {
        var def = PuzzleDefinition.Parse(["@AR", "21."]);
        // a crate on button 2 does not press button 1
        var state = new PuzzleState(Origin, [new Crate(new Position(1, 0), 1), new Crate(new Position(0, 1), 0)], 0);

        var result = PuzzleRules.TryMove(def, state, Direction.Right);

        Assert.Equal(MoveOutcome.Blocked, result.Outcome);
    }

    [Fact]
    public void A_heavy_crate_can_be_pushed_while_its_button_is_pressed()
    {
        // light crate onto the button first, then the heavy crate moves, then Bolt reaches the robot
        var game = Play(["@$1..", "...A.", "....R"], "RDRRDR");

        Assert.True(game.IsSolved);
        Assert.Equal(new Position(4, 2), game.State.Bolt);
        Assert.Contains(new Crate(new Position(4, 1), 1), game.State.Crates);
    }

    [Fact]
    public void Without_the_light_crate_on_the_button_the_heavy_crate_stays_put()
    {
        var game = Play(["@$1..", "...A.", "....R"], "DRRR");

        Assert.Equal(new Position(2, 1), game.State.Bolt);
        Assert.Contains(new Crate(new Position(3, 1), 1), game.State.Crates);
    }
}
