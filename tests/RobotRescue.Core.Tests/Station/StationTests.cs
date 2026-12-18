using RobotRescue.Core.Station;

namespace RobotRescue.Core.Tests.Station;

public class StationTests
{
    private static readonly string[] RoomKeys =
        ["landing-pad", "charging-bay", "crew-quarters", "lookout-tower", "repair-bay"];

    [Fact]
    public void The_five_rooms_have_a_fixed_order_and_keys_for_translations()
    {
        Assert.Equal(RoomKeys, StationRooms.Order);
    }

    [Fact]
    public void A_new_station_has_five_closed_rooms_and_no_robots()
    {
        var station = new HomeStation();

        Assert.Equal(5, station.Rooms.Count);
        Assert.Equal(RoomKeys, station.Rooms.Select(r => r.Key));
        Assert.All(station.Rooms, r =>
        {
            Assert.False(r.IsOpen);
            Assert.Null(r.RobotKey);
        });
        Assert.Equal(0, station.OpenRoomCount);
        Assert.False(station.IsComplete);
        Assert.Empty(station.RescuedRobots);
    }

    [Fact]
    public void A_rescued_robot_opens_the_first_closed_room_and_lives_in_it()
    {
        var station = new HomeStation();

        var result = station.Rescue("robot-1");

        Assert.Equal(RescueOutcome.RoomOpened, result.Outcome);
        Assert.Equal("landing-pad", result.RoomKey);
        Assert.True(station.Rooms[0].IsOpen);
        Assert.Equal("robot-1", station.Rooms[0].RobotKey);
        Assert.Equal(1, station.OpenRoomCount);
        Assert.False(station.Rooms[1].IsOpen);
    }

    [Fact]
    public void Each_next_robot_opens_the_next_room_in_order()
    {
        var station = new HomeStation();

        var opened = Enumerable.Range(1, 5).Select(i => station.Rescue($"robot-{i}").RoomKey).ToList();

        Assert.Equal(RoomKeys, opened);
    }

    [Fact]
    public void The_order_is_the_same_in_every_game()
    {
        var first = new HomeStation();
        var second = new HomeStation();

        foreach (var robot in new[] { "robot-1", "robot-2", "robot-3" })
        {
            first.Rescue(robot);
            second.Rescue(robot);
        }

        Assert.Equal(first.Rooms, second.Rooms);
    }

    [Fact]
    public void Rooms_open_in_the_order_robots_are_rescued_not_by_robot_name()
    {
        var station = new HomeStation();

        station.Rescue("robot-3");

        Assert.Equal("robot-3", station.Rooms[0].RobotKey);
    }

    [Fact]
    public void The_fifth_robot_completes_Home_Rock_exactly_once()
    {
        var station = new HomeStation();
        var results = Enumerable.Range(1, 5).Select(i => station.Rescue($"robot-{i}")).ToList();

        Assert.All(results.Take(4), r => Assert.False(r.CompletedHomeRock));
        Assert.True(results[4].CompletedHomeRock);
        Assert.True(station.IsComplete);
        Assert.Equal(5, station.OpenRoomCount);
        Assert.Equal(5, station.Rooms.Select(r => r.RobotKey).Distinct().Count());
    }

    [Fact]
    public void Rescuing_a_robot_again_changes_nothing()
    {
        var station = new HomeStation();
        station.Rescue("robot-1");

        var again = station.Rescue("robot-1");

        Assert.Equal(RescueOutcome.AlreadyRescued, again.Outcome);
        Assert.Null(again.RoomKey);
        Assert.False(again.CompletedHomeRock);
        Assert.Equal(1, station.OpenRoomCount);
    }

    [Fact]
    public void A_sixth_robot_has_no_room_and_does_not_complete_Home_Rock_again()
    {
        var station = new HomeStation();
        for (var i = 1; i <= 5; i++)
        {
            station.Rescue($"robot-{i}");
        }

        var extra = station.Rescue("robot-6");

        Assert.Equal(RescueOutcome.StationFull, extra.Outcome);
        Assert.False(extra.CompletedHomeRock);
        Assert.Equal(5, station.OpenRoomCount);
        Assert.DoesNotContain("robot-6", station.RescuedRobots);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void A_robot_needs_a_key(string key)
    {
        Assert.Throws<ArgumentException>(() => new HomeStation().Rescue(key));
    }

    [Fact]
    public void A_station_can_be_restored_from_the_rescued_robots_in_order()
    {
        var original = new HomeStation();
        original.Rescue("robot-1");
        original.Rescue("robot-2");

        var restored = HomeStation.Restore(original.RescuedRobots);

        Assert.Equal(original.Rooms, restored.Rooms);
        Assert.Equal(2, restored.OpenRoomCount);
        Assert.False(restored.IsComplete);
    }

    [Fact]
    public void Restoring_five_robots_gives_a_complete_station_without_reporting_completion_again()
    {
        var restored = HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"]);

        Assert.True(restored.IsComplete);
        Assert.Equal(RescueOutcome.StationFull, restored.Rescue("robot-6").Outcome);
    }

    [Fact]
    public void Restoring_nothing_gives_a_new_station()
    {
        Assert.Equal(0, HomeStation.Restore([]).OpenRoomCount);
    }

    [Fact]
    public void Restoring_duplicates_or_too_many_robots_is_refused()
    {
        Assert.Throws<ArgumentException>(() => HomeStation.Restore(["robot-1", "robot-1"]));
        Assert.Throws<ArgumentException>(() =>
            HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5", "robot-6"]));
        Assert.Throws<ArgumentException>(() => HomeStation.Restore(["robot-1", " "]));
    }

    [Fact]
    public void The_list_of_rescued_robots_cannot_be_changed_from_outside()
    {
        var station = new HomeStation();
        station.Rescue("robot-1");

        var list = (IList<string>)station.RescuedRobots;

        Assert.True(list.IsReadOnly);
    }

    [Fact]
    public void The_celebration_is_pending_only_once_all_five_robots_are_rescued()
    {
        var station = new HomeStation();
        for (var i = 1; i <= 4; i++)
        {
            station.Rescue($"robot-{i}");
            Assert.False(station.CelebrationPending);
        }

        station.Rescue("robot-5");

        Assert.True(station.CelebrationPending);
    }

    [Fact]
    public void Marking_the_celebration_as_shown_clears_it_for_good()
    {
        var station = HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"]);

        station.MarkCelebrated();

        Assert.False(station.CelebrationPending);
        Assert.True(station.CelebrationShown);
    }

    [Fact]
    public void Marking_the_celebration_before_the_station_is_complete_does_nothing()
    {
        var station = new HomeStation();
        station.Rescue("robot-1");

        station.MarkCelebrated();
        for (var i = 2; i <= 5; i++)
        {
            station.Rescue($"robot-{i}");
        }

        Assert.False(station.CelebrationShown);
        Assert.True(station.CelebrationPending);
    }

    [Fact]
    public void A_station_restored_as_already_celebrated_does_not_celebrate_again()
    {
        var station = HomeStation.Restore(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"], celebrationShown: true);

        Assert.False(station.CelebrationPending);
        Assert.True(station.IsComplete);
    }
}
