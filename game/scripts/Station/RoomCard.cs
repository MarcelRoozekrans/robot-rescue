using System;
using Godot;

namespace RobotRescue;

/// <summary>
/// One room of the station: closed with a lock, or open with its room scene, its robot, the room's name and
/// a sign with the robot's name and a small picture of the place where it was found. It plays the opening
/// moment, the tap animation and the cheer.
/// </summary>
public partial class RoomCard : Control
{
    private Label _name = null!;
    private Label _robotName = null!;
    private Label _planet = null!;

    private string _roomKey = "";
    private string? _robotKey;
    private string? _placeKey;
    private bool _open;
    private float _cover;       // 1 = fully covered by the closed door, 0 = open
    private float _hop;         // 0..1 progress of a jump
    private float _pop = 1f;    // scale of the robot while it appears
    private bool _showPlanet;

    public event Action? RobotTapped;

    /// <summary>The sign was tapped; the argument is the place where this room's robot was found.</summary>
    public event Action<string>? SignTapped;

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

    /// <summary>Sets the room and, when open, its robot and the place it was found. No animation.</summary>
    public void Setup(string roomKey, string? robotKey, string? placeKey)
    {
        _roomKey = roomKey;
        _robotKey = robotKey;
        _placeKey = placeKey;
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
    public void PlayOpening(string robotKey, string placeKey)
    {
        _robotKey = robotKey;
        _placeKey = placeKey;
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
        if (!_open || _cover > 0f || @event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click)
        {
            return;
        }
        if (RoomRect().HasPoint(click.Position))
        {
            Hop();
            RobotTapped?.Invoke();
        }
        else if (_placeKey is not null && SignRect().HasPoint(click.Position))
        {
            AcceptEvent();
            SignTapped?.Invoke(_placeKey);
        }
    }

    /// <summary>The sign sits under the room's name: a small place picture on the left, the robot's name next to it.</summary>
    private Rect2 SignRect()
    {
        var width = Mathf.Max(40f, RoomRect().Position.X - 40f);
        return new Rect2(20, Size.Y * 0.44f, width, Size.Y * 0.4f);
    }

    private Rect2 ThumbnailRect()
    {
        var sign = SignRect().Grow(-6);
        return new Rect2(sign.Position, new Vector2(sign.Size.Y, sign.Size.Y));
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
        var thumbnail = ThumbnailRect();
        var nameSize = Mathf.Clamp(height * 0.14f, 14, 44);
        Place(_robotName, thumbnail.End.X + 12, SignRect().GetCenter().Y - nameSize * 0.7f,
            Mathf.Max(20f, SignRect().End.X - thumbnail.End.X - 18), nameSize);
        Place(_planet, 24, height * 0.86f, textWidth, Mathf.Clamp(height * 0.07f, 10, 34));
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

        if (_open && _placeKey is not null)
        {
            DrawSign(fade);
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

    private void DrawSign(Color fade)
    {
        var sign = SignRect();
        DrawRect(sign, Palette.Crate.Lightened(0.45f) * fade);
        DrawRect(sign, Palette.Outline * fade, false, 3f);

        var thumbnail = ThumbnailRect();
        var picture = Art.Optional(Art.PlacePath(_placeKey!));
        if (picture is null)
        {
            DrawRect(thumbnail, Palette.BgDeep * fade);
            DrawCircle(thumbnail.GetCenter(), thumbnail.Size.X * 0.22f, Palette.Spark * fade);
        }
        else
        {
            // The middle square of the place picture.
            var size = picture.GetSize();
            var side = Mathf.Min(size.X, size.Y);
            DrawTextureRectRegion(picture, thumbnail, new Rect2((size - new Vector2(side, side)) / 2, new Vector2(side, side)), fade);
        }
        DrawRect(thumbnail, Palette.Outline * fade, false, 3f);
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
