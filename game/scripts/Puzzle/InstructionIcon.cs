using Godot;

namespace RobotRescue;

/// <summary>The little picture next to an instruction, so no instruction is text alone.</summary>
public partial class InstructionIcon : Control
{
    private string _key = "";

    public string Key
    {
        get => _key;
        set
        {
            _key = value;
            QueueRedraw();
        }
    }

    public override void _Ready() => CustomMinimumSize = new Vector2(150, 120);

    public override void _Draw()
    {
        var c = Size / 2;
        var u = Mathf.Min(Size.X, Size.Y) * 0.2f;
        switch (_key)
        {
            case "puzzle.instruction_move":
                DrawArrow(c + new Vector2(-u * 1.6f, 0), c + new Vector2(u * 1.6f, 0), u);
                DrawBox(c + new Vector2(-u * 2.2f, 0), u * 0.8f, Palette.RobotBlue);
                break;
            case "puzzle.instruction_push":
                DrawBox(c + new Vector2(-u * 1.8f, 0), u * 0.8f, Palette.RobotBlue);
                DrawBox(c + new Vector2(u * 0.1f, 0), u * 0.8f, Palette.Crate);
                DrawArrow(c + new Vector2(u * 0.9f, 0), c + new Vector2(u * 2.3f, 0), u * 0.8f);
                break;
            case "puzzle.instruction_door":
                DrawBox(c + new Vector2(-u * 1.7f, 0), u * 0.8f, Palette.Crate);
                DrawCircle(c + new Vector2(0, 0), u * 0.6f, Palette.RescueGreen);
                DrawArc(c, u * 0.6f, 0, Mathf.Tau, 24, Palette.Outline, 4f);
                DrawRect(new Rect2(c + new Vector2(u * 1.1f, -u), new Vector2(u * 1.2f, u * 2)), Palette.BgDeep);
                break;
            case "puzzle.instruction_heavy":
                DrawBox(c + new Vector2(-u * 1.6f, 0), u * 0.7f, Palette.Crate);
                DrawBox(c + new Vector2(u * 0.9f, 0), u * 1.05f, Palette.Crate.Darkened(0.3f));
                break;
            case "puzzle.instruction_fog":
                DrawCircle(c + new Vector2(-u * 1.4f, 0), u * 0.8f, Palette.Spark);
                DrawArc(c + new Vector2(-u * 1.4f, 0), u * 0.8f, 0, Mathf.Tau, 24, Palette.Outline, 4f);
                DrawCircle(c + new Vector2(u * 0.9f, u * 0.2f), u * 0.7f, Palette.BgDeep.Lightened(0.4f));
                DrawCircle(c + new Vector2(u * 1.6f, -u * 0.2f), u * 0.8f, Palette.BgDeep.Lightened(0.4f));
                break;
            case "puzzle.instruction_two":
                DrawCircle(c + new Vector2(-u * 1.1f, 0), u * 0.9f, Palette.RobotRed);
                DrawCircle(c + new Vector2(u * 1.1f, 0), u * 0.9f, Palette.RobotRed);
                break;
        }
    }

    private void DrawBox(Vector2 center, float half, Color fill)
    {
        var rect = new Rect2(center - new Vector2(half, half), new Vector2(half * 2, half * 2));
        DrawRect(rect, fill);
        DrawRect(rect, Palette.Outline, false, 4f);
    }

    private void DrawArrow(Vector2 from, Vector2 to, float size)
    {
        var dir = (to - from).Normalized();
        var side = new Vector2(-dir.Y, dir.X);
        DrawLine(from, to - dir * size * 0.4f, Palette.Outline, 8f);
        DrawColoredPolygon([to, to - dir * size * 0.9f + side * size * 0.6f, to - dir * size * 0.9f - side * size * 0.6f], Palette.Spark);
        DrawPolyline([to, to - dir * size * 0.9f + side * size * 0.6f, to - dir * size * 0.9f - side * size * 0.6f, to], Palette.Outline, 4f);
    }
}
