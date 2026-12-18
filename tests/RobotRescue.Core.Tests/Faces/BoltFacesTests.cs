using RobotRescue.Core.Faces;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Tests.Faces;

public class BoltFacesTests
{
    private static readonly PuzzleMoment Calm = new(null, null, false, false, false);

    [Fact]
    public void At_the_station_Bolt_is_happy_and_proud_once_all_five_rooms_are_open()
    {
        Assert.Equal(BoltFace.Happy, BoltFaces.AtStation(new HomeStation()));
        Assert.Equal(BoltFace.Happy, BoltFaces.AtStation(HomeStation.Restore(["robot-1", "robot-2"])));
        Assert.Equal(BoltFace.Proud, BoltFaces.AtStation(HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"])));
    }

    [Fact]
    public void In_a_puzzle_with_nothing_else_going_on_Bolt_is_focused()
    {
        Assert.Equal(BoltFace.Focused, BoltFaces.InPuzzle(Calm));
    }

    [Fact]
    public void A_hint_or_being_stuck_makes_Bolt_think()
    {
        Assert.Equal(BoltFace.Thinking, BoltFaces.InPuzzle(Calm with { HintShown = true }));
        Assert.Equal(BoltFace.Thinking, BoltFaces.InPuzzle(Calm with { Stuck = true }));
    }

    [Fact]
    public void Next_to_fog_Bolt_is_sleepy()
    {
        Assert.Equal(BoltFace.Sleepy, BoltFaces.InPuzzle(Calm with { NextToFog = true }));
    }

    [Fact]
    public void A_surprise_lasts_one_second()
    {
        Assert.Equal(BoltFace.Surprised, BoltFaces.InPuzzle(Calm with { SecondsSinceSurprise = 0 }));
        Assert.Equal(BoltFace.Surprised, BoltFaces.InPuzzle(Calm with { SecondsSinceSurprise = 0.99 }));
        Assert.Equal(BoltFace.Focused, BoltFaces.InPuzzle(Calm with { SecondsSinceSurprise = 1 }));
    }

    [Fact]
    public void After_a_rescue_Bolt_is_happy_for_two_seconds()
    {
        Assert.Equal(BoltFace.Happy, BoltFaces.InPuzzle(Calm with { SecondsSinceRescue = 1.9 }));
        Assert.Equal(BoltFace.Focused, BoltFaces.InPuzzle(Calm with { SecondsSinceRescue = 2 }));
    }

    [Fact]
    public void When_several_apply_rescue_beats_surprise_beats_thinking_beats_fog()
    {
        var all = new PuzzleMoment(0.5, 0.5, true, true, true);

        Assert.Equal(BoltFace.Happy, BoltFaces.InPuzzle(all));
        Assert.Equal(BoltFace.Surprised, BoltFaces.InPuzzle(all with { SecondsSinceRescue = null }));
        Assert.Equal(BoltFace.Thinking, BoltFaces.InPuzzle(all with { SecondsSinceRescue = null, SecondsSinceSurprise = 5 }));
        Assert.Equal(BoltFace.Sleepy, BoltFaces.InPuzzle(all with { SecondsSinceRescue = null, SecondsSinceSurprise = null, HintShown = false, Stuck = false }));
    }

    private static bool Surprise(string[] rows, Direction direction)
    {
        var def = PuzzleDefinition.Parse(rows);
        return BoltFaces.IsSurprise(def, def.StartState, PuzzleRules.TryMove(def, def.StartState, direction));
    }

    [Fact]
    public void Opening_a_door_is_a_surprise()
    {
        Assert.True(Surprise(["@1a..R"], Direction.Right));
    }

    [Fact]
    public void A_robot_or_gate_coming_into_reach_is_a_surprise()
    {
        Assert.True(Surprise(["@.R"], Direction.Right));
        Assert.True(Surprise(["@.>"], Direction.Right));
    }

    [Fact]
    public void A_plain_step_or_a_blocked_move_is_no_surprise()
    {
        Assert.False(Surprise(["@...R"], Direction.Right));
        Assert.False(Surprise(["@#.R"], Direction.Right));
    }

    [Fact]
    public void Staying_next_to_a_robot_is_no_new_surprise()
    {
        var def = PuzzleDefinition.Parse([".@.", ".R."]);

        var result = PuzzleRules.TryMove(def, def.StartState, Direction.Up);

        Assert.False(BoltFaces.IsSurprise(def, def.StartState, result));
    }

    [Fact]
    public void Bolt_is_next_to_fog_until_it_is_cleared()
    {
        var def = PuzzleDefinition.Parse(["@~*.>", "....."]);

        Assert.True(BoltFaces.IsNextToFog(def, def.StartState));
        var down = PuzzleRules.TryMove(def, def.StartState, Direction.Down).State;
        Assert.False(BoltFaces.IsNextToFog(def, down));
    }

    [Fact]
    public void Each_face_has_the_file_name_of_its_picture()
    {
        var faces = Path.Combine(RobotRescue.Core.Tests.Translations.RepoPaths.Root, "game", "assets", "characters", "bolt", "faces");

        Assert.All(Enum.GetValues<BoltFace>(), face => Assert.True(File.Exists(Path.Combine(faces, BoltFaces.FileName(face) + ".png")), face.ToString()));
    }
}
