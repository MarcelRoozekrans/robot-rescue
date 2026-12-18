using System.Text.Json;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Saving;

/// <summary>
/// The save format, version 1: <c>{"version":1,"rescuedRobots":["robot-1", ...],"celebrated":false}</c>. The "celebrated" field is optional.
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
            var celebrated = false;
            if (root.TryGetProperty("celebrated", out var flag))
            {
                if (flag.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                {
                    return Broken();
                }
                celebrated = flag.GetBoolean();
            }
            return new LoadResult(HomeStation.Restore(rescued, celebrated), LoadStatus.Loaded);
        }
        catch (Exception e) when (e is JsonException or ArgumentException)
        {
            return Broken();
        }
    }

    private static LoadResult Broken() => new(new HomeStation(), LoadStatus.Broken);
}
