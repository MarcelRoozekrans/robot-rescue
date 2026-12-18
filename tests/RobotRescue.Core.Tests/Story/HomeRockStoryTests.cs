using RobotRescue.Core.Levels;
using RobotRescue.Core.Story;

namespace RobotRescue.Core.Tests.Story;

public class HomeRockStoryTests
{
    private static IReadOnlyList<RobotRescue.Core.Puzzles.NamedPuzzle> Puzzles => HomeRockPuzzles.All;

    [Fact]
    public void The_opening_has_three_pictures_in_order()
    {
        Assert.Equal(["opening-1-spark", "opening-2-scatter", "opening-3-bolt"], HomeRockStory.Opening);
    }

    [Fact]
    public void Each_pair_starts_at_its_first_puzzle()
    {
        var starts = Enumerable.Range(0, Puzzles.Count).Where(i => HomeRockStory.StartsPair(Puzzles, i));

        Assert.Equal([0, 2, 4, 6, 8], starts);
    }

    [Fact]
    public void Both_puzzles_of_a_pair_are_at_the_place_of_that_pair()
    {
        var places = Enumerable.Range(0, Puzzles.Count).Select(i => HomeRockStory.PlaceOf(Puzzles, i));

        Assert.Equal(
            ["crash-crater", "crash-crater", "cargo-field", "cargo-field", "gate-caves", "gate-caves",
             "boulder-ridge", "boulder-ridge", "fog-hollow", "fog-hollow"],
            places);
    }

    [Fact]
    public void The_next_puzzle_after_any_rescue_starts_a_pair_so_its_place_picture_shows_first()
    {
        string[] robots = ["robot-1", "robot-2", "robot-3", "robot-4"];
        for (var rescued = 0; rescued <= robots.Length; rescued++)
        {
            var next = HomeRockProgress.NextPuzzleIndex(Puzzles, robots.Take(rescued));

            Assert.True(HomeRockStory.StartsPair(Puzzles, next));
            Assert.Equal(HomeRockStory.Places[rescued], HomeRockStory.PlaceOf(Puzzles, next));
        }
    }

    [Fact]
    public void The_story_pictures_in_art_have_the_names_the_game_loads()
    {
        var art = Path.Combine(RobotRescue.Core.Tests.Translations.RepoPaths.Root, "art");

        Assert.All(HomeRockStory.Opening, name => Assert.True(File.Exists(Path.Combine(art, "story", name + ".png")), name));
        Assert.All(HomeRockStory.Places, name => Assert.True(File.Exists(Path.Combine(art, "places", name + ".png")), name));
    }

    [Fact]
    public void The_game_has_every_opening_picture_every_place_picture_and_the_map()
    {
        var assets = Path.Combine(RobotRescue.Core.Tests.Translations.RepoPaths.Root, "game", "assets");

        Assert.All(HomeRockStory.Opening, name => Assert.True(File.Exists(Path.Combine(assets, "story", name + ".png")), name));
        Assert.All(HomeRockStory.Places, name => Assert.True(File.Exists(Path.Combine(assets, "places", name + ".png")), name));
        Assert.True(File.Exists(Path.Combine(assets, "places", "map-home-rock.png")));
    }
}
