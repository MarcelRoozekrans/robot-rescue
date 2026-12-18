using RobotRescue.Core.Saving;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Tests.Saving;

public class SaveSerializerTests
{
    private static HomeStation StationWith(params string[] robots) => HomeStation.Restore(robots);

    [Fact]
    public void A_saved_station_comes_back_with_the_same_rooms_and_robots()
    {
        var original = StationWith("robot-1", "robot-2", "robot-3");

        var loaded = SaveSerializer.Deserialize(SaveSerializer.Serialize(original));

        Assert.Equal(LoadStatus.Loaded, loaded.Status);
        Assert.Equal(original.Rooms, loaded.Station.Rooms);
        Assert.Equal(original.RescuedRobots, loaded.Station.RescuedRobots);
    }

    [Fact]
    public void A_complete_station_round_trips()
    {
        var original = StationWith("robot-1", "robot-2", "robot-3", "robot-4", "robot-5");

        var loaded = SaveSerializer.Deserialize(SaveSerializer.Serialize(original));

        Assert.True(loaded.Station.IsComplete);
        Assert.Equal(original.Rooms, loaded.Station.Rooms);
    }

    [Fact]
    public void The_save_format_is_versioned_and_stable()
    {
        var json = SaveSerializer.Serialize(StationWith("robot-1", "robot-2"));

        Assert.Equal("""{"version":1,"rescuedRobots":["robot-1","robot-2"],"celebrated":false,"openingSeen":false,"soundOn":true}""", json);
        Assert.Equal(1, SaveSerializer.CurrentVersion);
    }

    [Fact]
    public void No_save_starts_a_new_game()
    {
        var loaded = SaveSerializer.Deserialize(null);

        Assert.Equal(LoadStatus.NewGame, loaded.Status);
        Assert.Equal(0, loaded.Station.OpenRoomCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not json")]
    [InlineData("""{"version":1,"rescuedRobots":["robot-1""")]                          // cut off
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("""{"rescuedRobots":["robot-1"]}""")]                                   // no version
    [InlineData("""{"version":"one","rescuedRobots":[]}""")]                            // wrong type
    [InlineData("""{"version":1}""")]                                                   // no robots
    [InlineData("""{"version":1,"rescuedRobots":null}""")]
    [InlineData("""{"version":1,"rescuedRobots":["robot-1","robot-1"]}""")]             // duplicate
    [InlineData("""{"version":1,"rescuedRobots":["robot-1"," "]}""")]                   // blank key
    [InlineData("""{"version":1,"rescuedRobots":["1","2","3","4","5","6"]}""")]         // too many
    [InlineData("""{"version":1,"rescuedRobots":[1,2]}""")]                             // numbers
    public void A_broken_save_starts_a_new_game_instead_of_crashing(string json)
    {
        var loaded = SaveSerializer.Deserialize(json);

        Assert.Equal(LoadStatus.Broken, loaded.Status);
        Assert.Equal(0, loaded.Station.OpenRoomCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(99)]
    public void A_save_of_another_version_starts_a_new_game_and_says_why(int version)
    {
        var loaded = SaveSerializer.Deserialize($$"""{"version":{{version}},"rescuedRobots":["robot-1"]}""");

        Assert.Equal(LoadStatus.UnsupportedVersion, loaded.Status);
        Assert.Equal(0, loaded.Station.OpenRoomCount);
    }

    [Fact]
    public void The_celebration_flag_is_saved_and_loaded()
    {
        var done = HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"]);
        done.MarkCelebrated();

        var loaded = SaveSerializer.Deserialize(SaveSerializer.Serialize(done));

        Assert.True(loaded.Station.CelebrationShown);
        Assert.False(loaded.Station.CelebrationPending);
    }

    [Fact]
    public void A_save_without_the_celebration_flag_loads_with_it_off()
    {
        var loaded = SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1","robot-2","robot-3","robot-4","robot-5"]}""");

        Assert.Equal(LoadStatus.Loaded, loaded.Status);
        Assert.True(loaded.Station.CelebrationPending);
    }

    [Fact]
    public void A_celebration_flag_that_is_not_true_or_false_makes_the_save_broken()
    {
        var loaded = SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1"],"celebrated":"yes"}""");

        Assert.Equal(LoadStatus.Broken, loaded.Status);
    }

    [Fact]
    public void Unknown_extra_fields_in_a_current_version_save_are_ignored()
    {
        var loaded = SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1"],"note":"hi"}""");

        Assert.Equal(LoadStatus.Loaded, loaded.Status);
        Assert.Equal(1, loaded.Station.OpenRoomCount);
    }

    [Fact]
    public void Whether_the_opening_was_seen_survives_a_save_and_load()
    {
        var station = StationWith("robot-1");
        station.MarkOpeningSeen();

        var loaded = SaveSerializer.Deserialize(SaveSerializer.Serialize(station));

        Assert.True(loaded.Station.OpeningSeen);
        Assert.False(SaveSerializer.Deserialize(SaveSerializer.Serialize(StationWith("robot-1"))).Station.OpeningSeen);
    }

    [Fact]
    public void A_save_without_the_opening_field_loads_with_the_opening_not_seen()
    {
        var loaded = SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1"],"celebrated":false}""");

        Assert.Equal(LoadStatus.Loaded, loaded.Status);
        Assert.False(loaded.Station.OpeningSeen);
        Assert.Single(loaded.Station.RescuedRobots);
    }

    [Fact]
    public void An_opening_field_that_is_not_true_or_false_is_a_broken_save()
    {
        Assert.Equal(LoadStatus.Broken, SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":[],"openingSeen":"yes"}""").Status);
    }

    [Fact]
    public void A_new_game_has_sound_on()
    {
        Assert.True(new HomeStation().SoundOn);
        Assert.True(SaveSerializer.Deserialize(null).Station.SoundOn);
    }

    [Fact]
    public void Sound_switched_off_stays_off_after_a_save_and_load()
    {
        var station = StationWith("robot-1");
        station.SetSound(false);

        var loaded = SaveSerializer.Deserialize(SaveSerializer.Serialize(station));

        Assert.False(loaded.Station.SoundOn);
        Assert.Equal(["robot-1"], loaded.Station.RescuedRobots);

        loaded.Station.SetSound(true);
        Assert.True(SaveSerializer.Deserialize(SaveSerializer.Serialize(loaded.Station)).Station.SoundOn);
    }

    [Fact]
    public void A_save_without_the_sound_field_loads_with_sound_on()
    {
        var loaded = SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1"],"celebrated":false,"openingSeen":true}""");

        Assert.Equal(LoadStatus.Loaded, loaded.Status);
        Assert.True(loaded.Station.SoundOn);
        Assert.True(loaded.Station.OpeningSeen);
    }

    [Fact]
    public void A_sound_field_that_is_not_true_or_false_is_a_broken_save()
    {
        Assert.Equal(LoadStatus.Broken, SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":[],"soundOn":1}""").Status);
    }
}
