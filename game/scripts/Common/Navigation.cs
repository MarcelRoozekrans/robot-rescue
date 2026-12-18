using Godot;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Story;

namespace RobotRescue;

/// <summary>Moves between the main screens.</summary>
public static class Navigation
{
    public const string StationScene = "res://scenes/Station/StationScreen.tscn";
    public const string PuzzleScene = "res://scenes/Puzzle/PuzzleScreen.tscn";

    public static bool HasStation => ResourceLoader.Exists(StationScene);

    /// <summary>Back to the station. Until the station screen exists, the puzzle screen starts the next puzzle again.</summary>
    public static void ReturnToStation(SceneTree tree) =>
        tree.ChangeSceneToFile(HasStation ? StationScene : PuzzleScene);

    /// <summary>
    /// Starts the next rescue. The next puzzle is always the first of a pair, so the picture of its place
    /// shows first and one tap starts the puzzle.
    /// </summary>
    public static void StartRescue(SceneTree tree)
    {
        var puzzles = HomeRockPuzzles.All;
        var next = HomeRockProgress.NextPuzzleIndex(puzzles, GameSession.Station.RescuedRobots);
        if (next >= 0 && HomeRockStory.StartsPair(puzzles, next))
        {
            StoryScreen.Play(tree, [HomeRockStory.PlaceOf(puzzles, next)], skippable: false,
                t => t.ChangeSceneToFile(PuzzleScene));
            return;
        }
        tree.ChangeSceneToFile(PuzzleScene);
    }

    /// <summary>The three opening pictures, then the station. Seeing or skipping them is saved.</summary>
    public static void ShowOpening(SceneTree tree) =>
        StoryScreen.Play(tree, HomeRockStory.Opening, skippable: true, t =>
        {
            GameSession.MarkOpeningSeen();
            ReturnToStation(t);
        });
}
