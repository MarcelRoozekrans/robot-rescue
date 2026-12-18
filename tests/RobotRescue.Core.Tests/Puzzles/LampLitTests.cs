using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Tests.Puzzles;

public class LampLitTests
{
    [Fact]
    public void A_lamp_is_unlit_at_the_start_lit_while_Bolt_stands_on_it_and_stays_lit_after_he_leaves()
    {
        var def = PuzzleDefinition.Parse(["@*~>"]);
        var lamp = new Position(1, 0);

        Assert.False(PuzzleRules.IsLampLit(def, def.StartState, lamp));

        var on = PuzzleRules.TryMove(def, def.StartState, Direction.Right).State;
        Assert.True(PuzzleRules.IsLampLit(def, on, lamp));

        var off = PuzzleRules.TryMove(def, on, Direction.Left).State;
        Assert.True(PuzzleRules.IsLampLit(def, off, lamp));
    }

    [Fact]
    public void Reset_unlights_the_lamp()
    {
        var def = PuzzleDefinition.Parse(["@*~>"]);
        var game = new PuzzleGame(def);
        game.Move(Direction.Right);

        game.Reset();

        Assert.False(PuzzleRules.IsLampLit(def, game.State, new Position(1, 0)));
    }

    [Fact]
    public void A_lamp_without_fog_around_it_is_lit_only_while_something_stands_on_it()
    {
        var def = PuzzleDefinition.Parse(["@*..>"]);
        var on = PuzzleRules.TryMove(def, def.StartState, Direction.Right).State;
        var off = PuzzleRules.TryMove(def, on, Direction.Right).State;

        Assert.True(PuzzleRules.IsLampLit(def, on, new Position(1, 0)));
        Assert.False(PuzzleRules.IsLampLit(def, off, new Position(1, 0)));
    }

    [Fact]
    public void A_square_that_is_not_a_lamp_is_never_lit()
    {
        var def = PuzzleDefinition.Parse(["@*~>"]);

        Assert.False(PuzzleRules.IsLampLit(def, def.StartState, new Position(0, 0)));
    }
}
