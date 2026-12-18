using System.Text.Json;
using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Levels;

/// <summary>
/// Reads a puzzle from its JSON data file:
/// <c>{ "name": "...", "robot": "robot-1", "needs": ["push"], "rows": ["@$.R"] }</c>.
/// The rows use the text layout of <see cref="PuzzleDefinition.Parse"/>. <c>needs</c> is optional and lists
/// what the puzzle cannot be solved without: <c>push</c>, <c>door</c>, <c>heavy</c> or <c>lamp</c>.
/// </summary>
public static class LevelLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
    };

    /// <param name="json">The content of the file.</param>
    /// <param name="source">The file name, used in error messages.</param>
    /// <exception cref="FormatException">The file is not a valid puzzle.</exception>
    public static NamedPuzzle Parse(string json, string source)
    {
        LevelFile? file;
        try
        {
            file = JsonSerializer.Deserialize<LevelFile>(json, Options);
        }
        catch (JsonException e)
        {
            throw new FormatException($"{source}: {e.Message}", e);
        }

        if (file is null || string.IsNullOrWhiteSpace(file.Name))
        {
            throw new FormatException($"{source}: a puzzle needs a name.");
        }
        if (string.IsNullOrWhiteSpace(file.Robot))
        {
            throw new FormatException($"{source}: a puzzle needs a robot key.");
        }
        if (file.Rows is null || file.Rows.Length == 0)
        {
            throw new FormatException($"{source}: a puzzle needs rows.");
        }

        var needs = new List<PuzzleNeed>();
        foreach (var need in file.Needs ?? [])
        {
            var name = Enum.GetNames<PuzzleNeed>().FirstOrDefault(n => n.Equals(need, StringComparison.OrdinalIgnoreCase))
                ?? throw new FormatException($"{source}: unknown need '{need}'; use push, door, heavy or lamp.");
            needs.Add(Enum.Parse<PuzzleNeed>(name));
        }

        try
        {
            return new NamedPuzzle(file.Name, PuzzleDefinition.Parse(file.Rows), file.Robot) { Needs = needs };
        }
        catch (ArgumentException e)
        {
            throw new FormatException($"{source}: {e.Message}", e);
        }
    }

    private sealed record LevelFile(string? Name, string? Robot, string[]? Needs, string[]? Rows);
}
