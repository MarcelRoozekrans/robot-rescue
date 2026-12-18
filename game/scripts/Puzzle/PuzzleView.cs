using System;
using Godot;
using RobotRescue.Core.Puzzles;

namespace RobotRescue;

/// <summary>
/// Draws a puzzle and turns swipes into moves. It has no rules of its own: it reads the state of a
/// <see cref="PuzzleGame"/> and asks the game to move. Placeholder art in the style pack colours.
/// States never rely on colour alone: doors and heavy crates show their channel as dots, a pressed
/// button is a filled ring, a rescued robot has a tick.
/// </summary>
public partial class PuzzleView : Control
{
    private const float SwipeDistance = 40f;

    private PuzzleGame? _game;
    private Direction? _hint;
    private double _time;
    private Vector2? _pressStart;

    public event Action<Direction>? Swiped;

    public void Show(PuzzleGame game)
    {
        _game = game;
        _hint = null;
        QueueRedraw();
    }

    public void ShowHint(Direction? direction)
    {
        _hint = direction;
        _time = 0;
        QueueRedraw();
    }

    public void Refresh() => QueueRedraw();

    public override void _Process(double delta)
    {
        if (_hint is not null)
        {
            _time += delta;
            QueueRedraw();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            return;
        }

        if (button.Pressed)
        {
            _pressStart = button.Position;
            return;
        }
        if (_pressStart is not { } start)
        {
            return;
        }
        _pressStart = null;

        var d = button.Position - start;
        if (d.Length() < SwipeDistance)
        {
            return;
        }
        Swiped?.Invoke(Mathf.Abs(d.X) > Mathf.Abs(d.Y)
            ? (d.X > 0 ? Direction.Right : Direction.Left)
            : (d.Y > 0 ? Direction.Down : Direction.Up));
    }

    public override void _Draw()
    {
        if (_game is null)
        {
            return;
        }

        var def = _game.Definition;
        var state = _game.State;
        var cell = Mathf.Floor(Mathf.Min(Size.X / def.Width, Size.Y / def.Height));
        var origin = (Size - new Vector2(def.Width * cell, def.Height * cell)) / 2;
        var line = Mathf.Max(2f, cell * 0.05f);

        Rect2 Tile(Position p) => new(origin + new Vector2(p.X, p.Y) * cell, new Vector2(cell, cell));

        for (var y = 0; y < def.Height; y++)
        {
            for (var x = 0; x < def.Width; x++)
            {
                var p = new Position(x, y);
                var tile = Tile(p);
                if (def.IsWall(p))
                {
                    DrawRect(tile, Palette.BgDeep);
                    DrawRect(tile.Grow(-line / 2), Palette.Outline, false, line);
                    continue;
                }

                DrawRect(tile, Palette.BgBase);
                DrawRect(tile, Palette.BgDeep.Lerp(Palette.BgBase, 0.7f), false, 1f);

                var buttonChannel = def.ButtonChannelAt(p);
                if (buttonChannel != 0)
                {
                    DrawButton(tile, buttonChannel, PuzzleRules.IsButtonPressed(def, state, buttonChannel), line);
                }
                var doorChannel = def.DoorChannelAt(p);
                if (doorChannel != 0)
                {
                    DrawDoor(tile, doorChannel, _game.IsDoorOpen(p), line);
                }
            }
        }

        for (var i = 0; i < def.Robots.Length; i++)
        {
            DrawRobot(Tile(def.Robots[i]), state.IsRobotRescued(i), line);
        }
        foreach (var crate in state.Crates)
        {
            DrawCrate(Tile(crate.Position), crate, line);
        }
        DrawBolt(Tile(state.Bolt), line);

        if (_hint is { } hint)
        {
            DrawHintArrow(Tile(state.Bolt), hint, line);
        }
    }

    private void DrawButton(Rect2 tile, int channel, bool pressed, float line)
    {
        var center = tile.GetCenter();
        var radius = tile.Size.X * 0.26f;
        DrawCircle(center, radius, pressed ? Palette.RescueGreen : Palette.BgBase.Darkened(0.1f));
        DrawArc(center, radius, 0, Mathf.Tau, 32, Palette.Outline, line);
        if (pressed)
        {
            DrawCircle(center, radius * 0.45f, Palette.Outline);
        }
        DrawDots(tile, channel, tile.Position.Y + tile.Size.Y * 0.84f, Palette.Outline);
    }

    private void DrawDoor(Rect2 tile, int channel, bool open, float line)
    {
        var body = tile.Grow(-tile.Size.X * 0.08f);
        if (open)
        {
            DrawRect(body, Palette.RescueGreen, false, line);
            DrawRect(new Rect2(body.Position, new Vector2(body.Size.X * 0.14f, body.Size.Y)), Palette.BgDeep);
            DrawRect(new Rect2(body.Position + new Vector2(body.Size.X * 0.86f, 0), new Vector2(body.Size.X * 0.14f, body.Size.Y)), Palette.BgDeep);
        }
        else
        {
            DrawRect(body, Palette.BgDeep);
            DrawRect(body, Palette.Outline, false, line);
            for (var i = 1; i <= 3; i++)
            {
                var y = body.Position.Y + body.Size.Y * i / 4f;
                DrawLine(new Vector2(body.Position.X, y), new Vector2(body.End.X, y), Palette.Outline, line);
            }
        }
        DrawDots(tile, channel, tile.Position.Y + tile.Size.Y * 0.14f, open ? Palette.Outline : Palette.BgBase);
    }

    private void DrawCrate(Rect2 tile, Crate crate, float line)
    {
        var body = tile.Grow(-tile.Size.X * 0.12f);
        var heavy = crate.IsHeavy;
        DrawRect(body, heavy ? Palette.Crate.Darkened(0.3f) : Palette.Crate);
        DrawRect(body, Palette.Outline, false, heavy ? line * 2 : line);
        DrawLine(body.Position, body.End, Palette.Outline, line);
        DrawLine(new Vector2(body.End.X, body.Position.Y), new Vector2(body.Position.X, body.End.Y), Palette.Outline, line);
        if (heavy)
        {
            DrawDots(tile, crate.HeavyChannel, tile.Position.Y + tile.Size.Y * 0.5f, Palette.Spark);
        }
    }

    private void DrawRobot(Rect2 tile, bool rescued, float line)
    {
        var center = tile.GetCenter();
        var r = tile.Size.X * 0.3f;
        var color = rescued ? Palette.RescueGreen : Palette.RobotRed;
        DrawLine(center + new Vector2(0, -r), center + new Vector2(0, -r * 1.5f), Palette.Outline, line);
        DrawCircle(center + new Vector2(0, -r * 1.6f), line * 1.2f, Palette.Outline);
        DrawCircle(center, r, color);
        DrawArc(center, r, 0, Mathf.Tau, 32, Palette.Outline, line);
        if (rescued)
        {
            DrawPolyline([center + new Vector2(-r * 0.5f, 0), center + new Vector2(-r * 0.1f, r * 0.4f), center + new Vector2(r * 0.5f, -r * 0.4f)], Palette.Outline, line * 1.5f);
        }
        else
        {
            DrawCircle(center + new Vector2(-r * 0.35f, -r * 0.1f), r * 0.16f, Palette.Outline);
            DrawCircle(center + new Vector2(r * 0.35f, -r * 0.1f), r * 0.16f, Palette.Outline);
            DrawLine(center + new Vector2(-r * 0.3f, r * 0.45f), center + new Vector2(r * 0.3f, r * 0.45f), Palette.Outline, line);
        }
    }

    private void DrawBolt(Rect2 tile, float line)
    {
        var body = tile.Grow(-tile.Size.X * 0.18f);
        DrawRect(body, Palette.RobotBlue);
        DrawRect(body, Palette.Outline, false, line);
        var eyeY = body.Position.Y + body.Size.Y * 0.38f;
        var eyeR = body.Size.X * 0.13f;
        DrawCircle(new Vector2(body.Position.X + body.Size.X * 0.3f, eyeY), eyeR, Palette.RobotYellow);
        DrawCircle(new Vector2(body.Position.X + body.Size.X * 0.7f, eyeY), eyeR, Palette.RobotYellow);
        DrawRect(new Rect2(body.Position + new Vector2(body.Size.X * 0.2f, body.Size.Y * 0.72f), new Vector2(body.Size.X * 0.6f, line * 1.5f)), Palette.RobotYellow);
    }

    private void DrawHintArrow(Rect2 tile, Direction direction, float line)
    {
        var dir = direction switch
        {
            Direction.Up => Vector2.Up,
            Direction.Down => Vector2.Down,
            Direction.Left => Vector2.Left,
            _ => Vector2.Right,
        };
        var pulse = 0.85f + 0.15f * Mathf.Sin((float)_time * 7f);
        var s = tile.Size.X * pulse;
        var tail = tile.GetCenter() + dir * s * 0.55f;
        var tip = tile.GetCenter() + dir * s * 1.15f;
        var side = new Vector2(-dir.Y, dir.X);
        Vector2[] arrow =
        [
            tail + side * s * 0.12f,
            tip - dir * s * 0.25f + side * s * 0.12f, tip - dir * s * 0.25f + side * s * 0.3f,
            tip, tip - dir * s * 0.25f - side * s * 0.3f,
            tip - dir * s * 0.25f - side * s * 0.12f, tail - side * s * 0.12f,
        ];
        DrawColoredPolygon(arrow, Palette.Spark);
        DrawPolyline([.. arrow, arrow[0]], Palette.Outline, line);
    }

    private void DrawDots(Rect2 tile, int count, float y, Color color)
    {
        var r = tile.Size.X * 0.045f;
        var gap = r * 3f;
        var x0 = tile.GetCenter().X - gap * (count - 1) / 2f;
        for (var i = 0; i < count; i++)
        {
            DrawCircle(new Vector2(x0 + gap * i, y), r, color);
        }
    }
}
