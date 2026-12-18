using System;
using Godot;

namespace RobotRescue;

/// <summary>
/// One room of the station: closed with a lock, or open with its room scene, its robot and its names.
/// It plays the opening moment, the tap animation and the cheer. Placeholder art.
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

        _name = MakeLabel();
        _robotName = MakeLabel();
        _planet = MakeLabel();
        _planet.Text = "station.next_planet_locked";
        _planet.Visible = false;
        Resized += Layout;
        Layout();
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
            && RoomRect().HasPoint(click.Position))
        {
            Hop();
            RobotTapped?.Invoke();
        }
    }

    /// <summary>The room scene fills the card from the right, at its own proportions of 3 to 2.</summary>
    private Rect2 RoomRect()
    {
        var height = Size.Y - 8;
        var width = Mathf.Min(height * 1.5f, Size.X * 0.62f);
        height = width / 1.5f;
        return new Rect2(Size.X - width - 4, (Size.Y - height) / 2, width, height);
    }

    private void Layout()
    {
        var room = RoomRect();
        var textWidth = Mathf.Max(40f, room.Position.X - 24f);
        var height = Size.Y;
        Place(_name, 24, height * 0.2f, textWidth, Mathf.Clamp(height * 0.115f, 14, 52));
        Place(_robotName, 24, height * 0.2f + height * 0.2f, textWidth, Mathf.Clamp(height * 0.085f, 11, 38));
        Place(_planet, 24, height * 0.2f + height * 0.34f, textWidth, Mathf.Clamp(height * 0.075f, 10, 34));
    }

    private static void Place(Label label, float x, float y, float width, float fontSize)
    {
        label.Position = new Vector2(x, y);
        label.Size = new Vector2(width, fontSize * 1.4f);
        label.AddThemeFontSizeOverride("font_size", Mathf.RoundToInt(fontSize));
    }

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

    private Label MakeLabel()
    {
        var label = new Label { MouseFilter = MouseFilterEnum.Ignore, ClipText = true };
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
        DrawRect(rect, Palette.Outline, false, 5f);

        var room = RoomRect();
        if (_roomKey != "")
        {
            DrawTextureRect(Art.Room(_roomKey), room, false, _open ? Colors.White : new Color(0.16f, 0.2f, 0.27f));
        }

        if (_open && _robotKey is not null && _cover < 1f)
        {
            var size = room.Size.Y * 0.62f;
            var feet = room.Position + new Vector2(room.Size.X * 0.5f, room.Size.Y * 0.8f);
            var hop = Mathf.Sin(_hop * Mathf.Pi) * room.Size.Y * 0.22f;
            var stretch = 1f + 0.06f * Mathf.Sin(_hop * Mathf.Pi * 2);
            var scaled = size * _pop;
            RobotArt.Draw(this, feet + new Vector2(0, -size / 2 - hop), scaled, _robotKey, stretch);
        }

        if (_cover > 0f)
        {
            var closed = new Rect2(rect.Position, new Vector2(rect.Size.X, rect.Size.Y * _cover));
            DrawRect(closed, new Color(Palette.BgDeep, _open ? 1f : 0.55f));
            if (_cover > 0.4f)
            {
                DrawLock(room.GetCenter() + new Vector2(0, -rect.Size.Y * 0.06f), rect.Size.Y * 0.28f);
            }
        }
        DrawRect(rect, Palette.Outline, false, 5f);
    }

    private void DrawLock(Vector2 center, float size)
    {
        var body = new Rect2(center + new Vector2(-size / 2, 0), new Vector2(size, size * 0.75f));
        DrawArc(center, size * 0.32f, Mathf.Pi, Mathf.Tau, 16, Palette.BgBase, 7f);
        DrawRect(body, Palette.BgBase);
        DrawRect(body, Palette.Outline, false, 4f);
        DrawCircle(body.GetCenter(), size * 0.08f, Palette.Outline);
    }
}
