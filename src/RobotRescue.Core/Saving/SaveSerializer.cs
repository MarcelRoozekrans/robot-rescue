using System.Text.Json;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Saving;

/// <summary>
/// The save format, version 1:
/// <c>{"version":1,"rescuedRobots":["robot-1", ...],"celebrated":false,"openingSeen":false,"soundOn":true}</c>.
/// The "celebrated", "openingSeen" and "soundOn" fields are optional, so older saves still load; a missing
/// "soundOn" means sound is on.
/// The rescued robots in rescue order are enough to rebuild the station: the open rooms and the
/// robot in each follow from them. A missing, broken or other-version save never throws; it gives a new game.
/// </summary>
public static class SaveSerializer
{
    public const int CurrentVersion = 1;

    public static string Serialize(HomeStation station)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteNumber("version", CurrentVersion);
            writer.WriteStartArray("rescuedRobots");
            foreach (var robot in station.RescuedRobots)
            {
                writer.WriteStringValue(robot);
            }
            writer.WriteEndArray();
            writer.WriteBoolean("celebrated", station.CelebrationShown);
            writer.WriteBoolean("openingSeen", station.OpeningSeen);
            writer.WriteBoolean("soundOn", station.SoundOn);
            writer.WriteEndObject();
        }
        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <param name="json">The content of the save file, or null when there is none.</param>
    public static LoadResult Deserialize(string? json)
    {
        if (json is null)
        {
            return new LoadResult(new HomeStation(), LoadStatus.NewGame);
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("version", out var version)
                || version.ValueKind != JsonValueKind.Number
                || !version.TryGetInt32(out var versionNumber))
            {
                return Broken();
            }
            if (versionNumber != CurrentVersion)
            {
                return new LoadResult(new HomeStation(), LoadStatus.UnsupportedVersion);
            }
            if (!root.TryGetProperty("rescuedRobots", out var robots) || robots.ValueKind != JsonValueKind.Array)
            {
                return Broken();
            }

            var rescued = new List<string>();
            foreach (var robot in robots.EnumerateArray())
            {
                if (robot.ValueKind != JsonValueKind.String)
                {
                    return Broken();
                }
                rescued.Add(robot.GetString()!);
            }
            if (!TryReadFlag(root, "celebrated", false, out var celebrated)
                || !TryReadFlag(root, "openingSeen", false, out var openingSeen)
                || !TryReadFlag(root, "soundOn", true, out var soundOn))
            {
                return Broken();
            }
            return new LoadResult(HomeStation.Restore(rescued, celebrated, openingSeen, soundOn), LoadStatus.Loaded);
        }
        catch (Exception e) when (e is JsonException or ArgumentException)
        {
            return Broken();
        }
    }

    /// <summary>Reads an optional true or false field; <paramref name="missing"/> when it is not there. Fails on any other value.</summary>
    private static bool TryReadFlag(JsonElement root, string name, bool missing, out bool value)
    {
        value = missing;
        if (!root.TryGetProperty(name, out var flag))
        {
            return true;
        }
        if (flag.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            return false;
        }
        value = flag.GetBoolean();
        return true;
    }

    private static LoadResult Broken() => new(new HomeStation(), LoadStatus.Broken);
}
