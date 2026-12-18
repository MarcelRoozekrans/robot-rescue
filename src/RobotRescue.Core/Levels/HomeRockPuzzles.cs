using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Levels;

/// <summary>The puzzles of Home Rock, in play order. The data files are in <c>Levels/HomeRock/</c>.</summary>
public static class HomeRockPuzzles
{
    public const string Folder = "Levels/HomeRock/";

    /// <summary>The data files, in play order (their names start with the puzzle number).</summary>
    public static IReadOnlyList<LevelSource> Files => EmbeddedLevels.Read(Folder);

    /// <summary>Every puzzle of Home Rock. Throws a <see cref="FormatException"/> naming the file that does not parse.</summary>
    public static IReadOnlyList<NamedPuzzle> All { get; } = [.. EmbeddedLevels.Read(Folder).Select(f => LevelLoader.Parse(f.Json, f.FileName))];
}
