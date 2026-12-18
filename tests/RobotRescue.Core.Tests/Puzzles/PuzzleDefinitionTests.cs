using RobotRescue.Core.Puzzles;
using static RobotRescue.Core.Tests.Puzzles.PuzzleTestHelper;

namespace RobotRescue.Core.Tests.Puzzles;

public class PuzzleDefinitionTests
{
    [Fact]
    public void Parse_reads_walls_crates_bolt_and_robots()
    {
        var def = PuzzleDefinition.Parse(["#####", "#@$R#", "#####"]);

        Assert.Equal(5, def.Width);
        Assert.Equal(3, def.Height);
        Assert.Equal(new Position(1, 1), def.BoltStart);
        AssertCrates(def.StartCrates, new Crate(new Position(2, 1), 0));
        Assert.Equal(new[] { new Position(3, 1) }, def.Robots.ToArray());
        Assert.True(def.IsWall(new Position(0, 0)));
        Assert.False(def.IsWall(new Position(1, 1)));
    }

    [Fact]
    public void Parse_reads_buttons_doors_and_heavy_crates_by_channel()
    {
        var def = PuzzleDefinition.Parse(["@1aAR"]);

        Assert.Equal(1, def.ButtonChannelAt(new Position(1, 0)));
        Assert.Equal(1, def.DoorChannelAt(new Position(2, 0)));
        AssertCrates(def.StartCrates, new Crate(new Position(3, 0), 1));
    }

    [Fact]
    public void Positions_outside_the_grid_count_as_walls()
    {
        var def = PuzzleDefinition.Parse(["@R"]);

        Assert.True(def.IsWall(new Position(-1, 0)));
        Assert.True(def.IsWall(new Position(2, 0)));
        Assert.True(def.IsWall(new Position(0, 1)));
    }

    [Fact]
    public void A_grid_of_7_by_7_is_allowed()
    {
        var rows = Enumerable.Repeat(".......", 7).ToArray();
        rows[0] = "@.....R";

        Assert.Equal(7, PuzzleDefinition.Parse(rows).Width);
    }

    [Fact]
    public void A_grid_wider_or_taller_than_7_is_refused()
    {
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse(["@.......R"]));
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse(["@", ".", ".", ".", ".", ".", ".", "R"]));
    }

    [Theory]
    [InlineData("..R")]        // no Bolt
    [InlineData("@@R")]        // two Bolts
    [InlineData("@..")]        // no robot
    [InlineData("@?R")]        // unknown symbol
    public void An_invalid_layout_is_refused(string row)
    {
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse([row]));
    }

    [Fact]
    public void Rows_of_different_length_are_refused()
    {
        Assert.Throws<ArgumentException>(() => PuzzleDefinition.Parse(["@.R", ".."]));
    }
}
