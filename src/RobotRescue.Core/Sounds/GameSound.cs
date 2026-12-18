using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Sounds;

/// <summary>The three sounds of the game. The game loads each from a file named after <see cref="MoveSounds.FileName"/>.</summary>
public enum GameSound
{
    Push,
    Door,
    Rescue,
}

/// <summary>Which sounds a move makes. Decided from the move result of the rules only.</summary>
public static class MoveSounds
{
    /// <summary>
    /// The sounds of one move, each at most once: a push, a door that opened, a rescue. A blocked move,
    /// and a plain step, make none.
    /// </summary>
    public static IReadOnlyList<GameSound> For(MoveResult result)
    {
        if (result.Outcome == MoveOutcome.Blocked)
        {
            return [];
        }

        var sounds = new List<GameSound>(3);
        if (result.Outcome == MoveOutcome.Pushed)
        {
            sounds.Add(GameSound.Push);
        }
        if (result.OpenedDoor)
        {
            sounds.Add(GameSound.Door);
        }
        if (result.RescuedRobot)
        {
            sounds.Add(GameSound.Rescue);
        }
        return sounds;
    }

    /// <summary>The file name of a sound without its extension: push, door or rescue.</summary>
    public static string FileName(GameSound sound) => sound.ToString().ToLowerInvariant();
}
