using RobotRescue.Core.Station;

namespace RobotRescue.Core.Saving;

public enum LoadStatus
{
    /// <summary>There was no save. A new game starts.</summary>
    NewGame,

    /// <summary>The save was read.</summary>
    Loaded,

    /// <summary>The save could not be read or is not valid. A new game starts.</summary>
    Broken,

    /// <summary>The save is from another version of the format. A new game starts.</summary>
    UnsupportedVersion,
}

/// <param name="Station">The loaded station, or a new one when nothing could be loaded.</param>
/// <param name="Status">What happened.</param>
public sealed record LoadResult(HomeStation Station, LoadStatus Status);
