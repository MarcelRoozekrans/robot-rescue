using Godot;
using RobotRescue.Core.Saving;
using RobotRescue.Core.Station;

namespace RobotRescue;

/// <summary>
/// The game's progress for the running app: the station, loaded from the save file in the user
/// data folder on first use and saved after every change. The rules and the save format live in
/// RobotRescue.Core; this class only decides where the file is.
/// </summary>
public static class GameSession
{
    private static SaveStore? _store;
    private static HomeStation? _station;
    private static string? _newRoom;

    public static HomeStation Station => _station ??= Load();

    /// <summary>A robot was rescued: the station opens its next room and the progress is saved.</summary>
    public static RescueResult Rescue(string robotKey)
    {
        var result = Station.Rescue(robotKey);
        if (result.Outcome == RescueOutcome.RoomOpened)
        {
            _newRoom = result.RoomKey;
            Store.Save(Station);
        }
        return result;
    }

    /// <summary>
    /// The room that opened since the station screen last asked, so the screen can show the opening
    /// moment once. Null when none. Not saved: after a restart the room just shows as open.
    /// </summary>
    public static string? TakeNewlyOpenedRoom()
    {
        var room = _newRoom;
        _newRoom = null;
        return room;
    }

    /// <summary>The celebration for the fifth robot was shown. It is saved, so it never plays again.</summary>
    public static void MarkCelebrated()
    {
        Station.MarkCelebrated();
        Store.Save(Station);
    }

    /// <summary>The opening was seen or skipped. It is saved, so it does not show again on start.</summary>
    public static void MarkOpeningSeen()
    {
        if (!Station.OpeningSeen)
        {
            Station.MarkOpeningSeen();
            Store.Save(Station);
        }
    }

    /// <summary>Switches sound on or off. It is saved, so it stays that way after a restart.</summary>
    public static void SetSound(bool on)
    {
        Station.SetSound(on);
        Store.Save(Station);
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
