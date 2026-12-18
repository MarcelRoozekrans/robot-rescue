using System.Linq;
using Godot;

namespace RobotRescue;

/// <summary>
/// Puts a robot together from the parts of its sheet in game/assets/characters: feet or wheel at the
/// bottom, then the body, then the head. Arms are left off for now. The part rectangles are in the
/// pixels of the 1024 pixel sheets and were measured by eye.
/// </summary>
public static class RobotArt
{
    private readonly record struct Part(Rect2 Source, Vector2 Target);

    // Bolt and Sparky share one sheet layout: treads, torso, head.
    private static readonly Part[] Treads =
    [
        new(new Rect2(235, 742, 240, 208), new Vector2(-110, 350)),
        new(new Rect2(552, 742, 240, 208), new Vector2(140, 350)),
        new(new Rect2(385, 112, 270, 280), new Vector2(0, 120)),
        new(new Rect2(75, 85, 265, 295), new Vector2(2, -105)),
    ];

    private static readonly Part[] Whirr =
    [
        new(new Rect2(735, 140, 180, 245), new Vector2(45, 340)),
        new(new Rect2(385, 112, 270, 280), new Vector2(0, 120)),
        new(new Rect2(75, 115, 265, 275), new Vector2(2, -95)),
    ];

    private static readonly Part[] Bumble =
    [
        new(new Rect2(262, 748, 190, 195), new Vector2(-15, 360)),
        new(new Rect2(575, 748, 190, 195), new Vector2(95, 360)),
        new(new Rect2(385, 110, 270, 295), new Vector2(0, 100)),
        new(new Rect2(75, 75, 265, 290), new Vector2(2, -130)),
    ];

    // Zip's legs are drawn squashed to 60 percent of their height so the figure is not too tall.
    private static readonly Part[] Zip =
    [
        new(new Rect2(285, 500, 190, 450), new Vector2(-30, 440)),
        new(new Rect2(570, 500, 190, 450), new Vector2(125, 440)),
        new(new Rect2(385, 105, 270, 410), new Vector2(0, 100)),
        new(new Rect2(75, 95, 260, 275), new Vector2(5, -125)),
    ];

    private static readonly Part[] Clank =
    [
        new(new Rect2(400, 672, 235, 275), new Vector2(30, 340)),
        new(new Rect2(380, 110, 290, 290), new Vector2(0, 110)),
        new(new Rect2(80, 115, 255, 270), new Vector2(17, -100)),
    ];

    private static Part[] Layout(string robotKey) => Art.PartsName(robotKey) switch
    {
        "whirr" => Whirr,
        "bumble" => Bumble,
        "zip" => Zip,
        "clank" => Clank,
        _ => Treads,
    };

    /// <summary>
    /// Draws the robot to fit a square of <paramref name="size"/> pixels centred on a point.
    /// <paramref name="stretch"/> squashes or stretches it up and down, for hops.
    /// Call from a draw method.
    /// </summary>
    public static void Draw(CanvasItem item, Vector2 center, float size, string robotKey, float stretch = 1f, Color? tint = null)
    {
        var parts = Layout(robotKey);
        var zip = Art.PartsName(robotKey) == "zip";
        var heights = parts.Select((p, i) => HeightOf(p, zip && i < 2)).ToArray();

        var left = parts.Min(p => p.Target.X);
        var top = parts.Min(p => p.Target.Y);
        var right = parts.Max(p => p.Target.X + p.Source.Size.X);
        var bottom = parts.Select((p, i) => p.Target.Y + heights[i]).Max();
        var scale = size / Mathf.Max(right - left, bottom - top);
        var origin = center - new Vector2((right - left) / 2, (bottom - top) / 2) * scale;

        var texture = Art.Parts(robotKey);
        var color = tint ?? Colors.White;
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            var topLeft = origin + (part.Target - new Vector2(left, top)) * scale;
            var width = part.Source.Size.X * scale;
            var height = heights[i] * scale;
            // Stretch about the bottom of the figure, so a hop keeps its feet together.
            var bottomY = origin.Y + (bottom - top) * scale;
            var y0 = bottomY - (bottomY - topLeft.Y) * stretch;
            var y1 = bottomY - (bottomY - (topLeft.Y + height)) * stretch;
            item.DrawTextureRectRegion(texture, new Rect2(topLeft.X, y0, width, y1 - y0), part.Source, color);
        }
    }

    private static float HeightOf(Part part, bool squash) => part.Source.Size.Y * (squash ? 0.6f : 1f);
}
