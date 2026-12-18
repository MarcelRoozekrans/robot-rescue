using Godot;

namespace RobotRescue;

/// <summary>Placeholder robot drawings for the station. Each of the five robots has its own shape and colour.</summary>
public static class RobotArt
{
    /// <summary>Draws robot number <paramref name="variant"/> (0 to 4) centred on a point. Call from a draw method.</summary>
    public static void Draw(CanvasItem item, Vector2 center, float size, int variant, float squash = 1f)
    {
        var line = Mathf.Max(3f, size * 0.04f);
        var color = (variant % 3) switch { 0 => Palette.RobotRed, 1 => Palette.RobotYellow, _ => Palette.RobotBlue };
        var w = size * 0.7f;
        var h = size * 0.75f * squash;
        var body = new Rect2(center + new Vector2(-w / 2, -h / 2 + size * 0.12f), new Vector2(w, h * 0.7f));
        var head = new Rect2(center + new Vector2(-w * 0.4f, -h / 2 - size * 0.12f), new Vector2(w * 0.8f, h * 0.45f));

        item.DrawRect(body, color);
        item.DrawRect(body, Palette.Outline, false, line);
        item.DrawRect(head, color.Lightened(0.15f));
        item.DrawRect(head, Palette.Outline, false, line);

        switch (variant)
        {
            case 0: // one antenna
                item.DrawLine(head.GetCenter() + new Vector2(0, -head.Size.Y / 2), head.GetCenter() + new Vector2(0, -head.Size.Y / 2 - size * 0.18f), Palette.Outline, line);
                item.DrawCircle(head.GetCenter() + new Vector2(0, -head.Size.Y / 2 - size * 0.2f), line * 1.4f, Palette.Spark);
                break;
            case 1: // two antennas
                foreach (var s in new[] { -1f, 1f })
                {
                    var b = head.GetCenter() + new Vector2(s * head.Size.X * 0.3f, -head.Size.Y / 2);
                    item.DrawLine(b, b + new Vector2(s * size * 0.08f, -size * 0.16f), Palette.Outline, line);
                }
                break;
            case 2: // ears
                foreach (var s in new[] { -1f, 1f })
                {
                    item.DrawCircle(head.GetCenter() + new Vector2(s * head.Size.X * 0.58f, 0), size * 0.07f, Palette.Outline);
                }
                break;
            case 3: // belt
                item.DrawRect(new Rect2(body.Position + new Vector2(0, body.Size.Y * 0.6f), new Vector2(body.Size.X, line * 2.2f)), Palette.Outline);
                break;
            default: // wheel
                item.DrawCircle(body.GetCenter() + new Vector2(0, body.Size.Y * 0.62f), size * 0.1f, Palette.Outline);
                break;
        }

        var eyeY = head.GetCenter().Y;
        if (variant == 4)
        {
            item.DrawCircle(new Vector2(head.GetCenter().X, eyeY), head.Size.Y * 0.22f, Palette.Outline);
            item.DrawCircle(new Vector2(head.GetCenter().X, eyeY), head.Size.Y * 0.1f, Palette.BgBase);
        }
        else
        {
            item.DrawCircle(new Vector2(head.GetCenter().X - head.Size.X * 0.2f, eyeY), head.Size.Y * 0.12f, Palette.Outline);
            item.DrawCircle(new Vector2(head.GetCenter().X + head.Size.X * 0.2f, eyeY), head.Size.Y * 0.12f, Palette.Outline);
        }
        item.DrawLine(
            new Vector2(head.GetCenter().X - head.Size.X * 0.15f, head.End.Y - head.Size.Y * 0.2f),
            new Vector2(head.GetCenter().X + head.Size.X * 0.15f, head.End.Y - head.Size.Y * 0.2f),
            Palette.Outline, line);
    }

    /// <summary>The robot's number from its key, such as robot-3 giving 2.</summary>
    public static int VariantOf(string robotKey)
    {
        var dash = robotKey.LastIndexOf('-');
        return dash >= 0 && int.TryParse(robotKey[(dash + 1)..], out var n) ? (n - 1 + 5) % 5 : 0;
    }
}
