using Godot;
using RobotRescue.Core.Levels;

namespace RobotRescue;

/// <summary>
/// The map screen, opened from the station. It shows Home Rock as the core reports it for the saved
/// progress and starts the next place when it is tapped. All texts are translation keys.
/// </summary>
public partial class MapScreen : Control
{
    public override void _Ready()
    {
        var background = new ColorRect { Color = Palette.BgDeep };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        var map = new MapView { MouseFilter = MouseFilterEnum.Stop };
        map.SetAnchorsPreset(LayoutPreset.FullRect);
        map.Places = HomeRockProgress.Places(HomeRockPuzzles.All, GameSession.Station.RescuedRobots);
        map.PlaceTapped += place => Navigation.StartPlace(GetTree(), place);
        AddChild(map);

        var top = new HBoxContainer();
        top.SetAnchorsPreset(LayoutPreset.TopWide);
        top.OffsetLeft = 32;
        top.OffsetRight = -32;
        top.OffsetTop = 32;
        var back = new Button { Text = "puzzle.back", CustomMinimumSize = new Vector2(220, 110) };
        back.AddThemeFontSizeOverride("font_size", 52);
        back.Pressed += () => Navigation.ReturnToStation(GetTree());
        top.AddChild(back);
        top.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        top.AddChild(GD.Load<PackedScene>("res://scenes/Common/LanguageButton.tscn").Instantiate());
        AddChild(top);
    }
}
