using System;
using System.Collections.Generic;
using Godot;

namespace RobotRescue;

/// <summary>
/// Shows story pictures full screen, one per tap, without words: the opening, or the place before a pair
/// of puzzles. Pictures are loaded from <c>res://assets/story/&lt;name&gt;.png</c>, so a picture can be
/// replaced without a code change. Until a picture is there, a plain placeholder panel shows instead.
/// Which pictures to show comes from the core (<see cref="Core.Story.HomeRockStory"/>).
/// </summary>
public partial class StoryScreen : Control
{
    public const string Scene = "res://scenes/Story/StoryScreen.tscn";

    private static IReadOnlyList<string> _pictures = [];
    private static bool _skippable;
    private static Action<SceneTree>? _done;

    private int _index;
    private TextureRect _picture = null!;
    private Control _placeholder = null!;
    private bool _finished;

    /// <summary>Opens the story screen with these pictures. <paramref name="done"/> runs after the last tap or a skip.</summary>
    public static void Play(SceneTree tree, IReadOnlyList<string> pictures, bool skippable, Action<SceneTree> done)
    {
        _pictures = pictures;
        _skippable = skippable;
        _done = done;
        tree.ChangeSceneToFile(Scene);
    }

    public static string PicturePath(string name) => $"res://assets/story/{name}.png";

    public override void _Ready()
    {
        Build();
        ShowPicture();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            AcceptEvent();
            _index++;
            if (_index >= _pictures.Count)
            {
                Finish();
            }
            else
            {
                ShowPicture();
            }
        }
    }

    private void ShowPicture()
    {
        if (_pictures.Count == 0)
        {
            Finish();
            return;
        }

        var path = PicturePath(_pictures[_index]);
        var texture = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
        _picture.Texture = texture;
        _placeholder.Visible = texture is null;
    }

    private void Finish()
    {
        if (_finished)
        {
            return;
        }
        _finished = true;
        var done = _done;
        _done = null;
        done?.Invoke(GetTree());
    }

    private void Build()
    {
        MouseFilter = MouseFilterEnum.Stop;

        var background = new ColorRect { Color = Palette.BgDeep, MouseFilter = MouseFilterEnum.Ignore };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        _placeholder = new PlaceholderPicture { MouseFilter = MouseFilterEnum.Ignore };
        _placeholder.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_placeholder);

        _picture = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _picture.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_picture);

        if (_skippable)
        {
            var skip = new Button { Text = "story.skip", CustomMinimumSize = new Vector2(260, 120) };
            skip.AddThemeFontSizeOverride("font_size", 52);
            skip.SetAnchorsPreset(LayoutPreset.TopRight);
            skip.OffsetLeft = -260 - 32;
            skip.OffsetRight = -32;
            skip.OffsetTop = 32;
            skip.OffsetBottom = 32 + 120;
            skip.Pressed += Finish;
            AddChild(skip);
        }
    }

    /// <summary>Stands in for a story picture that is not in assets/story yet: a glow on a dark sky, no text.</summary>
    private partial class PlaceholderPicture : Control
    {
        public override void _Draw()
        {
            var c = Size / 2;
            var r = Mathf.Min(Size.X, Size.Y) * 0.18f;
            DrawCircle(c, r * 1.6f, Palette.Spark with { A = 0.25f });
            DrawCircle(c, r, Palette.Spark);
            DrawArc(c, r, 0, Mathf.Tau, 48, Palette.Outline, 6f);
        }
    }
}
