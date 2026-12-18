using Godot;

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

    public static void StartRescue(SceneTree tree) => tree.ChangeSceneToFile(PuzzleScene);
}
