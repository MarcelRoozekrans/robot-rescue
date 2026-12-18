using System;
using Godot;
using RobotRescue.Core.Puzzles;

namespace RobotRescue;

/// <summary>A big arrow button for moving Bolt. Drawn with shapes, so it needs no text and no font.</summary>
public partial class ArrowButton : Control
{
    private bool _down;

    public Direction Direction { get; set; }

    public event Action<Direction>? Pressed;

    public override void _Ready() => CustomMinimumSize = new Vector2(220, 160);

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            _down = button.Pressed;
            QueueRedraw();
            if (button.Pressed)
            {
                Pressed?.Invoke(Direction);
            }
        }
    }

    public override void _Draw()
    {
        var rect = new Rect2(Vector2.Zero, Size).Grow(-6);
        DrawRect(rect, _down ? Palette.RobotBlue : Palette.BgBase.Darkened(0.05f));
        DrawRect(rect, Palette.Outline, false, 5f);

        var dir = Direction switch
        {
            Direction.Up => Vector2.Up,
            Direction.Down => Vector2.Down,
            Direction.Left => Vector2.Left,
            _ => Vector2.Right,
        };
        var side = new Vector2(-dir.Y, dir.X);
        var c = Size / 2;
        var s = Mathf.Min(Size.X, Size.Y) * 0.28f;
        Vector2[] triangle = [c + dir * s, c - dir * s * 0.8f + side * s, c - dir * s * 0.8f - side * s];
        DrawColoredPolygon(triangle, _down ? Palette.RobotYellow : Palette.RobotBlue);
        DrawPolyline([.. triangle, triangle[0]], Palette.Outline, 5f);
    }
}
