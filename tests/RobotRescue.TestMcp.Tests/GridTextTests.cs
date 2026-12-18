using RobotRescue.Core.Puzzles;
using RobotRescue.TestMcp;

namespace RobotRescue.TestMcp.Tests;

public class GridTextTests
{
    private static readonly string[] FirstDoor = ["1..aR", "..#..", "...#.", "$...#", "..@$."];

    private static string Render(string[] rows, PuzzleState? state = null)
    {
        var definition = PuzzleDefinition.Parse(rows);
        return GridText.Render(definition, state ?? definition.StartState);
    }

    private static string[] GridLines(string text) => [.. text.Split('\n').Skip(1).Select(l => l.TrimEnd('\r'))];

    [Fact]
    public void The_start_grid_shows_every_piece_at_its_place()
    {
        var text = Render(FirstDoor);

        Assert.Equal(FirstDoor, GridLines(text).Take(5));
        Assert.StartsWith("Grid 5x5, x to the right and y downwards, both counted from 0:", text);
    }

    [Fact]
    public void The_text_names_bolt_crates_and_stuck_robots_with_coordinates()
    {
        var text = Render(FirstDoor);

        Assert.Contains("Bolt at (2,4).", text);
        Assert.Contains("$ (0,3)", text);
        Assert.Contains("$ (3,4)", text);
        Assert.Contains("Stuck robots: (4,0).", text);
    }

    [Fact]
    public void The_text_has_a_legend()
    {
        Assert.Contains(GridText.Legend, Render(FirstDoor));
    }

    [Fact]
    public void A_closed_door_and_an_unpressed_button_are_described_by_channel()
    {
        var text = Render(FirstDoor);

        Assert.Contains("Channel 1: buttons (0,0) not pressed; doors (3,0) closed.", text);
    }

    [Fact]
    public void A_crate_on_the_button_opens_the_door_and_the_text_still_tells_where_the_button_is()
    {
        var definition = PuzzleDefinition.Parse(FirstDoor);
        var state = new PuzzleState(new Position(2, 4), [new Crate(new Position(0, 0), 0), new Crate(new Position(3, 4), 0)], 0);

        var text = GridText.Render(definition, state);

        // The crate hides the button in the grid, and the open door is drawn as an underscore.
        Assert.Equal('$', GridLines(text)[0][0]);
        Assert.Equal('_', GridLines(text)[0][3]);
        Assert.Contains("Channel 1: buttons (0,0) pressed; doors (3,0) open.", text);
    }

    [Fact]
    public void Bolt_standing_on_the_button_also_presses_it()
    {
        var definition = PuzzleDefinition.Parse(FirstDoor);
        var state = new PuzzleState(new Position(0, 0), [new Crate(new Position(0, 3), 0), new Crate(new Position(3, 4), 0)], 0);

        var text = GridText.Render(definition, state);

        Assert.Equal('@', GridLines(text)[0][0]);
        Assert.Contains("buttons (0,0) pressed", text);
    }

    [Fact]
    public void A_heavy_crate_is_a_capital_letter_and_can_be_pushed_only_while_its_button_is_pressed()
    {
        string[] rows = [".A.@#", "R$.$.", "#....", ".#..1"];
        var definition = PuzzleDefinition.Parse(rows);

        var before = GridText.Render(definition, definition.StartState);
        Assert.Equal('A', GridLines(before)[0][1]);
        Assert.Contains("heavy crates (1,0) cannot be pushed", before);

        var pressed = new PuzzleState(new Position(3, 0), [new Crate(new Position(1, 0), 1), new Crate(new Position(1, 1), 0), new Crate(new Position(4, 3), 0)], 0);
        var after = GridText.Render(definition, pressed);
        Assert.Contains("buttons (4,3) pressed", after);
        Assert.Contains("heavy crates (1,0) can be pushed", after);
    }

    [Fact]
    public void A_rescued_robot_is_drawn_as_floor_and_no_longer_listed()
    {
        var definition = PuzzleDefinition.Parse(["@.R"]);
        var state = new PuzzleState(new Position(2, 0), [], 1);

        var text = GridText.Render(definition, state);

        Assert.Equal("..@", GridLines(text)[0]);
        Assert.Contains("Stuck robots: none.", text);
    }

    [Fact]
    public void A_puzzle_without_crates_says_so()
    {
        Assert.Contains("Crates: none.", Render(["@.R"]));
    }

    [Fact]
    public void A_gate_puzzle_shows_the_gate_fog_and_lamp_and_names_the_goal()
    {
        string[] rows = ["@*~>", "#~##"];

        var text = Render(rows);

        Assert.Equal(rows, GridLines(text).Take(2));
        Assert.Contains("> gate, ~ fog, * lamp plate", text);
        Assert.Contains("Goal: reach a gate at (3,0).", text);
        Assert.Contains("Fog: (2,0), (1,1). Lamp plates: (1,0).", text);
        Assert.DoesNotContain("Stuck robots", text);
    }

    [Fact]
    public void Cleared_fog_is_shown_as_floor()
    {
        var definition = PuzzleDefinition.Parse(["@*~>", "#~##"]);
        var game = new PuzzleGame(definition);
        game.Move(Direction.Right);   // onto the lamp
        game.Move(Direction.Left);

        var text = GridText.Render(definition, game.State);

        Assert.Equal(["@*.>", "#.##"], GridLines(text).Take(2));
        Assert.Contains("Fog: none. Lamp plates: (1,0).", text);
    }
}
