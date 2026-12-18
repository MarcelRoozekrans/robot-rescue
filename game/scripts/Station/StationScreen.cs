using System.Linq;
using Godot;
using RobotRescue.Core.Levels;

namespace RobotRescue;

/// <summary>
/// The station: the screen the game opens on. On the very first start it hands over to the opening
/// pictures first. It shows the five rooms of the station as the
/// core <see cref="RobotRescue.Core.Station.HomeStation"/> reports them, plays the opening of a newly
/// opened room, the tap animation of a robot and, once, the celebration after the fifth robot. Tapping a
/// room's sign shows the place where its robot was found, large, until the next tap.
/// It has no rules of its own. All texts are translation keys.
/// </summary>
public partial class StationScreen : Control
{
    private RoomCard[] _cards = [];
    private ShardView _shard = null!;
    private BoltPortrait _bolt = null!;
    private Label _message = null!;
    private Button _rescue = null!;

    public override void _Ready()
    {
        if (!GameSession.Station.OpeningSeen)
        {
            Callable.From(() => Navigation.ShowOpening(GetTree())).CallDeferred();
            return;
        }
        Build();
        Populate();
    }

    private void Populate()
    {
        var station = GameSession.Station;
        _bolt.Face = Core.Faces.BoltFaces.AtStation(station);
        var rooms = station.Rooms;
        var placeOf = HomeRockProgress.Places(HomeRockPuzzles.All, station.RescuedRobots).ToDictionary(p => p.RobotKey, p => p.Key);
        for (var i = 0; i < _cards.Length; i++)
        {
            var robot = rooms[i].RobotKey;
            _cards[i].Setup(rooms[i].Key, robot, robot is not null && placeOf.TryGetValue(robot, out var place) ? place : null);
        }
        _rescue.Visible = !station.IsComplete;

        var delay = 0.0;
        var newRoom = GameSession.TakeNewlyOpenedRoom();
        if (newRoom is not null && _cards.FirstOrDefault(c => c.RoomKey == newRoom) is { } card)
        {
            var robot = rooms.First(r => r.Key == newRoom).RobotKey!;
            card.ShowClosed();
            GetTree().CreateTimer(0.6).Timeout += () => card.PlayOpening(robot, placeOf[robot]);
            delay = 2.2;
        }

        if (station.CelebrationPending)
        {
            GetTree().CreateTimer(delay).Timeout += PlayCelebration;
        }
        else if (station.IsComplete)
        {
            ShowCompleteStation();
        }
    }

    /// <summary>The robots cheer, the Spark shard lights up and the Lookout tower shows the locked next planet. Plays once.</summary>
    private void PlayCelebration()
    {
        GameSession.MarkCelebrated();
        _message.Text = "station.all_rescued";

        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(v => _shard.Lit = v), 0f, 1f, 1.2);

        for (var i = 0; i < _cards.Length; i++)
        {
            var card = _cards[i];
            GetTree().CreateTimer(0.12 * i).Timeout += () => card.Hop(3, 0.45);
        }
        GetTree().CreateTimer(2.2).Timeout += () => _cards.First(c => c.RoomKey == "lookout-tower").ShowLockedPlanet();
        _rescue.Visible = false;
    }

    /// <summary>The switch shows what is now the case: sound on or sound off.</summary>
    private static string SoundLabel() => GameSession.Station.SoundOn ? "station.sound_on" : "station.sound_off";

    /// <summary>The place picture over the whole screen; one tap anywhere closes it.</summary>
    private void ShowPlace(string placeKey)
    {
        var picture = new PictureView { Texture = Art.Optional(Art.PlacePath(placeKey)), MouseFilter = MouseFilterEnum.Stop };
        picture.SetAnchorsPreset(LayoutPreset.FullRect);
        picture.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                picture.AcceptEvent();
                picture.QueueFree();
            }
        };
        AddChild(picture);
    }

    private void ShowCompleteStation()
    {
        _shard.Lit = 1f;
        _message.Text = "station.all_rescued";
        _cards.First(c => c.RoomKey == "lookout-tower").ShowLockedPlanet();
    }

    private void Build()
    {
        var background = new ColorRect { Color = Palette.BgBase };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        var margin = new MarginContainer();
        margin.SetAnchorsPreset(LayoutPreset.FullRect);
        foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" })
        {
            margin.AddThemeConstantOverride(side, 32);
        }
        AddChild(margin);

        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 14);
        margin.AddChild(column);

        var top = new HBoxContainer();
        var title = new Label { Text = "app.title", SizeFlagsHorizontal = SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 64);
        title.AddThemeColorOverride("font_color", Palette.Outline);
        top.AddChild(title);
        var story = new Button { Text = "station.watch_story", CustomMinimumSize = new Vector2(0, 110) };
        story.AddThemeFontSizeOverride("font_size", 44);
        story.Pressed += () => Navigation.ShowOpening(GetTree());
        top.AddChild(story);
        top.AddChild(new Control { CustomMinimumSize = new Vector2(16, 0) });
        top.AddChild(GD.Load<PackedScene>("res://scenes/Common/LanguageButton.tscn").Instantiate());
        column.AddChild(top);

        var header = new HBoxContainer();
        _shard = new ShardView();
        _message = new Label { SizeFlagsHorizontal = SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center };
        _message.AddThemeFontSizeOverride("font_size", 56);
        _message.AddThemeColorOverride("font_color", Palette.Outline);
        _bolt = new BoltPortrait { CustomMinimumSize = new Vector2(120, 120), MouseFilter = MouseFilterEnum.Ignore };
        header.AddChild(_bolt);
        header.AddChild(_shard);
        header.AddChild(_message);
        var sound = new Button { CustomMinimumSize = new Vector2(0, 100) };
        sound.AddThemeFontSizeOverride("font_size", 40);
        sound.Text = SoundLabel();
        sound.Pressed += () =>
        {
            GameSession.SetSound(!GameSession.Station.SoundOn);
            sound.Text = SoundLabel();
        };
        header.AddChild(sound);
        column.AddChild(header);

        _cards = [.. Core.Station.StationRooms.Order.Select(_ => new RoomCard())];
        foreach (var card in _cards)
        {
            card.SignTapped += ShowPlace;
            column.AddChild(card);
        }

        _rescue = new Button { Text = "station.rescue_next", CustomMinimumSize = new Vector2(0, 150) };
        _rescue.AddThemeFontSizeOverride("font_size", 60);
        _rescue.Pressed += () => Navigation.OpenMap(GetTree());
        column.AddChild(_rescue);
    }
}
