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

    /// <summary>The robot waiting in this puzzle, which decides what the stuck robots look like.</summary>
    public string RobotKey { get; set; } = "";

    /// <summary>The face Bolt shows, as the core picks it.</summary>
    public Core.Faces.BoltFace BoltFace
    {
        get => _boltFace;
        set
        {
            if (_boltFace != value)
            {
                _boltFace = value;
                QueueRedraw();
            }
        }
    }

    private Core.Faces.BoltFace _boltFace = Core.Faces.BoltFace.Focused;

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
                // Floor and wall fill the cell; every other piece is drawn on top of the floor.
                if (def.IsWall(p))
                {
                    DrawTextureRect(Art.Tile("wall"), tile, false);
                    continue;
                }
                DrawTextureRect(Art.Tile("floor"), tile, false);

                var buttonChannel = def.ButtonChannelAt(p);
                if (buttonChannel != 0)
                {
                    var pressed = PuzzleRules.IsButtonPressed(def, state, buttonChannel);
                    DrawTextureRect(Art.Tile(pressed ? "button-pressed" : "button-up"), tile, false);
                    DrawDots(tile, buttonChannel, tile.Position.Y + tile.Size.Y * 0.86f, Palette.Outline);
                }
                var doorChannel = def.DoorChannelAt(p);
                if (doorChannel != 0)
                {
                    var open = _game.IsDoorOpen(p);
                    DrawTextureRect(Art.Tile(open ? "door-open" : "door-closed"), tile, false);
                    DrawDots(tile, doorChannel, tile.Position.Y + tile.Size.Y * 0.14f, open ? Palette.Outline : Palette.BgBase);
                }
                if (def.IsGate(p))
                {
                    DrawTextureRect(Art.Tile("gate"), tile, false);
                }
                if (def.IsLamp(p))
                {
                    DrawTextureRect(Art.Tile(PuzzleRules.IsLampLit(def, state, p) ? "lamp-lit" : "lamp-unlit"), tile, false);
                }
            }
        }

        for (var i = 0; i < def.Robots.Length; i++)
        {
            DrawTextureRect(Art.Goal, Tile(def.Robots[i]), false);
            DrawRobot(Tile(def.Robots[i]), i, state.IsRobotRescued(i), line);
        }
        foreach (var crate in state.Crates)
        {
            DrawCrate(Tile(crate.Position), crate);
        }
        DrawBolt(Tile(state.Bolt));

        // Fog lies over everything on its square until a lamp clears it.
        foreach (var fog in def.Fog)
        {
            if (PuzzleRules.IsFoggy(def, state, fog))
            {
                DrawTextureRect(Art.Tile("fog"), Tile(fog), false);
            }
        }

        if (_hint is { } hint)
        {
            DrawHintArrow(Tile(state.Bolt), hint, line);
        }
    }

    private void DrawCrate(Rect2 tile, Crate crate)
    {
        DrawTextureRect(Art.Tile(crate.IsHeavy ? "heavy-crate" : "crate"), tile, false);
        if (crate.IsHeavy)
        {
            DrawDots(tile, crate.HeavyChannel, tile.Position.Y + tile.Size.Y * 0.5f, Palette.Spark);
        }
    }

    private void DrawRobot(Rect2 tile, int index, bool rescued, float line)
    {
        var center = tile.GetCenter() + new Vector2(0, -tile.Size.Y * 0.04f);
        // A robot that is still stuck is dimmed. A rescued one is in full colour and has a tick.
        RobotArt.Draw(this, center, tile.Size.X * 0.98f, RobotKey, 1f, rescued ? Colors.White : new Color(0.55f, 0.6f, 0.7f), index);
        if (rescued)
        {
            var badge = tile.Position + new Vector2(tile.Size.X * 0.82f, tile.Size.Y * 0.2f);
            var r = tile.Size.X * 0.15f;
            DrawCircle(badge, r, Palette.RescueGreen);
            DrawArc(badge, r, 0, Mathf.Tau, 24, Palette.Outline, line);
            DrawPolyline([badge + new Vector2(-r * 0.5f, 0), badge + new Vector2(-r * 0.1f, r * 0.4f), badge + new Vector2(r * 0.5f, -r * 0.4f)], Palette.Outline, line * 1.4f);
        }
    }

    private void DrawBolt(Rect2 tile)
    {
        RobotArt.Draw(this, tile.GetCenter() + new Vector2(0, -tile.Size.Y * 0.04f), tile.Size.X * 1.05f, "bolt", face: _boltFace);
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
