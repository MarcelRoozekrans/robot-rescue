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
        // robot-1 takes puzzles 1 and 2, so the next puzzle is number 3, index 2
        Assert.Equal(2, HomeRockProgress.NextPuzzleIndex(Puzzles, ["robot-1"]));
        Assert.Equal(3, HomeRockProgress.NextPuzzleIndex(Puzzles, ["robot-1", "robot-2"]));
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

        Assert.Equal(5, rescuing.Count);
        Assert.Equal(Puzzles.Count - 1, rescuing[^1]);
        Assert.False(HomeRockProgress.RescuesRobot(Puzzles, 0));   // robot-1 still needs puzzle 2
        Assert.True(HomeRockProgress.RescuesRobot(Puzzles, 1));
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
                "puzzle.instruction_move",    // 1 first-steps
                "puzzle.instruction_push",    // 2 first-push
                null,                         // 3 past-the-junction
                "puzzle.instruction_door",    // 4 first-door
                null,                         // 5 around-the-corner
                "puzzle.instruction_heavy",   // 6 heavy-crate
                null,                         // 7 heavy-and-turns
                "puzzle.instruction_two",     // 8 two-robots
            ],
            keys);
    }
}
