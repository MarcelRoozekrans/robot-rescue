using System.Reflection;

namespace RobotRescue.Core.Levels;

/// <summary>A puzzle data file as it was embedded in the core assembly.</summary>
public sealed record LevelSource(string FileName, string Json);

/// <summary>Reads the puzzle data files that are embedded in the core assembly.</summary>
public static class EmbeddedLevels
{
    /// <summary>All files of one folder, such as <c>Levels/HomeRock/</c>, in file name order.</summary>
    public static IReadOnlyList<LevelSource> Read(string folder)
    {
        var assembly = typeof(EmbeddedLevels).Assembly;
        var sources = new List<LevelSource>();
        foreach (var resource in assembly.GetManifestResourceNames()
                     .Where(n => n.StartsWith(folder, StringComparison.Ordinal) && n.EndsWith(".json", StringComparison.Ordinal))
                     .OrderBy(n => n, StringComparer.Ordinal))
        {
            using var stream = assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"Embedded resource {resource} could not be opened.");
            using var reader = new StreamReader(stream);
            sources.Add(new LevelSource(resource[folder.Length..], reader.ReadToEnd()));
        }
        return sources;
    }
}
