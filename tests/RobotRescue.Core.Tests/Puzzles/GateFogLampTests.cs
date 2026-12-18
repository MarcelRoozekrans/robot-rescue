using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using static RobotRescue.Core.Tests.Puzzles.PuzzleTestHelper;

namespace RobotRescue.Core.Tests.Puzzles;

/// <summary>
/// <c>&gt;</c> is a gate, <c>~</c> fog and <c>*</c> a lamp plate. A puzzle with a gate is solved
/// when Bolt reaches the gate. Fog blocks Bolt and crates until Bolt or a crate stands on a
/// lamp plate next to it.
/// </summary>
public class GateFogLampTests
{
    [Fact]
    public void Parse_reads_gates_fog_and_lamp_plates()
    {
        var def = PuzzleDefinition.Parse(["@~*>"]);

        Assert.Equal([new Position(3, 0)], def.Gates.ToArray());
        Assert.Equal([new Position(1, 0)], def.Fog.ToArray());
        Assert.Equal([new Position(2, 0)], def.Lamps.ToArray());
        Assert.True(def.IsGate(new Position(3, 0)));
        Assert.True(def.IsLamp(new Position(2, 0)));
        Assert.True(def.EndsAtGate);
        Assert.Empty(def.Robots);
    }

    [Fact]
    public void The_level_file_accepts_the_new_symbols()
    {
        var puzzle = LevelLoader.Parse("""{ "name": "fog", "robot": "robot-5", "rows": ["@~*>"] }""", "fog.json");

        Assert.True(puzzle.Definition.EndsAtGate);
        Assert.Single(puzzle.Definition.Fog);
        Assert.Single(puzzle.Definition.Lamps);
    }

    [Fact]
    public void Doors_and_heavy_crates_keep_their_letters_next_to_the_new_symbols()
    {
        var def = PuzzleDefinition.Parse(["@1aA>", "~*..."]);

        Assert.Equal(1, def.DoorChannelAt(new Position(2, 0)));
        AssertCrates(def.StartCrates, new Crate(new Position(3, 0), 1));
        Assert.Single(def.Gates);
    }

    [Fact]
    public void A_puzzle_needs_a_robot_or_a_gate()
    {
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse(["@.."]));
    }

    [Fact]
    public void A_puzzle_ends_at_a_gate_or_at_its_robots_not_both()
    {
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse(["@R>"]));
    }

    [Fact]
    public void Reaching_the_gate_solves_the_puzzle_and_rescues_no_robot()
    {
        var game = new PuzzleGame(PuzzleDefinition.Parse(["@.>"]));

        var first = game.Move(Direction.Right);
        Assert.False(game.IsSolved);
        Assert.False(first.ReachedGate);

        var last = game.Move(Direction.Right);

        Assert.True(game.IsSolved);
        Assert.True(last.ReachedGate);
        Assert.False(last.RescuedRobot);
        Assert.Equal(0, game.State.RescuedCount);
    }

    [Fact]
    public void A_crate_cannot_be_pushed_onto_a_gate()
    {
        var game = Play(["@$>", "..."], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(1, 0), 0));
    }

    [Fact]
    public void A_heavy_crate_cannot_be_pushed_onto_a_gate_either()
    {
        var game = Play(["1@A>", "...."], "LRR");

        Assert.Equal(new Position(1, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(2, 0), 1));
    }

    [Fact]
    public void Fog_blocks_Bolt()
    {
        var game = Play(["@~>"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
    }

    [Fact]
    public void Fog_blocks_a_crate()
    {
        var game = Play(["@$~", "..>"], "R");

        Assert.Equal(new Position(0, 0), game.State.Bolt);
        AssertCrates(game.State.Crates, new Crate(new Position(1, 0), 0));
    }

    [Fact]
    public void Bolt_on_a_lamp_plate_clears_the_fog_on_the_eight_squares_around_it()
    {
        var def = PuzzleDefinition.Parse(["~~~~", "~*~~", "~~~~", "@..>"]);

        var lit = PuzzleRules.LightLamps(def, new PuzzleState(new Position(1, 1), [], 0));

        foreach (var fog in def.Fog)
        {
            var around = fog.X <= 2;   // the lamp is at (1,1): columns 0 to 2, rows 0 to 2
            Assert.Equal(!around, PuzzleRules.IsFoggy(def, lit, fog));
        }
    }

    [Fact]
    public void Walking_onto_a_lamp_plate_lights_it_and_the_fog_stays_clear_after_Bolt_walks_off()
    {
        var game = Play(["@*~>"], "R");
        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(2, 0)));

        game.Move(Direction.Left);
        Assert.Equal(new Position(0, 0), game.State.Bolt);
        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(2, 0)));

        game.Move(Direction.Right);
        game.Move(Direction.Right);
        game.Move(Direction.Right);
        Assert.True(game.IsSolved);
    }

    [Fact]
    public void A_crate_on_a_lamp_plate_clears_the_fog_and_it_stays_clear_when_the_crate_and_Bolt_move_on()
    {
        var game = Play(["@$*..", "~~~~>"], "R");   // the crate is on the lamp at (2,0)
        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(1, 1)));
        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(3, 1)));
        Assert.True(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(0, 1)));

        game.Move(Direction.Right);   // the crate leaves the plate, Bolt steps on it
        game.Move(Direction.Right);   // both off the plate now
        AssertCrates(game.State.Crates, new Crate(new Position(4, 0), 0));
        Assert.Equal(new Position(3, 0), game.State.Bolt);

        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(2, 1)));
        game.Move(Direction.Down);
        game.Move(Direction.Right);
        Assert.True(game.IsSolved);
    }

    [Fact]
    public void Reset_brings_the_fog_back()
    {
        var game = Play(["@*~>"], "R");
        Assert.False(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(2, 0)));

        game.Reset();

        Assert.True(PuzzleRules.IsFoggy(game.Definition, game.State, new Position(2, 0)));
    }

    [Fact]
    public void States_with_different_cleared_fog_are_different_states()
    {
        var a = new PuzzleState(new Position(0, 0), [], 0, 0);
        var b = new PuzzleState(new Position(0, 0), [], 0, 1);

        Assert.NotEqual(a, b);
    }
}
