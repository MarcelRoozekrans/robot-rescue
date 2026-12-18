using Godot;
using RobotRescue.Core.Sounds;

namespace RobotRescue;

/// <summary>
/// Plays the game's sounds. Each sound is loaded by name from assets/sounds (push, door, rescue), as .ogg,
/// .wav or .mp3, so a placeholder can be replaced by dropping in a new file. Nothing plays while the
/// player has switched sound off on the station.
/// </summary>
public static class Sounds
{
    private static readonly string[] Extensions = ["ogg", "wav", "mp3"];

    /// <summary>Plays one sound once. It keeps playing when the scene changes, so a rescue is heard to the end.</summary>
    public static void Play(SceneTree tree, GameSound sound)
    {
        if (!GameSession.Station.SoundOn || Load(sound) is not { } stream)
        {
            return;
        }

        var player = new AudioStreamPlayer { Stream = stream };
        player.Finished += player.QueueFree;
        tree.Root.AddChild(player);
        player.Play();
    }

    private static AudioStream? Load(GameSound sound)
    {
        var name = MoveSounds.FileName(sound);
        foreach (var extension in Extensions)
        {
            var path = $"res://assets/sounds/{name}.{extension}";
            if (ResourceLoader.Exists(path))
            {
                return GD.Load<AudioStream>(path);
            }
        }
        GD.PushWarning($"No sound file for {name} in assets/sounds.");
        return null;
    }
}
