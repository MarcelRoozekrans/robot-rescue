using RobotRescue.Core.Levels;

namespace RobotRescue.Core.Tests.Levels;

public class LevelLoaderTests
{
    [Fact]
    public void A_valid_file_becomes_a_named_puzzle_with_a_robot_key()
    {
        var puzzle = LevelLoader.Parse("""{ "name": "walk", "robot": "robot-1", "rows": ["@.R"] }""", "walk.json");

        Assert.Equal("walk", puzzle.Name);
        Assert.Equal("robot-1", puzzle.RobotKey);
        Assert.Equal(3, puzzle.Definition.Width);
    }

    [Theory]
    [InlineData("not json at all")]
    [InlineData("""{ "name": "x", "robot": "robot-1" }""")]                                  // no rows
    [InlineData("""{ "name": "x", "robot": "robot-1", "rows": [] }""")]                       // empty rows
    [InlineData("""{ "robot": "robot-1", "rows": ["@R"] }""")]                                // no name
    [InlineData("""{ "name": "x", "rows": ["@R"] }""")]                                       // no robot
    [InlineData("""{ "name": "x", "robot": "robot-1", "rows": ["@R"], "extra": 1 }""")]       // unknown field
    [InlineData("""{ "name": "x", "robot": "robot-1", "rows": ["@?R"] }""")]                  // unknown symbol
    [InlineData("""{ "name": "x", "robot": "robot-1", "rows": ["..R"] }""")]                  // no Bolt
    [InlineData("""{ "name": "x", "robot": "robot-1", "rows": ["@.........R"] }""")]          // wider than 7
    [InlineData("null")]
    public void A_file_that_does_not_parse_fails_and_names_the_file(string json)
    {
        var error = Assert.Throws<FormatException>(() => LevelLoader.Parse(json, "broken.json"));

        Assert.StartsWith("broken.json:", error.Message);
    }

    [Fact]
    public void Needs_are_read_and_are_empty_when_left_out()
    {
        var with = LevelLoader.Parse("""{ "name": "n", "robot": "robot-1", "needs": ["push", "Door", "heavy", "lamp"], "rows": ["@R"] }""", "n.json");
        var without = LevelLoader.Parse("""{ "name": "n", "robot": "robot-1", "rows": ["@R"] }""", "n.json");

        Assert.Equal([PuzzleNeed.Push, PuzzleNeed.Door, PuzzleNeed.Heavy, PuzzleNeed.Lamp], with.Needs);
        Assert.Empty(without.Needs);
    }

    [Theory]
    [InlineData("jump")]
    [InlineData("0")]
    public void An_unknown_need_names_the_file(string need)
    {
        var e = Assert.Throws<FormatException>(() =>
            LevelLoader.Parse($$"""{ "name": "n", "robot": "robot-1", "needs": ["{{need}}"], "rows": ["@R"] }""", "bad.json"));

        Assert.StartsWith("bad.json:", e.Message);
    }
}
