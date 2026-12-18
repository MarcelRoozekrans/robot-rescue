using Godot;
using RobotRescue.Core.Localization;

namespace RobotRescue;

/// <summary>
/// Chooses and switches the language. Which language to pick is decided in RobotRescue.Core
/// (<see cref="Languages"/>); this class only reads the device language and keeps the choice in
/// a settings file. Godot re-translates every Control when the locale changes.
/// </summary>
public static class Localization
{
    private const string Section = "settings";
    private const string Key = "language";

    private static string SettingsPath => System.IO.Path.Combine(OS.GetUserDataDir(), "settings.cfg");

    public static string Current => Languages.Resolve(TranslationServer.GetLocale(), null);

    /// <summary>Picks the saved language, else the device language, else English.</summary>
    public static void Initialize()
    {
        var config = new ConfigFile();
        string? saved = null;
        if (config.Load(SettingsPath) == Error.Ok)
        {
            saved = config.GetValue(Section, Key, "").AsString();
        }
        TranslationServer.SetLocale(Languages.Resolve(saved, OS.GetLocale()));
    }

    /// <summary>Switches to the other language and remembers the choice.</summary>
    public static void Switch()
    {
        var next = Languages.Next(Current);
        TranslationServer.SetLocale(next);

        var config = new ConfigFile();
        config.Load(SettingsPath);   // keep other settings; a missing file is fine
        config.SetValue(Section, Key, next);
        config.Save(SettingsPath);
    }
}
