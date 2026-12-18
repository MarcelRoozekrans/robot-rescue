namespace RobotRescue.Core.Levels;

public enum PlaceStatus
{
    /// <summary>Its robot is rescued. The place shows a rescued sign and the path is lit up to it.</summary>
    Rescued,

    /// <summary>The next place to play. The only one that can be started.</summary>
    Next,

    /// <summary>Further on. Dim, and tapping it does nothing.</summary>
    Later,
}

/// <param name="Key">The place, one of <see cref="Story.HomeRockStory.Places"/>.</param>
/// <param name="RobotKey">The robot stuck at this place.</param>
/// <param name="Status">Where the player is with this place.</param>
/// <param name="FirstPuzzle">The index of the first puzzle of the place's pair.</param>
public sealed record PlaceState(string Key, string RobotKey, PlaceStatus Status, int FirstPuzzle)
{
    /// <summary>Fog lies over every place whose robot is not rescued yet.</summary>
    public bool Foggy => Status != PlaceStatus.Rescued;

    public bool CanStart => Status == PlaceStatus.Next;
}
