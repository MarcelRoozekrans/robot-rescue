namespace RobotRescue.Core.Localization;

/// <summary>The translation keys for things the game names: the station's rooms, the robots and the places.</summary>
public static class TranslationKeys
{
    public static string Room(string roomKey) => "room." + roomKey;

    public static string Robot(string robotKey) => "robot." + robotKey;

    public static string Place(string placeKey) => "place." + placeKey;
}
