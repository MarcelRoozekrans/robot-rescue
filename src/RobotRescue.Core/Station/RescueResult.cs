namespace RobotRescue.Core.Station;

public enum RescueOutcome
{
    /// <summary>The robot is new and opened the next room.</summary>
    RoomOpened,

    /// <summary>The robot was rescued before. Nothing changed.</summary>
    AlreadyRescued,

    /// <summary>All five rooms are open already. Nothing changed.</summary>
    StationFull,
}

/// <param name="Outcome">What the rescue did.</param>
/// <param name="RoomKey">The key of the room that opened, or null when none did.</param>
/// <param name="CompletedHomeRock">True only on the rescue that opened the fifth room.</param>
public readonly record struct RescueResult(RescueOutcome Outcome, string? RoomKey, bool CompletedHomeRock);
