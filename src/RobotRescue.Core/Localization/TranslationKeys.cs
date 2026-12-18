namespace RobotRescue.Core.Localization;

/// <summary>The translation keys for things the station names: its rooms and its robots.</summary>
public static class TranslationKeys
{
    public static string Room(string roomKey) => "room." + roomKey;

    public static string Robot(string robotKey) => "robot." + robotKey;
}
