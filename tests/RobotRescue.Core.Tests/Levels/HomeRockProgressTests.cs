using RobotRescue.Core.Levels;

namespace RobotRescue.Core.Tests.Levels;

public class HomeRockProgressTests
{
    private static IReadOnlyList<RobotRescue.Core.Puzzles.NamedPuzzle> Puzzles => HomeRockPuzzles.All;

    [Fact]
    public void A_new_game_starts_at_the_first_puzzle()
    {
        Assert.Equal(0, HomeRockProgress.NextPuzzleIndex(Puzzles, []));
    }

    [Fact]
    public void Once_a_robot_is_rescued_the_next_puzzle_is_the_first_of_the_next_robot()
    {
        // every robot takes a pair: robot-1 puzzles 1 and 2, robot-2 puzzles 3 and 4, and so on
        Assert.Equal(2, HomeRockProgress.NextPuzzleIndex(Puzzles, ["robot-1"]));
        Assert.Equal(4, HomeRockProgress.NextPuzzleIndex(Puzzles, ["robot-1", "robot-2"]));
        Assert.Equal(8, HomeRockProgress.NextPuzzleIndex(Puzzles, ["robot-1", "robot-2", "robot-3", "robot-4"]));
    }

    [Fact]
    public void After_all_five_robots_there_is_no_next_puzzle()
    {
        var all = new[] { "robot-1", "robot-2", "robot-3", "robot-4", "robot-5" };

        Assert.Equal(-1, HomeRockProgress.NextPuzzleIndex(Puzzles, all));
    }

    [Fact]
    public void Only_the_last_puzzle_of_a_robot_rescues_it()
    {
        var rescuing = Enumerable.Range(0, Puzzles.Count).Where(i => HomeRockProgress.RescuesRobot(Puzzles, i)).ToList();

        Assert.Equal([1, 3, 5, 7, 9], rescuing);   // the second puzzle of every pair
    }

    [Fact]
    public void Playing_every_puzzle_in_order_with_the_progress_rules_rescues_all_five_robots_in_order()
    {
        var station = new RobotRescue.Core.Station.HomeStation();

        for (var next = HomeRockProgress.NextPuzzleIndex(Puzzles, station.RescuedRobots);
             next >= 0;
             next = HomeRockProgress.NextPuzzleIndex(Puzzles, station.RescuedRobots))
        {
            for (var i = next; ; i++)
            {
                if (HomeRockProgress.RescuesRobot(Puzzles, i))
                {
                    station.Rescue(Puzzles[i].RobotKey);
                    break;
                }
            }
        }

        Assert.True(station.IsComplete);
        Assert.Equal(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"], station.RescuedRobots);
    }

    [Fact]
    public void Each_new_element_has_an_instruction_on_the_puzzle_that_introduces_it()
    {
        var keys = Enumerable.Range(0, Puzzles.Count).Select(i => HomeRockProgress.InstructionKey(Puzzles, i)).ToList();

        Assert.Equal(
            [
                "puzzle.instruction_move",    // 1A first-walk
                null,                         // 1B first-rescue
                "puzzle.instruction_push",    // 2A first-push
                null,                         // 2B crate-maze
                "puzzle.instruction_door",    // 3A first-door
                null,                         // 3B door-maze
                "puzzle.instruction_heavy",   // 4A heavy-crate
                null,                         // 4B heavy-maze
                "puzzle.instruction_fog",     // 5A first-fog
                "puzzle.instruction_two",     // 5B two-robots-in-the-fog
            ],
            keys);
    }

    [Fact]
    public void A_save_from_the_eight_old_puzzles_continues_at_the_next_unsolved_pair()
    {
        // The old save format keeps only the rescued robots; the keys did not change.
        var loaded = RobotRescue.Core.Saving.SaveSerializer.Deserialize("""{"version":1,"rescuedRobots":["robot-1","robot-2","robot-3"]}""");

        Assert.Equal(RobotRescue.Core.Saving.LoadStatus.Loaded, loaded.Status);
        Assert.Equal(3, loaded.Station.OpenRoomCount);
        Assert.Equal(6, HomeRockProgress.NextPuzzleIndex(Puzzles, loaded.Station.RescuedRobots));   // 4A
    }
}
