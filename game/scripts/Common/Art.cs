using System.Collections.Generic;
using Godot;

namespace RobotRescue;

/// <summary>The placeholder art under game/assets, loaded once. Logged in art/style-pack/assets.md.</summary>
public static class Art
{
    private static readonly Dictionary<string, Texture2D> Cache = [];

    public static Texture2D Crate => Get("props/crate");

    public static Texture2D HeavyCrate => Get("props/heavy-crate");

    public static Texture2D Wall => Get("tiles/wall");

    public static Texture2D Goal => Get("tiles/goal");

    public static Texture2D SparkShard => Get("effects/spark-shard");

    /// <summary>The crystal of the Spark shard on its own, cut out of the shard image without its glow.</summary>
    public static Texture2D SparkCrystal => Get("effects/spark-shard-crystal");

    public static Texture2D Room(string roomKey) => Get("rooms/" + roomKey);

    public static Texture2D Parts(string robotKey) => Get("characters/" + PartsName(robotKey) + "-parts");

    /// <summary>The parts sheet of a robot: Bolt, or one of the five Home Rock robots by their key.</summary>
    public static string PartsName(string robotKey) => robotKey switch
    {
        "robot-1" => "sparky",
        "robot-2" => "whirr",
        "robot-3" => "bumble",
        "robot-4" => "zip",
        "robot-5" => "clank",
        _ => "bolt",
    };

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
