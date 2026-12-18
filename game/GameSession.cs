using Godot;
using RobotRescue.Core.Saving;
using RobotRescue.Core.Station;

namespace RobotRescue;

/// <summary>
/// The game's progress for the running app: the station, loaded from the save file in the user
/// data folder on first use and saved after every rescue. The rules and the save format live in
/// RobotRescue.Core; this class only decides where the file is.
/// </summary>
public static class GameSession
{
    private static SaveStore? _store;
    private static HomeStation? _station;

    public static HomeStation Station => _station ??= Load();

    /// <summary>A robot was rescued: the station opens its next room and the progress is saved.</summary>
    public static RescueResult Rescue(string robotKey)
    {
        var result = Station.Rescue(robotKey);
        if (result.Outcome == RescueOutcome.RoomOpened)
        {
            Store.Save(Station);
        }
        return result;
    }

    private static SaveStore Store =>
        _store ??= new SaveStore(new FileSaveStorage(System.IO.Path.Combine(OS.GetUserDataDir(), "save.json")));

    private static HomeStation Load()
    {
        var result = Store.Load();
        if (result.Status is LoadStatus.Broken or LoadStatus.UnsupportedVersion)
        {
            GD.PushWarning($"Save could not be used ({result.Status}); starting a new game. The old file is kept as save.json.broken.");
        }
        return result.Station;
    }
}
