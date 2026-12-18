using RobotRescue.Core.Levels;

namespace RobotRescue.Core.Tests.Levels;

public class HomeRockMapTests
{
    private static IReadOnlyList<PlaceState> Map(params string[] rescued) => HomeRockProgress.Places(HomeRockPuzzles.All, rescued);

    [Fact]
    public void The_map_has_the_five_places_in_order_with_their_robot_and_first_puzzle()
    {
        var map = Map();

        Assert.Equal(["crash-crater", "cargo-field", "gate-caves", "boulder-ridge", "fog-hollow"], map.Select(p => p.Key));
        Assert.Equal(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"], map.Select(p => p.RobotKey));
        Assert.Equal([0, 2, 4, 6, 8], map.Select(p => p.FirstPuzzle));
    }

    [Fact]
    public void With_no_robot_rescued_only_the_first_place_can_start_and_fog_covers_all_five()
    {
        var map = Map();

        Assert.Equal([PlaceStatus.Next, PlaceStatus.Later, PlaceStatus.Later, PlaceStatus.Later, PlaceStatus.Later], map.Select(p => p.Status));
        Assert.Equal([true, false, false, false, false], map.Select(p => p.CanStart));
        Assert.All(map, p => Assert.True(p.Foggy));
    }

    [Fact]
    public void A_rescued_place_loses_its_fog_and_the_next_place_can_start()
    {
        var map = Map("robot-1", "robot-2");

        Assert.Equal([PlaceStatus.Rescued, PlaceStatus.Rescued, PlaceStatus.Next, PlaceStatus.Later, PlaceStatus.Later], map.Select(p => p.Status));
        Assert.Equal([false, false, true, true, true], map.Select(p => p.Foggy));
        Assert.Single(map, p => p.CanStart);
    }

    [Fact]
    public void After_the_fifth_rescue_no_fog_is_left_and_nothing_can_start()
    {
        var map = Map("robot-1", "robot-2", "robot-3", "robot-4", "robot-5");

        Assert.All(map, p => Assert.Equal(PlaceStatus.Rescued, p.Status));
        Assert.DoesNotContain(map, p => p.Foggy || p.CanStart);
    }

    [Fact]
    public void The_place_that_can_start_is_the_one_whose_first_puzzle_comes_next()
    {
        string[] robots = ["robot-1", "robot-2", "robot-3", "robot-4"];
        for (var n = 0; n <= robots.Length; n++)
        {
            var rescued = robots.Take(n).ToArray();

            Assert.Equal(
                HomeRockProgress.NextPuzzleIndex(HomeRockPuzzles.All, rescued),
                Map(rescued).Single(p => p.CanStart).FirstPuzzle);
        }
    }
}
