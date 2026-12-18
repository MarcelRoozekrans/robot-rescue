namespace RobotRescue.Core.Tests.Translations;

internal static class RepoPaths
{
    /// <summary>The repository root: the folder above the one that holds RobotRescue.sln.</summary>
    public static string Root { get; } = FindRoot();

    public static string Game => Path.Combine(Root, "game");

    public static string Translations => Path.Combine(Game, "translations");

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "RobotRescue.sln")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("RobotRescue.sln was not found above " + AppContext.BaseDirectory);
    }
}
