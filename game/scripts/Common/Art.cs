using System.Collections.Generic;
using Godot;

namespace RobotRescue;

/// <summary>The placeholder art under game/assets, loaded once. Logged in art/style-pack/assets.md.</summary>
public static class Art
{
    private static readonly Dictionary<string, Texture2D> Cache = [];

    /// <summary>A puzzle piece seen from above, by its file name in assets/tiles, such as floor, door-open or lamp-lit.</summary>
    public static Texture2D Tile(string name) => Get("tiles/" + name);

    public static Texture2D Goal => Get("tiles/goal");

    public static Texture2D SparkShard => Get("effects/spark-shard");

    /// <summary>The crystal of the Spark shard on its own, cut out of the shard image without its glow.</summary>
    public static Texture2D SparkCrystal => Get("effects/spark-shard-crystal");

    public static Texture2D Room(string roomKey) => Get("rooms/" + roomKey);

    /// <summary>One cut-out part of a robot, by the robot's art name and the part's number on its sheet.</summary>
    public static Texture2D Part(string artName, int number) => Get($"characters/{artName}/{artName}-part-{number:00}");

    /// <summary>One of Bolt's faces, drawn on his empty face screen.</summary>
    public static Texture2D BoltFace(Core.Faces.BoltFace face) => Get("characters/bolt/faces/" + Core.Faces.BoltFaces.FileName(face));

    /// <summary>
    /// The art of a robot: Bolt, or one of the five Home Rock robots by their key. Fog Hollow has two stuck
    /// robots: the first is robot 5 itself, the second its friend Glim.
    /// </summary>
    public static string RobotArtName(string robotKey, int robotIndex = 0) => robotKey switch
    {
        "robot-1" => "blink",
        "robot-2" => "stack",
        "robot-3" => "pip",
        "robot-4" => "hook",
        "robot-5" => robotIndex == 0 ? "hum" : "glim",
        _ => "bolt",
    };

    /// <summary>An opening picture of the story, by name, in assets/story.</summary>
    public static string StoryPath(string name) => $"res://assets/story/{name}.png";

    /// <summary>The picture of a Home Rock place, by place key, in assets/places.</summary>
    public static string PlacePath(string placeKey) => $"res://assets/places/{placeKey}.png";

    public const string MapPath = "res://assets/places/map-home-rock.png";

    /// <summary>The picture at this path, or null while it is not in the game yet.</summary>
    public static Texture2D? Optional(string path) =>
        ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;

    private static Texture2D Get(string path)
    {
        if (!Cache.TryGetValue(path, out var texture))
        {
            texture = GD.Load<Texture2D>($"res://assets/{path}.png");
            Cache[path] = texture;
        }
        return texture;
    }
}
