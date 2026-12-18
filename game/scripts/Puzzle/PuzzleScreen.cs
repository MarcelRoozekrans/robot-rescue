using Godot;
using RobotRescue.Core.Faces;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;
using RobotRescue.Core.Sounds;
using RobotRescue.Core.Story;

namespace RobotRescue;

/// <summary>
/// The puzzle screen. It builds its controls, shows the next puzzle of Home Rock on the picture of its
/// pair's place, and passes moves,
/// hints and reset to the core <see cref="PuzzleGame"/>. It has no rules of its own. All texts are
/// translation keys; Godot translates them and re-translates when the language changes.
/// </summary>
public partial class PuzzleScreen : Control
{
    private readonly System.Collections.Generic.IReadOnlyList<NamedPuzzle> _puzzles = HomeRockPuzzles.All;

    private PuzzleGame _game = null!;
    private int _index;
    private bool _busy;

    // What Bolt's face reacts to. Times are in seconds of Time.GetTicksMsec.
    private double? _rescueAt;
    private double? _surpriseAt;
    private bool _hintShown;
    private bool _stuck;

    private TextureRect _place = null!;
    private PuzzleView _view = null!;
    private Label _instruction = null!;
    private InstructionIcon _icon = null!;
    private HBoxContainer _instructionRow = null!;
    private Label _message = null!;
    private Button _hintButton = null!;
    private Button _resetButton = null!;
    private Button _backButton = null!;

    public override void _Ready()
    {
        Build();

        var next = HomeRockProgress.NextPuzzleIndex(_puzzles, GameSession.Station.RescuedRobots);
        if (next < 0)
        {
            _message.Text = "station.all_rescued";
            _hintButton.Disabled = _resetButton.Disabled = true;
            _instructionRow.Visible = false;
            return;
        }
        LoadPuzzle(next);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            switch (key.Keycode)
            {
                case Key.Up: OnMove(Direction.Up); break;
                case Key.Down: OnMove(Direction.Down); break;
                case Key.Left: OnMove(Direction.Left); break;
                case Key.Right: OnMove(Direction.Right); break;
            }
        }
    }

    public override void _Process(double delta)
    {
        if (_game is null)
        {
            return;
        }
        var now = Now;
        _view.BoltFace = BoltFaces.InPuzzle(new PuzzleMoment(
            now - _rescueAt, now - _surpriseAt, _hintShown, _stuck, BoltFaces.IsNextToFog(_game.Definition, _game.State)));
    }

    private static double Now => Time.GetTicksMsec() / 1000.0;

    private void ClearFace()
    {
        _rescueAt = _surpriseAt = null;
        _hintShown = _stuck = false;
    }

    private void LoadPuzzle(int index)
    {
        ClearFace();
        _index = index;
        _busy = false;
        _game = new PuzzleGame(_puzzles[index].Definition);
        _view.RobotKey = _puzzles[index].RobotKey;
        _place.Texture = Art.Optional(Art.PlacePath(HomeRockStory.PlaceOf(_puzzles, index)));
        _view.Show(_game);
        _message.Text = "";

        var key = HomeRockProgress.InstructionKey(_puzzles, index);
        _instructionRow.Visible = key is not null;
        _instruction.Text = key ?? "";
        _icon.Key = key ?? "";
    }

    private void OnMove(Direction direction)
    {
        if (_busy || _game is null)
        {
            return;
        }

        _view.ShowHint(null);
        _hintShown = false;
        var before = _game.State;
        var result = _game.Move(direction);
        if (result.RescuedRobot)
        {
            _rescueAt = Now;
        }
        if (BoltFaces.IsSurprise(_game.Definition, before, result))
        {
            _surpriseAt = Now;
        }
        foreach (var sound in MoveSounds.For(result))
        {
            Sounds.Play(GetTree(), sound);
        }
        _view.Refresh();

        if (_game.IsSolved)
        {
            OnSolved();
            return;
        }
        _stuck = _game.Hint().Status == HintStatus.Stuck;
        _message.Text = _stuck ? "puzzle.stuck" : "";
    }

    private void OnHint()
    {
        if (_busy)
        {
            return;
        }

        var hint = _game.Hint();
        _view.ShowHint(hint.Move);
        _hintShown = hint.Move is not null;
        _stuck = hint.Status == HintStatus.Stuck;
        _message.Text = _stuck ? "puzzle.stuck" : "";
    }

    private void OnReset()
    {
        if (_busy)
        {
            return;
        }

        _game.Reset();
        ClearFace();
        _view.ShowHint(null);
        _view.Refresh();
        _message.Text = "";
    }

    private void OnSolved()
    {
        _busy = true;
        if (HomeRockProgress.RescuesRobot(_puzzles, _index))
        {
            GameSession.Rescue(_puzzles[_index].RobotKey);
            _message.Text = "puzzle.robot_rescued";
            GetTree().CreateTimer(1.8).Timeout += () => Navigation.ReturnToStation(GetTree());
        }
        else
        {
            GetTree().CreateTimer(0.9).Timeout += () => LoadPuzzle(_index + 1);
        }
    }

    private void Build()
    {
        var background = new ColorRect { Color = Palette.BgBase };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        // The place of the pair fills the screen behind the grid; the grid itself draws on top unchanged.
        _place = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _place.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_place);

        var margin = new MarginContainer();
        margin.SetAnchorsPreset(LayoutPreset.FullRect);
        foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" })
        {
            margin.AddThemeConstantOverride(side, 32);
        }
        AddChild(margin);

        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 16);
        margin.AddChild(column);

        var top = new HBoxContainer();
        _backButton = BigButton("puzzle.back", 220, 110);
        _backButton.Visible = Navigation.HasStation;
        _backButton.Pressed += () => Navigation.ReturnToStation(GetTree());
        top.AddChild(_backButton);
        top.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        top.AddChild(GD.Load<PackedScene>("res://scenes/Common/LanguageButton.tscn").Instantiate());
        column.AddChild(top);

        _instructionRow = new HBoxContainer();
        _icon = new InstructionIcon();
        _instruction = new Label
        {
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center,
        };
        _instruction.AddThemeFontSizeOverride("font_size", 52);
        _instruction.AddThemeColorOverride("font_color", Palette.Outline);
        Readable(_instruction);
        _instructionRow.AddChild(_icon);
        _instructionRow.AddChild(_instruction);
        column.AddChild(_instructionRow);

        _view = new PuzzleView
        {
            SizeFlagsVertical = SizeFlags.ExpandFill,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0, 700),
        };
        _view.Swiped += OnMove;
        column.AddChild(_view);

        _message = new Label { HorizontalAlignment = HorizontalAlignment.Center, CustomMinimumSize = new Vector2(0, 70) };
        _message.AddThemeFontSizeOverride("font_size", 56);
        _message.AddThemeColorOverride("font_color", Palette.Outline);
        Readable(_message);
        column.AddChild(_message);

        var actions = new HBoxContainer();
        actions.AddThemeConstantOverride("separation", 16);
        _hintButton = BigButton("puzzle.hint", 0, 140);
        _hintButton.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _hintButton.Pressed += OnHint;
        _resetButton = BigButton("puzzle.reset", 0, 140);
        _resetButton.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _resetButton.Pressed += OnReset;
        actions.AddChild(_hintButton);
        actions.AddChild(_resetButton);
        column.AddChild(actions);

        var pad = new GridContainer { Columns = 3 };
        pad.AddThemeConstantOverride("h_separation", 12);
        pad.AddThemeConstantOverride("v_separation", 12);
        pad.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        pad.AddChild(new Control());
        pad.AddChild(Arrow(Direction.Up));
        pad.AddChild(new Control());
        pad.AddChild(Arrow(Direction.Left));
        pad.AddChild(Arrow(Direction.Down));
        pad.AddChild(Arrow(Direction.Right));
        column.AddChild(pad);
    }

    private ArrowButton Arrow(Direction direction)
    {
        var arrow = new ArrowButton { Direction = direction };
        arrow.Pressed += OnMove;
        return arrow;
    }

    private static Button BigButton(string key, float width, float height)
    {
        var button = new Button { Text = key, CustomMinimumSize = new Vector2(width, height) };
        button.AddThemeFontSizeOverride("font_size", 52);
        return button;
    }

    /// <summary>A light outline keeps dark text readable on the place picture behind the puzzle.</summary>
    private static void Readable(Label label)
    {
        label.AddThemeColorOverride("font_outline_color", Palette.BgBase);
        label.AddThemeConstantOverride("outline_size", 16);
    }
}
