using System;
using Godot;

namespace RobotRescue;

/// <summary>
/// One room of the station: closed with a lock, or open with its robot and its name. It plays
/// the opening moment, the tap animation and the cheer. Placeholder art.
/// </summary>
public partial class RoomCard : Control
{
    private Label _name = null!;
    private Label _robotName = null!;
    private Label _planet = null!;

    private string _roomKey = "";
    private string? _robotKey;
    private bool _open;
    private float _cover;       // 1 = fully covered by the closed door, 0 = open
    private float _hop;         // 0..1 progress of a jump
    private float _pop = 1f;    // scale of the robot while it appears
    private bool _showPlanet;

    public event Action? RobotTapped;

    public string RoomKey => _roomKey;

    public bool IsOpen => _open;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 220);
        SizeFlagsVertical = SizeFlags.ExpandFill;

        _name = MakeLabel(56, new Vector2(300, 30));
        _robotName = MakeLabel(40, new Vector2(300, 110));
        _planet = MakeLabel(40, new Vector2(300, 150));
        _planet.Text = "station.next_planet_locked";
        _planet.Visible = false;
        ApplyState();
    }

    /// <summary>Sets the room and, when open, its robot. No animation.</summary>
    public void Setup(string roomKey, string? robotKey)
    {
        _roomKey = roomKey;
        _robotKey = robotKey;
        _open = robotKey is not null;
        _cover = _open ? 0f : 1f;
        _pop = 1f;
        if (IsNodeReady())
        {
            ApplyState();
        }
    }

    /// <summary>Shows the room closed, as it was before its robot arrived. Used right before <see cref="PlayOpening"/>.</summary>
    public void ShowClosed()
    {
        _open = false;
        _cover = 1f;
        ApplyState();
    }

    /// <summary>The visible moment: the door slides away, the room lights up and the robot pops in.</summary>
    public void PlayOpening(string robotKey)
    {
        _robotKey = robotKey;
        _open = true;
        _pop = 0f;
        ApplyState();
        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(v => { _cover = v; QueueRedraw(); }), 1f, 0f, 0.9);
        tween.TweenMethod(Callable.From<float>(v => { _pop = v; QueueRedraw(); }), 0f, 1f, 0.5)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
    }

    /// <summary>A short hop, for a tap or a cheer.</summary>
    public void Hop(int times = 1, double seconds = 0.5)
    {
        if (!_open)
        {
            return;
        }
        var tween = CreateTween();
        for (var i = 0; i < times; i++)
        {
            tween.TweenMethod(Callable.From<float>(v => { _hop = v; QueueRedraw(); }), 0f, 1f, seconds);
        }
    }

    /// <summary>Shows the locked next planet in this room, as the Lookout tower does after Home Rock.</summary>
    public void ShowLockedPlanet()
    {
        _showPlanet = true;
        ApplyState();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (_open && _cover <= 0f && @event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click
            && RobotRect().HasPoint(click.Position))
        {
            Hop();
            RobotTapped?.Invoke();
        }
    }

    private Rect2 RobotRect() => new(0, 0, Mathf.Min(300, Size.X * 0.32f), Size.Y);

    private void ApplyState()
    {
        _name.Visible = _open;
        _robotName.Visible = _open;
        if (_open)
        {
            _name.Text = Core.Localization.TranslationKeys.Room(_roomKey);
            _robotName.Text = Core.Localization.TranslationKeys.Robot(_robotKey!);
        }
        _planet.Visible = _open && _showPlanet;
        QueueRedraw();
    }

    private Label MakeLabel(int fontSize, Vector2 position)
    {
        var label = new Label { Position = position, Size = new Vector2(600, 70), MouseFilter = MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", Palette.Outline);
        AddChild(label);
        return label;
    }

    public override void _Draw()
    {
        var fade = new Color(1, 1, 1, 1f - _cover);
        _name.Modulate = fade;
        _robotName.Modulate = fade;
        _planet.Modulate = fade;
        var rect = new Rect2(Vector2.Zero, Size).Grow(-4);
        DrawRect(rect, Palette.BgBase.Lightened(0.35f));
        DrawRect(new Rect2(rect.Position + new Vector2(0, rect.Size.Y * 0.78f), new Vector2(rect.Size.X, rect.Size.Y * 0.22f)), Palette.BgDeep.Lerp(Palette.BgBase, 0.55f));

        if (_open && _robotKey is not null)
        {
            var size = Mathf.Min(rect.Size.Y * 0.8f, 200f);
            var floorY = rect.Position.Y + rect.Size.Y * 0.8f;
            var hop = Mathf.Sin(_hop * Mathf.Pi) * rect.Size.Y * 0.25f;
            var squash = 1f + 0.08f * Mathf.Sin(_hop * Mathf.Pi * 2);
            var center = new Vector2(150, floorY - size * 0.45f - hop);
            RobotArt.Draw(this, center, size * _pop, RobotArt.VariantOf(_robotKey), squash);
        }

        if (_cover > 0f)
        {
            var closed = new Rect2(rect.Position, new Vector2(rect.Size.X, rect.Size.Y * _cover));
            DrawRect(closed, Palette.BgDeep);
            if (_cover > 0.4f)
            {
                DrawLock(closed.GetCenter() + new Vector2(0, -rect.Size.Y * 0.12f), rect.Size.Y * 0.28f);
            }
        }
        DrawRect(rect, Palette.Outline, false, 5f);
    }

    private void DrawLock(Vector2 center, float size)
    {
        var body = new Rect2(center + new Vector2(-size / 2, 0), new Vector2(size, size * 0.75f));
        DrawArc(center + new Vector2(0, 0), size * 0.32f, Mathf.Pi, Mathf.Tau, 16, Palette.BgBase, 7f);
        DrawRect(body, Palette.BgBase);
        DrawRect(body, Palette.Outline, false, 4f);
        DrawCircle(body.GetCenter(), size * 0.08f, Palette.Outline);
    }
}
