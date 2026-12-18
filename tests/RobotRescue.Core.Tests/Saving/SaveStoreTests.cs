using RobotRescue.Core.Saving;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Tests.Saving;

public sealed class SaveStoreTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "robot-rescue-tests-" + Guid.NewGuid().ToString("N"));

    private string SavePath => Path.Combine(_dir, "save.json");

    private SaveStore Store() => new(new FileSaveStorage(SavePath));

    public void Dispose()
    {
        if (Directory.Exists(_dir))
        {
            Directory.Delete(_dir, true);
        }
    }

    [Fact]
    public void Without_a_save_file_the_game_starts_new()
    {
        var loaded = Store().Load();

        Assert.Equal(LoadStatus.NewGame, loaded.Status);
        Assert.Equal(0, loaded.Station.OpenRoomCount);
    }

    [Fact]
    public void Saved_progress_survives_a_restart()
    {
        var station = new HomeStation();
        station.Rescue("robot-1");
        station.Rescue("robot-2");
        Store().Save(station);

        var afterRestart = Store().Load();   // a new store over the same file, as after reopening the app

        Assert.Equal(LoadStatus.Loaded, afterRestart.Status);
        Assert.Equal(station.Rooms, afterRestart.Station.Rooms);
    }

    [Fact]
    public void Saving_creates_the_folder_and_leaves_no_temporary_file()
    {
        Store().Save(new HomeStation());

        Assert.True(File.Exists(SavePath));
        Assert.Equal([SavePath], Directory.GetFiles(_dir));
    }

    [Fact]
    public void Saving_again_replaces_the_previous_save()
    {
        var station = new HomeStation();
        Store().Save(station);
        station.Rescue("robot-1");
        Store().Save(station);

        Assert.Equal(1, Store().Load().Station.OpenRoomCount);
    }

    [Fact]
    public void A_broken_save_file_starts_a_new_game_and_is_kept_aside()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(SavePath, "{ this is not a save");

        var loaded = Store().Load();

        Assert.Equal(LoadStatus.Broken, loaded.Status);
        Assert.Equal(0, loaded.Station.OpenRoomCount);
        Assert.Equal("{ this is not a save", File.ReadAllText(SavePath + ".broken"));
        Assert.False(File.Exists(SavePath));
    }

    [Fact]
    public void A_save_from_a_newer_version_is_kept_aside_so_it_is_not_lost()
    {
        Directory.CreateDirectory(_dir);
        const string newer = """{"version":2,"rescuedRobots":["robot-1"],"extra":true}""";
        File.WriteAllText(SavePath, newer);

        var loaded = Store().Load();

        Assert.Equal(LoadStatus.UnsupportedVersion, loaded.Status);
        Assert.Equal(newer, File.ReadAllText(SavePath + ".broken"));
    }

    [Fact]
    public void After_a_broken_save_a_new_save_works_normally()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(SavePath, "garbage");
        var loaded = Store().Load();
        loaded.Station.Rescue("robot-1");

        Store().Save(loaded.Station);

        Assert.Equal(LoadStatus.Loaded, Store().Load().Status);
        Assert.Equal(1, Store().Load().Station.OpenRoomCount);
    }

    [Fact]
    public void An_unreadable_file_does_not_crash_the_load()
    {
        Directory.CreateDirectory(SavePath);   // a folder where the file should be

        var loaded = Store().Load();

        Assert.Equal(0, loaded.Station.OpenRoomCount);
        Assert.NotEqual(LoadStatus.Loaded, loaded.Status);
    }
}
