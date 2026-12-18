namespace RobotRescue.Core.Saving;

/// <summary>Where the save text is kept. The game uses a file in the user data folder; tests can use memory.</summary>
public interface ISaveStorage
{
    /// <summary>The save text, or null when there is no save.</summary>
    string? Read();

    /// <summary>Replaces the save. A crash while writing must not leave a half-written save.</summary>
    void Write(string text);

    /// <summary>Keeps the current save, which cannot be used, out of the way so a new game does not overwrite it.</summary>
    void SetAsideUnusable();
}
