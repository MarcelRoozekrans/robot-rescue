namespace RobotRescue.Core.Localization;

/// <summary>The languages the game ships in, and how one is chosen.</summary>
public static class Languages
{
    public const string Default = "en";

    public static IReadOnlyList<string> Supported { get; } = ["en", "nl"];

    /// <summary>
    /// The language to show: the one the player chose if it is still supported, otherwise the
    /// device language when supported, otherwise English.
    /// </summary>
    /// <param name="saved">The language the player chose earlier, or null.</param>
    /// <param name="device">The device locale such as <c>nl_NL</c> or <c>en-GB</c>, or null.</param>
    public static string Resolve(string? saved, string? device) =>
        Match(saved) ?? Match(device) ?? Default;

    /// <summary>The language the language button switches to.</summary>
    public static string Next(string current)
    {
        var i = Supported.ToList().IndexOf(Match(current) ?? Default);
        return Supported[(i + 1) % Supported.Count];
    }

    private static string? Match(string? locale)
    {
        if (string.IsNullOrWhiteSpace(locale))
        {
            return null;
        }
        var language = locale.Split('_', '-')[0].ToLowerInvariant();
        return Supported.Contains(language) ? language : null;
    }
}
