using System.Collections.Generic;
using System.Linq;
using Godot;

namespace RobotRescue;

/// <summary>
/// Puts a robot together from its cut-out parts in game/assets/characters/&lt;robot&gt;: legs, wheels or
/// treads, body, arms hanging at the shoulders, and head. Each part is placed by the top-left corner of its
/// picture in one shared space measured in the pixels of the part pictures, in drawing order: a later part
/// covers an earlier one. Bolt gets one of his six faces on his empty face screen.
/// </summary>
public static class RobotArt
{
    private readonly record struct Part(int Number, float X, float Y);

    private readonly record struct Face(float X, float Y, float Size);

    private static readonly Dictionary<string, Part[]> Rigs = new()
    {
        // Backpack, legs, torso, arms over the shoulder plates, head.
        ["bolt"] =
        [
            new(3, 30, 215), new(8, -20, 480), new(9, 140, 480), new(2, 0, 230),
            new(4, -75, 285), new(7, -95, 405), new(6, 228, 285), new(5, 222, 405), new(1, -20, 0),
        ],
        // Legs, arms, then the round body that is also the head. The lamp (part 2) is not part of the figure.
        ["blink"] = [new(5, 80, 330), new(6, 170, 330), new(3, -80, 250), new(4, 250, 250), new(1, 0, 0)],
        ["stack"] = [new(5, -75, 550), new(3, -170, 250), new(4, 330, 250), new(2, 0, 230), new(1, 15, 0)],
        ["pip"] = [new(5, -45, 200), new(2, -80, 40), new(4, 170, 40), new(3, 0, 0), new(1, -15, -150)],
        ["hook"] = [new(7, 20, 360), new(8, 120, 360), new(5, -92, 82), new(6, 192, 82), new(2, 0, 0), new(1, 30, -200)],
        ["hum"] = [new(5, 20, 400), new(6, 180, 400), new(4, -150, 60), new(3, 330, 60), new(2, 0, 0), new(1, 70, -120)],
        ["glim"] = [new(5, 30, 230), new(6, 95, 230), new(3, -55, 40), new(4, 175, 40), new(2, 0, 0), new(1, -20, -270)],
    };

    /// <summary>
    /// Where Bolt's face picture sits on his head, in the same space as his parts. Each face keeps its features
    /// where they are on its 416 pixel picture; together they fill x 131 to 345 and y 128 to 293 there. This
    /// spot centres that area on his face screen, which is x 68 to 242 and y 95 to 231 in this space.
    /// </summary>
    private static readonly Face BoltFaceSpot = new(1, 27, 270);

    private sealed record Figure(Part[] Parts, Texture2D[] Textures, Rect2 Bounds);

    private static readonly Dictionary<string, Figure> Figures = [];

    /// <summary>
    /// Draws the robot to fit a square of <paramref name="size"/> pixels centred on a point.
    /// <paramref name="stretch"/> squashes or stretches it up and down, for hops. <paramref name="robotIndex"/>
    /// tells the stuck robots of one puzzle apart. <paramref name="face"/> is the face Bolt shows; other robots
    /// have their face in their head picture. Call from a draw method.
    /// </summary>
    public static void Draw(CanvasItem item, Vector2 center, float size, string robotKey, float stretch = 1f,
        Color? tint = null, int robotIndex = 0, Core.Faces.BoltFace face = Core.Faces.BoltFace.Happy)
    {
        var artName = Art.RobotArtName(robotKey, robotIndex);
        var figure = FigureOf(artName);
        var bounds = figure.Bounds;
        var scale = size / Mathf.Max(bounds.Size.X, bounds.Size.Y);
        var color = tint ?? Colors.White;

        // Stretch about the bottom of the figure, so a hop keeps its feet together.
        var bottomY = center.Y + bounds.Size.Y * scale / 2;
        Rect2 Place(float x, float y, Vector2 pictureSize)
        {
            var topLeft = center + (new Vector2(x, y) - bounds.GetCenter()) * scale;
            var y0 = bottomY - (bottomY - topLeft.Y) * stretch;
            var y1 = bottomY - (bottomY - (topLeft.Y + pictureSize.Y * scale)) * stretch;
            return new Rect2(topLeft.X, y0, pictureSize.X * scale, y1 - y0);
        }

        for (var i = 0; i < figure.Parts.Length; i++)
        {
            var part = figure.Parts[i];
            var texture = figure.Textures[i];
            item.DrawTextureRect(texture, Place(part.X, part.Y, texture.GetSize()), false, color);
        }

        if (artName == "bolt")
        {
            item.DrawTextureRect(Art.BoltFace(face), Place(BoltFaceSpot.X, BoltFaceSpot.Y, new Vector2(BoltFaceSpot.Size, BoltFaceSpot.Size)), false, color);
        }
    }

    private static Figure FigureOf(string artName)
    {
        if (Figures.TryGetValue(artName, out var figure))
        {
            return figure;
        }

        var parts = Rigs[artName];
        var textures = parts.Select(p => Art.Part(artName, p.Number)).ToArray();
        var bounds = new Rect2(parts[0].X, parts[0].Y, textures[0].GetSize());
        for (var i = 1; i < parts.Length; i++)
        {
            bounds = bounds.Merge(new Rect2(parts[i].X, parts[i].Y, textures[i].GetSize()));
        }
        figure = new Figure(parts, textures, bounds);
        Figures[artName] = figure;
        return figure;
    }
}
