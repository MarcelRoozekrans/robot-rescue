using System;
using System.Collections.Generic;
using Godot;

namespace RobotRescue;

/// <summary>
/// Shows story pictures full screen, one per tap, without words: the opening, or the place before a pair
/// of puzzles. Pictures are loaded by path (see <see cref="Art.StoryPath"/> and <see cref="Art.PlacePath"/>),
/// so a picture can be replaced without a code change. Until a picture is there, <see cref="PictureView"/>
/// shows a plain placeholder instead.
/// Which pictures to show comes from the core (<see cref="Core.Story.HomeRockStory"/>).
/// </summary>
public partial class StoryScreen : Control
{
    public const string Scene = "res://scenes/Story/StoryScreen.tscn";

    private static IReadOnlyList<string> _pictures = [];
    private static bool _skippable;
    private static Action<SceneTree>? _done;

    private int _index;
    private PictureView _picture = null!;
    private bool _finished;

    /// <summary>Opens the story screen with the pictures at these paths. <paramref name="done"/> runs after the last tap or a skip.</summary>
    public static void Play(SceneTree tree, IReadOnlyList<string> pictures, bool skippable, Action<SceneTree> done)
    {
        _pictures = pictures;
        _skippable = skippable;
        _done = done;
        tree.ChangeSceneToFile(Scene);
    }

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

        _picture.Texture = Art.Optional(_pictures[_index]);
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

        _picture = new PictureView { MouseFilter = MouseFilterEnum.Ignore };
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
}
