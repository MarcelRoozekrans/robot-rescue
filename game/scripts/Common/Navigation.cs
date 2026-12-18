using System.Linq;
using Godot;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Story;

namespace RobotRescue;

/// <summary>Moves between the main screens.</summary>
public static class Navigation
{
    public const string StationScene = "res://scenes/Station/StationScreen.tscn";
    public const string PuzzleScene = "res://scenes/Puzzle/PuzzleScreen.tscn";
    public const string MapScene = "res://scenes/Map/MapScreen.tscn";

    public static bool HasStation => ResourceLoader.Exists(StationScene);

    /// <summary>Back to the station. Until the station screen exists, the puzzle screen starts the next puzzle again.</summary>
    public static void ReturnToStation(SceneTree tree) =>
        tree.ChangeSceneToFile(HasStation ? StationScene : PuzzleScene);

    /// <summary>The map of Home Rock, where the player picks the next rescue.</summary>
    public static void OpenMap(SceneTree tree) => tree.ChangeSceneToFile(MapScene);

    /// <summary>
    /// Starts a place from the map: the picture of the place, then one tap starts its first puzzle. Only the
    /// next place can start; any other does nothing.
    /// </summary>
    public static void StartPlace(SceneTree tree, PlaceState place)
    {
        if (!place.CanStart)
        {
            return;
        }
        StoryScreen.Play(tree, [Art.PlacePath(place.Key)], skippable: false, t => t.ChangeSceneToFile(PuzzleScene));
    }

    /// <summary>The three opening pictures, then the station. Seeing or skipping them is saved.</summary>
    public static void ShowOpening(SceneTree tree) =>
        StoryScreen.Play(tree, [.. HomeRockStory.Opening.Select(Art.StoryPath)], skippable: true, t =>
        {
            GameSession.MarkOpeningSeen();
            ReturnToStation(t);
        });
}
