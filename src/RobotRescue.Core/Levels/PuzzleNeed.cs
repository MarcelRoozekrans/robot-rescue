namespace RobotRescue.Core.Levels;

/// <summary>Something a puzzle cannot be solved without. A level file lists them under <c>needs</c>.</summary>
public enum PuzzleNeed
{
    /// <summary>Moving a crate, normal or heavy.</summary>
    Push,

    /// <summary>Walking through an open door.</summary>
    Door,

    /// <summary>Moving a heavy crate.</summary>
    Heavy,

    /// <summary>Lighting a lamp plate.</summary>
    Lamp,
}
